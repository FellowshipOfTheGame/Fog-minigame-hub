using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FogHub.UI
{
    /// <summary>Cartão de um minigame na tela de seleção.</summary>
    public class MinigameCard : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image thumbnail;
        [Tooltip("Mostra a instrução do jogo quando ele não tem thumbnail.")]
        [SerializeField] TMP_Text placeholderText;
        [SerializeField] TMP_Text titleText;
        [SerializeField] TMP_Text authorText;
        [SerializeField] TMP_Text recordText;

        public Button Button => button;

        public void Setup(MinigameInfo info, Action<MinigameInfo> onClick)
        {
            bool hasThumb = info.thumbnail != null;
            if (thumbnail)
            {
                thumbnail.sprite = info.thumbnail;
                thumbnail.preserveAspect = true;
                thumbnail.color = hasThumb ? Color.white : thumbnail.color;
            }
            if (placeholderText)
            {
                placeholderText.gameObject.SetActive(!hasThumb);
                placeholderText.text = info.instruction;
            }
            if (titleText) titleText.text = info.displayName;
            if (authorText) authorText.text = string.IsNullOrWhiteSpace(info.author) ? "" : "por " + info.author;
            if (recordText)
            {
                int best = info.BestScore;
                recordText.gameObject.SetActive(best > 0);
                recordText.text = "Recorde: " + best;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick(info));
        }
    }
}
