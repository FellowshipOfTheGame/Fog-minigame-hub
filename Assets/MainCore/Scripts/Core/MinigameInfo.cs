using UnityEngine;

namespace FogHub
{
    /// <summary>
    /// Ficha do minigame: nome, autor, instrução, cena e regras de tempo.
    /// Cada minigame tem exatamente um destes assets dentro da própria pasta.
    /// O hub encontra todos automaticamente (não precisa registrar em lugar nenhum).
    /// </summary>
    [CreateAssetMenu(menuName = "FoG/Minigame Info", fileName = "MinigameInfo", order = 0)]
    public class MinigameInfo : ScriptableObject
    {
        [Header("Apresentação")]
        [Tooltip("Nome que aparece no menu de seleção.")]
        public string displayName = "Meu Minigame";

        [Tooltip("Quem fez o minigame.")]
        public string author = "";

        [Tooltip("Ordem curta mostrada antes do jogo começar, estilo WarioWare. Ex.: \"Pule!\", \"Desvie!\"")]
        public string instruction = "Jogue!";

        [Tooltip("Dica de controles mostrada embaixo da instrução. Ex.: \"Mouse\", \"← → ou A D\". Pode ficar vazio.")]
        public string controls = "";

        [Tooltip("Imagem opcional para o cartão do menu de seleção.")]
        public Sprite thumbnail;

        [Header("Jogo")]
        [Tooltip("Cena do minigame.")]
        public SceneReference scene = new SceneReference();

        [Tooltip("Segundos que o jogador tem no nível 1 (mais fácil).")]
        [Range(1.5f, 15f)]
        public float duration = 5f;

        [Tooltip("Segundos que o jogador tem no nível máximo. Menos tempo = mais difícil. " +
                 "Em jogos de sobrevivência, deixe igual à duração (sobreviver menos tempo é mais fácil).")]
        [Range(1.5f, 15f)]
        public float durationAtMaxLevel = 3.5f;

        [Tooltip("Marque se o jogador vence quando o tempo acaba (jogos de sobrevivência, ex.: \"Desvie!\"). " +
                 "Desmarcado: o tempo acabar é derrota (jogos de objetivo, ex.: \"Acerte!\").")]
        public bool winOnTimeout = false;

        [Tooltip("Desmarque enquanto o minigame estiver em desenvolvimento para tirá-lo da maratona e do menu. " +
                 "Você ainda consegue testar dando Play direto na cena.")]
        public bool availableInHub = true;

        /// <summary>Identificador estável (nome do asset). Usado para salvar recordes.</summary>
        public string Id => name;

        public bool IsPlayable => availableInHub && scene != null && scene.IsSet;

        /// <summary>Duração da rodada para uma dificuldade entre 0 (nível 1) e 1 (nível máximo).</summary>
        public float DurationFor(float difficulty) => Mathf.Lerp(duration, durationAtMaxLevel, difficulty);

        /// <summary>Recorde de vitórias no modo "minigame único" (salvo no PlayerPrefs).</summary>
        public int BestScore
        {
            get => PlayerPrefs.GetInt("fog.record." + Id, 0);
            set { PlayerPrefs.SetInt("fog.record." + Id, value); PlayerPrefs.Save(); }
        }
    }
}
