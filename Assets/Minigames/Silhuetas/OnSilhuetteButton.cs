using FogHub.Minigames.Silhuetas;
using UnityEngine;
using UnityEngine.UI;

namespace Minigames.Silhuetas
{
    public class OnSilhuetteButton : MonoBehaviour
    {
        [SerializeField] public Image silhuetaIamage;
        [SerializeField] private bool isCorrect;
        [SerializeField] private SilhuetasMinigame silhuetasMinigame;

        public void Initialize(Sprite _sprite, bool _isCorrect,  SilhuetasMinigame _silhuetasMinigame)
        {
            silhuetaIamage.sprite = _sprite;
            isCorrect = _isCorrect;
            silhuetasMinigame = _silhuetasMinigame;
        }

        public void OnClick()
        {
            silhuetasMinigame.SilhuetteGuessResponse(isCorrect);
        }
    }
}
