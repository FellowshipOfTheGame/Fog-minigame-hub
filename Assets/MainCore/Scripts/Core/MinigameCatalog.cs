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

        [Header("Regras")]
        [Tooltip("Vidas na maratona e no modo de minigame único.")]
        [Min(1)] public int lives = 4;

        [Tooltip("Quantidade de minigames sugerida ao abrir a maratona pela primeira vez.")]
        [Min(1)] public int defaultMarathonLength = 10;

        [Tooltip("A cada quantos minigames o nível (e a velocidade) sobe.")]
        [Min(1)] public int roundsPerLevel = 3;

        [Tooltip("Quanto a velocidade aumenta por nível (0.15 = +15%).")]
        [Min(0f)] public float speedPerLevel = 0.15f;

        [Tooltip("Velocidade máxima.")]
        [Min(1f)] public float maxSpeed = 2f;

        [Header("Ritmo (segundos, tempo real)")]
        [Min(0f)] public float transitionDuration = 1.5f;
        [Min(0f)] public float instructionDuration = 1f;
        [Min(0f)] public float resultDuration = 1f;

        [Header("Modo teste (Play direto na cena de um minigame)")]
        [Tooltip("Nível usado no primeiro round quando você dá Play direto na cena do seu minigame.")]
        [Min(1)] public int testStartLevel = 1;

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

        /// <summary>Minigames prontos para jogar (marcados como disponíveis e com cena).</summary>
        public List<MinigameInfo> GetPlayable()
        {
            var result = new List<MinigameInfo>();
            foreach (var info in minigames)
                if (info != null && info.IsPlayable) result.Add(info);
            return result;
        }

        public MinigameInfo FindByScenePath(string scenePath)
        {
            foreach (var info in minigames)
                if (info != null && info.scene != null && info.scene.path == scenePath) return info;
            return null;
        }

        public float SpeedForLevel(int level) =>
            Mathf.Min(1f + (level - 1) * speedPerLevel, maxSpeed);

#if UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;
#endif
    }
}
