using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace FogHub.Minigames.PodraoTron3000
{
    public class MonteIngrediente : MonoBehaviour, IBeginDragHandler, IDragHandler
    {
        [SerializeField] private PodraoTron3000Minigame minigame;
        [SerializeField] private IngredientData ingrediente;
        [SerializeField] private ArrastarIngrediente ingredientePrefab;

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (ingrediente == null || ingredientePrefab == null) return;
            if (minigame != null && !minigame.PodeArrastar) return;

            ArrastarIngrediente copia = Instantiate(ingredientePrefab, transform.position, Quaternion.identity);
            // Mantém a cópia na cena do minigame, e não na cena ativa do hub.
            SceneManager.MoveGameObjectToScene(copia.gameObject, gameObject.scene);
            copia.Init(ingrediente, eventData.pressEventCamera);

            // A partir daqui, OnDrag e OnEndDrag vão para a cópia, não para a estação.
            eventData.pointerDrag = copia.gameObject;
            ExecuteEvents.Execute(copia.gameObject, eventData, ExecuteEvents.beginDragHandler);
        }

        // Precisa existir: o EventSystem só inicia um arrasto em objetos com IDragHandler.
        public void OnDrag(PointerEventData eventData) { }
    }
}
