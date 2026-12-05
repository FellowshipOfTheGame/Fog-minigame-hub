using FogHub;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FogHub.Minigames.ExemploBalao
{
    /// <summary>
    /// EXEMPLO de minigame de OBJETIVO: clique no balão antes do tempo acabar.
    /// No ExemploBalao.asset, "Win On Timeout" está desmarcado: se o tempo acabar, perde.
    /// </summary>
    public class ExemploBalaoMinigame : Minigame
    {
        [SerializeField] SpriteRenderer balao;
        [SerializeField] float velocidadeBase = 3f;

        Camera cam;
        Vector2 velocidade;

        void Awake()
        {
            cam = Camera.main;
        }

        protected override void OnMinigameStart()
        {
            // Dificuldade: a cada nível o balão fica mais rápido e menor.
            float speed = velocidadeBase + (Level - 1) * 1.5f;
            velocidade = Random.insideUnitCircle.normalized * speed;
            balao.transform.localScale = Vector3.one * Mathf.Max(0.7f, 1.8f - (Level - 1) * 0.2f);
        }

        void Update()
        {
            if (!IsPlaying) return;

            MoverBalao();

            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                Vector2 clique = cam.ScreenToWorldPoint(mouse.position.ReadValue());
                float raio = balao.bounds.extents.x;
                if (Vector2.Distance(clique, balao.transform.position) <= raio)
                    Win();
            }
        }

        void MoverBalao()
        {
            float raio = balao.bounds.extents.x;
            float limiteY = cam.orthographicSize - raio;
            float limiteX = cam.orthographicSize * cam.aspect - raio;

            Vector2 pos = (Vector2)balao.transform.position + velocidade * Time.deltaTime;
            if (Mathf.Abs(pos.x) > limiteX) { velocidade.x = -velocidade.x; pos.x = Mathf.Clamp(pos.x, -limiteX, limiteX); }
            if (Mathf.Abs(pos.y) > limiteY) { velocidade.y = -velocidade.y; pos.y = Mathf.Clamp(pos.y, -limiteY, limiteY); }
            balao.transform.position = pos;
        }

        protected override void OnMinigameEnd(bool won)
        {
            if (won) balao.gameObject.SetActive(false); // estourou!
            else balao.color = Color.gray;
        }
    }
}
