using FogHub.Minigames.PodraoTron3000;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FogHub.Minigames.PodraoTron3000
{

    public class ArrastarIngrediente : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private const int DraggingSortingOrder = 1000;

        [SerializeField] private LayerMask trayLayer;
        [SerializeField] private float duracaoRejeicao = 0.15f;

        public IngredientData Data { get; private set; }

        private SpriteRenderer spriteRenderer;
        private Camera cam;
        private bool colocado;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Init(IngredientData data, Camera eventCamera)
        {
            Data = data;
            name = data.displayName;
            spriteRenderer.sprite = data.sprite;
            spriteRenderer.sortingOrder = DraggingSortingOrder; // por cima de tudo
            cam = eventCamera != null ? eventCamera : Camera.main;
        }

        public void SetSortingOrder(int order)
        {
            spriteRenderer.sortingOrder = order; // muda a ordem para ficar acima de tudo
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            transform.position = ScreenToWorld(eventData.position);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!colocado)
            {
                transform.position = ScreenToWorld(eventData.position);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            Vector2 dropPoint = ScreenToWorld(eventData.position);

            Physics2D.SyncTransforms();
            Collider2D hit = Physics2D.OverlapPoint(dropPoint, trayLayer);
            Tray tray = hit != null ? hit.GetComponentInParent<Tray>() : null;

            if (tray != null && tray.TryAdd(this, dropPoint))
            {
                colocado = true;
                return;
            }

            StartCoroutine(RejectAndDestroy());
        }

        private Vector3 ScreenToWorld(Vector2 screenPosition)
        {
            // Câmera ortográfica olhando para +Z; o plano do jogo é Z = 0.
            Vector3 point = cam.ScreenToWorldPoint(
                new Vector3(screenPosition.x, screenPosition.y, -cam.transform.position.z));
            point.z = 0f;
            return point;
        }

        private IEnumerator RejectAndDestroy()
        {
            Vector3 startScale = transform.localScale;
            float t = 0f;

            while (t < duracaoRejeicao)
            {
                t += Time.deltaTime;
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t / duracaoRejeicao);
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}