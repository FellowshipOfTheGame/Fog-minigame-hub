using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FogHub
{
    public enum RunMode
    {
        /// <summary>Sequência de N minigames aleatórios (estilo WarioWare).</summary>
        Marathon,
        /// <summary>Um minigame escolhido, repetido e ficando mais difícil até acabarem as vidas.</summary>
        Single,
        /// <summary>Play direto na cena de um minigame no editor. Repete para sempre.</summary>
        Test,
    }

    /// <summary>Resumo de uma partida, lido pelo menu principal para mostrar a tela de resultado.</summary>
    public class RunResult
    {
        public RunMode mode;
        public int wins;
        public int played;
        /// <summary>Maratona: quantidade de minigames escolhida.</summary>
        public int planned;
        public int reachedLevel;
        public bool outOfLives;
        /// <summary>Modo único: o minigame jogado.</summary>
        public MinigameInfo minigame;
        public bool newRecord;
    }

    /// <summary>
    /// Controla uma partida: sorteia/carrega as cenas dos minigames, mostra transições,
    /// conta o tempo, aplica a velocidade e guarda vidas/vitórias. Sobrevive às trocas de cena
    /// (DontDestroyOnLoad) e se destrói ao voltar para o menu.
    ///
    /// Devs de minigame não precisam mexer aqui: usem a classe <see cref="Minigame"/>.
    /// </summary>
    public class MinigameRunner : MonoBehaviour
    {
        const string PrefabResourcePath = "MinigameRunner";

        public static MinigameRunner Instance { get; private set; }
        static RunResult lastResult;

        [SerializeField] MinigameHUD hud;

        MinigameCatalog catalog;
        Minigame current;
        bool playing;
        bool? roundResult;
        int lives;
        int wins;
        int played;
        int plannedCount;

        public RunMode Mode { get; private set; }
        public int Level { get; private set; } = 1;
        public int MaxLevel => catalog != null ? Mathf.Max(1, catalog.maxLevel) : 1;
        public float Difficulty => catalog != null ? catalog.DifficultyForLevel(Level) : 0f;
        public float Speed => catalog != null ? catalog.SpeedForLevel(Level) : 1f;
        public float TimeLimit { get; private set; }
        public float TimeLeft { get; private set; }

        public bool IsPlaying(Minigame minigame) => playing && minigame == current;

        // ------------------------------------------------------------------ API

        /// <summary>Começa uma maratona com <paramref name="count"/> minigames sorteados.</summary>
        public static bool StartMarathon(int count)
        {
            var pool = MinigameCatalog.Instance.GetPlayable();
            if (pool.Count == 0)
            {
                Debug.LogWarning("[FoG] Nenhum minigame disponível para a maratona.");
                return false;
            }

            count = Mathf.Max(1, count);
            var runner = Create(RunMode.Marathon);
            if (runner == null) return false;
            runner.plannedCount = count;
            var playlist = BuildPlaylist(pool, count, runner.catalog.minGamesBetweenRepeats);
            runner.StartCoroutine(runner.Run(round => playlist[round], count, null));
            return true;
        }

        /// <summary>Joga um minigame específico, repetindo e acelerando até acabarem as vidas.</summary>
        public static bool StartSingle(MinigameInfo info)
        {
            if (info == null || !info.scene.IsSet) return false;
            var runner = Create(RunMode.Single);
            if (runner == null) return false;
            runner.StartCoroutine(runner.Run(_ => info, -1, null));
            return true;
        }

        /// <summary>Cancela a partida atual (se houver) e volta para o menu principal.</summary>
        public static void QuitToMenu()
        {
            lastResult = null;
            if (Instance != null) Instance.Shutdown();
            SceneManager.LoadScene(MinigameCatalog.MenuScenePath);
        }

        /// <summary>Resultado da última partida (uma vez só; depois volta a ser null).</summary>
        public static RunResult ConsumeLastResult()
        {
            var result = lastResult;
            lastResult = null;
            return result;
        }

        // ------------------------------------------------------------- Partida

        IEnumerator Run(Func<int, MinigameInfo> pick, int total, Minigame preloaded)
        {
            bool test = Mode == RunMode.Test;
            lives = test ? -1 : catalog.lives; // -1 = infinitas
            wins = 0;
            played = 0;
            Level = LevelForRound(0);
            MinigameInfo info = null;

            for (int round = 0; total < 0 || round < total; round++)
            {
                info = pick(round);

                // O nível é definido ANTES de carregar a cena: o Start() do minigame já enxerga o valor novo.
                int level = LevelForRound(round);
                bool levelUp = !test && level > Level;
                Level = level;
                TimeLimit = Mathf.Max(0.5f, info.DurationFor(Difficulty));
                TimeLeft = TimeLimit;
                float pace = 1f / Speed; // transições também ficam mais rápidas
                Time.timeScale = 0f;

                // 1) Transição + carregamento da cena
                if (round == 0 && preloaded != null)
                {
                    current = preloaded;
                }
                else
                {
                    string stage = total > 0 ? $"{round + 1} / {total}" : $"Rodada {round + 1}";
                    hud.ShowTransition(stage, lives, wins, levelUp ? Level : 0);
                    yield return new WaitForSecondsRealtime(catalog.transitionDuration * pace * (levelUp ? 1.5f : 1f));
                    yield return LoadScene(info.scene.path);
                    current = FindMinigame(SceneManager.GetSceneByPath(info.scene.path));
                    hud.HideTransition();
                }

                if (current == null)
                {
                    Debug.LogError($"[FoG] A cena '{info.scene.path}' não carregou ou não tem nenhum script que herda de Minigame. Pulando.", info);
                    if (total < 0) break; // modo único/teste: não há o que repetir
                    continue;
                }

                if (test)
                    hud.SetTestLabel($"MODO TESTE  •  Nível {Level}/{MaxLevel}  •  Difficulty {Difficulty:0.00}  •  " +
                                     $"Velocidade x{Speed:0.00}  •  Tempo {TimeLimit:0.0}s");

                // 2) Instrução (jogo congelado)
                hud.ShowInstruction(info.instruction, info.controls);
                yield return new WaitForSecondsRealtime(catalog.instructionDuration * pace);
                hud.HideInstruction();

                // 3) Jogo valendo. O tempo conta em segundos reais; a velocidade acelera só o jogo.
                roundResult = null;
                playing = true;
                Time.timeScale = Speed;
                hud.SetTimer(1f);
                hud.SetTimerVisible(true);
                current.NotifyStart();

                while (roundResult == null)
                {
                    yield return null;
                    if (roundResult != null) break;
                    // Limita o passo para um engasgo (ex.: carregamento) não roubar tempo do jogador.
                    TimeLeft = Mathf.Max(0f, TimeLeft - Mathf.Min(Time.unscaledDeltaTime, 0.1f));
                    hud.SetTimer(TimeLeft / TimeLimit);
                    if (TimeLeft <= 0f) EndRound(info.winOnTimeout);
                }

                // 4) Resultado (o jogo continua rodando um pouquinho para animações)
                bool won = roundResult.Value;
                played++;
                if (won) wins++;
                else if (lives > 0) lives--;

                hud.SetTimerVisible(false);
                hud.ShowResult(won);
                yield return new WaitForSecondsRealtime(catalog.resultDuration * pace);
                hud.HideResult();

                if (lives == 0) break;
            }

            Finish(info);
        }

        int LevelForRound(int round) =>
            Mode == RunMode.Test ? catalog.TestLevelForRound(round) : catalog.LevelForRound(round);

        void EndRound(bool won)
        {
            if (!playing) return;
            playing = false;
            roundResult = won;
            if (current != null) current.NotifyEnd(won);
        }

        internal void Report(Minigame minigame, bool won)
        {
            if (minigame != current) return;
            EndRound(won);
        }

        void Finish(MinigameInfo lastInfo)
        {
            if (Mode == RunMode.Test)
            {
                Shutdown();
                return;
            }

            var result = new RunResult
            {
                mode = Mode,
                wins = wins,
                played = played,
                planned = plannedCount,
                reachedLevel = Level,
                outOfLives = lives == 0,
                minigame = Mode == RunMode.Single ? lastInfo : null,
            };

            if (result.minigame != null && wins > result.minigame.BestScore)
            {
                result.minigame.BestScore = wins;
                result.newRecord = true;
            }

            lastResult = result;
            Shutdown();
            SceneManager.LoadScene(MinigameCatalog.MenuScenePath);
        }

        void Update()
        {
            if (Mode == RunMode.Test) return;
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) QuitToMenu();
        }

        void Shutdown()
        {
            playing = false;
            StopAllCoroutines();
            Time.timeScale = 1f;
            if (Instance == this) Instance = null;
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (Instance != this) return;
            Instance = null;
            Time.timeScale = 1f;
        }

        // ----------------------------------------------------------- Auxiliares

        static MinigameRunner Create(RunMode mode)
        {
            if (Instance != null) Instance.Shutdown();

            var prefab = Resources.Load<MinigameRunner>(PrefabResourcePath);
            if (prefab == null)
            {
                Debug.LogError("[FoG] Prefab 'Resources/MinigameRunner' não encontrado.");
                return null;
            }

            var runner = Instantiate(prefab);
            runner.name = "MinigameRunner";
            DontDestroyOnLoad(runner.gameObject);
            runner.Mode = mode;
            runner.catalog = MinigameCatalog.Instance;
            Instance = runner;
            return runner;
        }

        static IEnumerator LoadScene(string path)
        {
            AsyncOperation op;
#if UNITY_EDITOR
            // No editor dá para carregar qualquer cena, mesmo fora do Build Profile.
            op = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            op = SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
#endif
            if (op == null) yield break;
            while (!op.isDone) yield return null;
        }

        static Minigame FindMinigame(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded) return null;
            foreach (var root in scene.GetRootGameObjects())
            {
                var minigame = root.GetComponentInChildren<Minigame>(true);
                if (minigame != null) return minigame;
            }
            return null;
        }

        /// <summary>
        /// Sorteia a sequência da maratona. Regras:
        ///  1. Um minigame só reaparece depois de <paramref name="minGap"/> outros minigames
        ///     (se houver minigames suficientes; senão, o maior intervalo possível).
        ///  2. Entre os permitidos, sorteia entre os que foram menos jogados até agora,
        ///     para todos aparecerem com a mesma frequência.
        /// </summary>
        public static List<MinigameInfo> BuildPlaylist(List<MinigameInfo> pool, int count, int minGap)
        {
            int gap = Mathf.Clamp(minGap, 0, pool.Count - 1);
            if (gap < minGap && count > pool.Count)
                Debug.LogWarning($"[FoG] Só há {pool.Count} minigame(s) disponível(is): eles vão se repetir depois de " +
                                 $"{gap} outro(s), e não de {minGap}. Adicione mais minigames!");

            var playlist = new List<MinigameInfo>(count);
            var timesPlayed = new Dictionary<MinigameInfo, int>();
            foreach (var info in pool) timesPlayed[info] = 0;
            var candidates = new List<MinigameInfo>();

            for (int round = 0; round < count; round++)
            {
                candidates.Clear();
                int fewest = int.MaxValue;
                foreach (var info in pool)
                {
                    if (PlayedInLast(playlist, info, gap)) continue;
                    int times = timesPlayed[info];
                    if (times < fewest)
                    {
                        fewest = times;
                        candidates.Clear();
                    }
                    if (times == fewest) candidates.Add(info);
                }

                var chosen = candidates[UnityEngine.Random.Range(0, candidates.Count)];
                playlist.Add(chosen);
                timesPlayed[chosen]++;
            }
            return playlist;
        }

        static bool PlayedInLast(List<MinigameInfo> playlist, MinigameInfo info, int rounds)
        {
            for (int i = playlist.Count - 1; i >= 0 && i >= playlist.Count - rounds; i--)
                if (playlist[i] == info) return true;
            return false;
        }

        /// <summary>
        /// Deu Play direto na cena de um minigame? Cria um runner em modo teste automaticamente,
        /// para o dev testar sem passar pelo menu.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoStartTestMode()
        {
            if (Instance != null) return;
            var scene = SceneManager.GetActiveScene();
            var minigame = FindMinigame(scene);
            if (minigame == null) return;

            var info = MinigameCatalog.Instance.FindByScenePath(scene.path);
            if (info == null)
            {
                Debug.LogWarning($"[FoG] A cena '{scene.name}' não tem um MinigameInfo apontando para ela. " +
                                 "Testando com valores padrão (5 segundos). Crie um em Create > FoG > Minigame Info.");
                info = ScriptableObject.CreateInstance<MinigameInfo>();
                info.name = scene.name;
                info.displayName = scene.name;
                info.scene = new SceneReference { path = scene.path };
            }

            var runner = Create(RunMode.Test);
            if (runner == null) return;
            runner.StartCoroutine(runner.Run(_ => info, -1, minigame));
        }

#if UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Instance = null;
            lastResult = null;
        }
#endif
    }
}
