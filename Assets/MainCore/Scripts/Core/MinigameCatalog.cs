using System.Collections.Generic;
using UnityEngine;

namespace FogHub
{
    /// <summary>
    /// Lista de todos os minigames + regras gerais do hub.
    /// Fica em Assets/MainCore/Resources/MinigameCatalog.asset.
    /// A lista é preenchida AUTOMATICAMENTE ao dar Play (ou em "FoG > Atualizar catálogo de minigames").
    /// </summary>
    public class MinigameCatalog : ScriptableObject
    {
        public const string ResourcePath = "MinigameCatalog";
        public const string MenuScenePath = "Assets/MainCore/Scenes/MainMenu.unity";

        [Header("Minigames (preenchido automaticamente, não edite à mão)")]
        public List<MinigameInfo> minigames = new List<MinigameInfo>();

        [Header("Partida")]
        [Tooltip("Vidas na maratona e no modo de minigame único.")]
        [Min(1)] public int lives = 4;

        [Tooltip("Quantidade de minigames sugerida ao abrir a maratona pela primeira vez.")]
        [Min(1)] public int defaultMarathonLength = 10;

        [Tooltip("Quantos OUTROS minigames precisam passar antes de um minigame aparecer de novo na maratona.")]
        [Min(0)] public int minGamesBetweenRepeats = 3;

        [Header("Dificuldade progressiva")]
        [Tooltip("Nível mais alto. Nível 1 = Difficulty 0 (fácil); nível máximo = Difficulty 1 (difícil).")]
        [Min(1)] public int maxLevel = 5;

        [Tooltip("A cada quantos minigames o nível sobe.")]
        [Min(1)] public int roundsPerLevel = 3;

        [Tooltip("Velocidade do jogo (Time.timeScale) no nível máximo. No nível 1 é 1 (normal).")]
        [Min(1f)] public float maxSpeed = 1.5f;

        [Header("Ritmo (segundos no nível 1; encurtam conforme a velocidade sobe)")]
        [Min(0f)] public float transitionDuration = 1.5f;
        [Min(0f)] public float instructionDuration = 1f;
        [Min(0f)] public float resultDuration = 1f;

        [Header("Modo teste (Play direto na cena de um minigame)")]
        [Tooltip("0 = o nível sobe a cada rodada (1, 2, ... máximo, e volta pro 1), para ver todas as dificuldades. " +
                 "1 ou mais = fica sempre nesse nível.")]
        [Min(0)] public int testLevel = 0;

        static MinigameCatalog instance;

        public static MinigameCatalog Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<MinigameCatalog>(ResourcePath);
                    if (instance == null)
                    {
                        Debug.LogWarning("[FoG] MinigameCatalog não encontrado em Resources. Usando valores padrão.");
                        instance = CreateInstance<MinigameCatalog>();
                    }
                }
                return instance;
            }
        }

        /// <summary>Minigames prontos para jogar (marcados como disponíveis e com cena), sem duplicatas.</summary>
        public List<MinigameInfo> GetPlayable()
        {
            var result = new List<MinigameInfo>();
            foreach (var info in minigames)
                if (info != null && info.IsPlayable && !result.Contains(info)) result.Add(info);
            return result;
        }

        public MinigameInfo FindByScenePath(string scenePath)
        {
            foreach (var info in minigames)
                if (info != null && info.scene != null && info.scene.path == scenePath) return info;
            return null;
        }

        /// <summary>Nível da rodada (começando em 0) numa partida normal.</summary>
        public int LevelForRound(int round) =>
            Mathf.Min(Mathf.Max(1, maxLevel), 1 + round / Mathf.Max(1, roundsPerLevel));

        /// <summary>Nível da rodada no modo teste.</summary>
        public int TestLevelForRound(int round) =>
            testLevel > 0 ? Mathf.Clamp(testLevel, 1, Mathf.Max(1, maxLevel)) : 1 + round % Mathf.Max(1, maxLevel);

        /// <summary>0 no nível 1, 1 no nível máximo.</summary>
        public float DifficultyForLevel(int level) =>
            maxLevel <= 1 ? 0f : Mathf.Clamp01((level - 1f) / (maxLevel - 1f));

        public float SpeedForLevel(int level) => Mathf.Lerp(1f, maxSpeed, DifficultyForLevel(level));

#if UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;
#endif
    }
}
