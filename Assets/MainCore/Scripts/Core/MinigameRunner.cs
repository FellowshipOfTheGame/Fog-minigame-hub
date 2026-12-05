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
        /// <summary>Um minigame escolhido, repetido e acelerando até acabarem as vidas.</summary>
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
            var playlist = BuildPlaylist(pool, count);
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
            int startLevel = test ? catalog.testStartLevel : 1;
            Level = startLevel;
            MinigameInfo info = null;

            for (int round = 0; total < 0 || round < total; round++)
            {
                info = pick(round);
                int level = startLevel + round / Mathf.Max(1, catalog.roundsPerLevel);
                bool speedUp = level > Level;
                Level = level;
                Time.timeScale = 0f;

                // 1) Transição + carregamento da cena
                if (round == 0 && preloaded != null)
                {
                    current = preloaded;
                }
                else
                {
                    string stage = total > 0 ? $"{round + 1} / {total}" : $"Rodada {round + 1}";
                    hud.ShowTransition(stage, lives, wins, speedUp);
                    yield return new WaitForSecondsRealtime(catalog.transitionDuration);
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

                if (test) hud.SetTestLabel($"MODO TESTE  •  Nível {Level}  •  Velocidade x{Speed:0.00}");

                // 2) Instrução (jogo congelado)
                hud.ShowInstruction(info.instruction, info.controls);
                yield return new WaitForSecondsRealtime(catalog.instructionDuration);
                hud.HideInstruction();

                // 3) Jogo valendo
                TimeLimit = Mathf.Max(0.1f, info.duration);
                TimeLeft = TimeLimit;
                roundResult = null;
                playing = true;
                Time.timeScale = Speed;
                hud.SetTimer(1f);
                hud.SetTimerVisible(true);
                current.NotifyStart(this);

                while (roundResult == null)
                {
                    yield return null;
                    if (roundResult != null) break;
                    TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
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
                yield return new WaitForSecondsRealtime(catalog.resultDuration);
                hud.HideResult();

                if (lives == 0) break;
            }

            Finish(info);
        }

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

        /// <summary>Sorteia sem repetir até passar por todos, e evita o mesmo minigame duas vezes seguidas.</summary>
        static List<MinigameInfo> BuildPlaylist(List<MinigameInfo> pool, int count)
        {
            var playlist = new List<MinigameInfo>(count);
            var bag = new List<MinigameInfo>();
            MinigameInfo last = null;

            while (playlist.Count < count)
            {
                if (bag.Count == 0)
                {
                    bag.AddRange(pool);
                    for (int i = bag.Count - 1; i > 0; i--)
                    {
                        int j = UnityEngine.Random.Range(0, i + 1);
                        (bag[i], bag[j]) = (bag[j], bag[i]);
                    }
                    if (bag.Count > 1 && bag[0] == last)
                        (bag[0], bag[bag.Count - 1]) = (bag[bag.Count - 1], bag[0]);
                }

                last = bag[0];
                bag.RemoveAt(0);
                playlist.Add(last);
            }
            return playlist;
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
