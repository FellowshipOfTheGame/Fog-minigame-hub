using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace FogHub
{
    /// <summary>
    /// Interface que fica por cima dos minigames: tela de transição, instrução, barra de tempo
    /// e resultado. Vive dentro do prefab Resources/MinigameRunner e é controlada pelo MinigameRunner.
    /// Pode mudar o visual à vontade no prefab; só mantenha as referências preenchidas.
    /// </summary>
    public class MinigameHUD : MonoBehaviour
    {
        [Header("Transição entre minigames")]
        [SerializeField] GameObject transitionPanel;
        [SerializeField] TMP_Text stageText;
        [SerializeField] TMP_Text livesText;
        [SerializeField] TMP_Text winsText;
        [FormerlySerializedAs("speedUpText")]
        [SerializeField] TMP_Text levelUpText;
        [Tooltip("{0} = número do novo nível.")]
        [SerializeField] string levelUpMessage = "NÍVEL {0}!";

        [Header("Instrução")]
        [SerializeField] GameObject instructionRoot;
        [SerializeField] TMP_Text instructionText;
        [SerializeField] TMP_Text controlsText;

        [Header("Tempo")]
        [SerializeField] GameObject timerRoot;
        [SerializeField] Image timerFill;
        [SerializeField] Color timerColor = new Color(1f, 0.85f, 0.2f);
        [SerializeField] Color timerLowColor = new Color(1f, 0.3f, 0.25f);

        [Header("Resultado")]
        [SerializeField] TMP_Text resultText;
        [SerializeField] string winMessage = "BOA!";
        [SerializeField] string loseMessage = "ERROU!";
        [SerializeField] Color winColor = new Color(0.35f, 1f, 0.45f);
        [SerializeField] Color loseColor = new Color(1f, 0.35f, 0.3f);

        [Header("Modo teste")]
        [SerializeField] TMP_Text testModeText;

        Coroutine popRoutine;

        void Awake() => HideAll();

        public void HideAll()
        {
            SetActive(transitionPanel, false);
            SetActive(instructionRoot, false);
            SetActive(timerRoot, false);
            if (resultText) resultText.gameObject.SetActive(false);
            if (testModeText) testModeText.gameObject.SetActive(false);
        }

        /// <param name="lives">-1 esconde o contador de vidas (modo teste).</param>
        /// <param name="levelUpTo">Novo nível, se acabou de subir; 0 se não subiu.</param>
        public void ShowTransition(string stage, int lives, int wins, int levelUpTo)
        {
            SetActive(transitionPanel, true);
            if (stageText) stageText.text = stage;
            if (livesText)
            {
                livesText.gameObject.SetActive(lives >= 0);
                livesText.text = "Vidas: " + lives;
            }
            if (winsText) winsText.text = "Vitórias: " + wins;
            if (levelUpText)
            {
                bool levelUp = levelUpTo > 0;
                levelUpText.gameObject.SetActive(levelUp);
                if (levelUp)
                {
                    levelUpText.text = string.Format(levelUpMessage, levelUpTo);
                    Pop(levelUpText.transform);
                }
            }
        }

        public void HideTransition() => SetActive(transitionPanel, false);

        public void ShowInstruction(string instruction, string controls)
        {
            SetActive(instructionRoot, true);
            if (instructionText)
            {
                instructionText.text = string.IsNullOrWhiteSpace(instruction) ? "Jogue!" : instruction;
                Pop(instructionText.transform);
            }
            if (controlsText)
            {
                controlsText.gameObject.SetActive(!string.IsNullOrWhiteSpace(controls));
                controlsText.text = controls;
            }
        }

        public void HideInstruction() => SetActive(instructionRoot, false);

        public void SetTimerVisible(bool visible) => SetActive(timerRoot, visible);

        /// <param name="normalized">1 = tempo cheio, 0 = acabou.</param>
        public void SetTimer(float normalized)
        {
            if (!timerFill) return;
            normalized = Mathf.Clamp01(normalized);
            var rt = timerFill.rectTransform;
            rt.anchorMax = new Vector2(normalized, rt.anchorMax.y);
            timerFill.color = normalized < 0.3f ? timerLowColor : timerColor;
        }

        public void ShowResult(bool won)
        {
            if (!resultText) return;
            resultText.gameObject.SetActive(true);
            resultText.text = won ? winMessage : loseMessage;
            resultText.color = won ? winColor : loseColor;
            Pop(resultText.transform);
        }

        public void HideResult()
        {
            if (resultText) resultText.gameObject.SetActive(false);
        }

        public void SetTestLabel(string text)
        {
            if (!testModeText) return;
            testModeText.gameObject.SetActive(!string.IsNullOrEmpty(text));
            testModeText.text = text;
        }

        void Pop(Transform target)
        {
            if (popRoutine != null) StopCoroutine(popRoutine);
            popRoutine = StartCoroutine(PopRoutine(target));
        }

        static IEnumerator PopRoutine(Transform target)
        {
            const float duration = 0.18f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                if (!target) yield break;
                target.localScale = Vector3.one * Mathf.Lerp(1.6f, 1f, t / duration);
                yield return null;
            }
            if (target) target.localScale = Vector3.one;
        }

        static void SetActive(GameObject go, bool active)
        {
            if (go) go.SetActive(active);
        }
    }
}
