using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FogHub.UI
{
    /// <summary>
    /// Menu principal: escolher maratona (com quantidade de minigames), escolher um minigame
    /// específico e ver o resultado da última partida. Cada "tela" é um painel desta cena.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        const string CountPrefKey = "fog.marathonCount";

        [Header("Painéis")]
        [SerializeField] GameObject mainPanel;
        [SerializeField] GameObject marathonPanel;
        [SerializeField] GameObject selectPanel;
        [SerializeField] GameObject resultsPanel;

        [Header("Principal")]
        [SerializeField] Button marathonButton;
        [SerializeField] Button selectButton;
        [SerializeField] Button quitButton;

        [Header("Maratona")]
        [SerializeField] TMP_Text countText;
        [SerializeField] TMP_Text availableText;
        [SerializeField] Button minusButton;
        [SerializeField] Button plusButton;
        [SerializeField] Button startMarathonButton;
        [SerializeField] Button marathonBackButton;
        [SerializeField, Min(1)] int maxCount = 50;

        [Header("Seleção de minigame")]
        [SerializeField] Transform cardContainer;
        [Tooltip("Cartão modelo (desativado). É clonado uma vez para cada minigame.")]
        [SerializeField] MinigameCard cardTemplate;
        [SerializeField] GameObject emptyMessage;
        [SerializeField] Button selectBackButton;

        [Header("Resultado")]
        [SerializeField] TMP_Text resultTitle;
        [SerializeField] TMP_Text resultBody;
        [SerializeField] Button playAgainButton;
        [SerializeField] Button resultBackButton;

        int count;
        RunResult lastResult;

        void Awake()
        {
            marathonButton.onClick.AddListener(() => ShowPanel(marathonPanel, startMarathonButton));
            selectButton.onClick.AddListener(ShowSelect);
            quitButton.onClick.AddListener(Quit);

            minusButton.onClick.AddListener(() => SetCount(count - 1));
            plusButton.onClick.AddListener(() => SetCount(count + 1));
            startMarathonButton.onClick.AddListener(() => MinigameRunner.StartMarathon(count));
            marathonBackButton.onClick.AddListener(ShowMain);

            selectBackButton.onClick.AddListener(ShowMain);

            playAgainButton.onClick.AddListener(PlayAgain);
            resultBackButton.onClick.AddListener(ResultBack);

#if UNITY_WEBGL
            quitButton.gameObject.SetActive(false);
#endif
        }

        void Start()
        {
            Time.timeScale = 1f;
            var catalog = MinigameCatalog.Instance;
            SetCount(PlayerPrefs.GetInt(CountPrefKey, catalog.defaultMarathonLength));

            int available = catalog.GetPlayable().Count;
            if (availableText)
                availableText.text = available == 1 ? "1 minigame disponível" : $"{available} minigames disponíveis";
            startMarathonButton.interactable = available > 0;

            BuildCards();

            lastResult = MinigameRunner.ConsumeLastResult();
            if (lastResult != null) ShowResults(lastResult);
            else ShowMain();
        }

        // -------------------------------------------------------------- Painéis

        void ShowMain() => ShowPanel(mainPanel, marathonButton);

        void ShowSelect()
        {
            Button first = null;
            foreach (Transform child in cardContainer)
            {
                if (child.gameObject.activeSelf && child.TryGetComponent(out MinigameCard card))
                {
                    first = card.Button;
                    break;
                }
            }
            ShowPanel(selectPanel, first != null ? first : selectBackButton);
        }

        void ShowPanel(GameObject panel, Selectable focus)
        {
            mainPanel.SetActive(panel == mainPanel);
            marathonPanel.SetActive(panel == marathonPanel);
            selectPanel.SetActive(panel == selectPanel);
            resultsPanel.SetActive(panel == resultsPanel);

            // Deixa o menu navegável por teclado/controle.
            if (focus != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(focus.gameObject);
        }

        // ------------------------------------------------------------- Maratona

        void SetCount(int value)
        {
            count = Mathf.Clamp(value, 1, maxCount);
            PlayerPrefs.SetInt(CountPrefKey, count);
            if (countText) countText.text = count.ToString();
            minusButton.interactable = count > 1;
            plusButton.interactable = count < maxCount;
        }

        // -------------------------------------------------------------- Seleção

        void BuildCards()
        {
            cardTemplate.gameObject.SetActive(false);
            var playable = MinigameCatalog.Instance.GetPlayable();
            foreach (var info in playable)
            {
                var card = Instantiate(cardTemplate, cardContainer);
                card.name = "Card - " + info.displayName;
                card.gameObject.SetActive(true);
                card.Setup(info, PlaySingle);
            }
            if (emptyMessage) emptyMessage.SetActive(playable.Count == 0);
        }

        static void PlaySingle(MinigameInfo info) => MinigameRunner.StartSingle(info);

        // ------------------------------------------------------------ Resultado

        void ShowResults(RunResult result)
        {
            if (result.mode == RunMode.Single && result.minigame != null)
            {
                resultTitle.text = result.minigame.displayName;
                resultBody.text =
                    $"Vitórias: {result.wins}\n" +
                    $"Nível alcançado: {result.reachedLevel} de {MinigameCatalog.Instance.maxLevel}\n" +
                    (result.newRecord ? "<color=#FFD54A>NOVO RECORDE!</color>" : $"Recorde: {result.minigame.BestScore}");
            }
            else
            {
                resultTitle.text = result.outOfLives ? "Fim de jogo!" : "Maratona completa!";
                resultBody.text =
                    $"Você venceu {result.wins} de {result.played} minigames\n" +
                    (result.outOfLives ? $"As vidas acabaram no {result.played}º de {result.planned}\n" : "") +
                    $"Nível alcançado: {result.reachedLevel} de {MinigameCatalog.Instance.maxLevel}";
            }
            ShowPanel(resultsPanel, playAgainButton);
        }

        void PlayAgain()
        {
            if (lastResult == null) { ShowMain(); return; }
            if (lastResult.mode == RunMode.Single && lastResult.minigame != null)
                MinigameRunner.StartSingle(lastResult.minigame);
            else
                MinigameRunner.StartMarathon(lastResult.planned);
        }

        void ResultBack()
        {
            if (lastResult != null && lastResult.mode == RunMode.Single) ShowSelect();
            else ShowMain();
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
