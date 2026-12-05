using FogHub;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FogHub.Minigames.ExemploBalao
{
    /// <summary>
    /// EXEMPLO de minigame de OBJETIVO: clique no balão antes do tempo acabar.
    /// No ExemploBalao.asset, "Win On Timeout" está desmarcado: se o tempo acabar, perde.
    ///
    /// Como fica mais difícil:
    ///  - contínuo (ByDifficulty): o balão fica mais rápido e menor;
    ///  - em degraus (Level): a partir do nível 3 ele muda de direção do nada;
    ///  - automático (hub): menos tempo (duração no nível máximo) e jogo acelerado.
    /// </summary>
    public class ExemploBalaoMinigame : Minigame
    {
        [SerializeField] SpriteRenderer balao;

        [Header("Dificuldade: valor no nível 1 → valor no nível máximo")]
        [SerializeField] float velocidadeFacil = 3f;
        [SerializeField] float velocidadeDificil = 5.5f;
        [SerializeField] float tamanhoFacil = 1.8f;
        [SerializeField] float tamanhoDificil = 1.1f;

        [Header("A partir do nível 3")]
        [SerializeField] int nivelDoZigueZague = 3;
        [SerializeField] float intervaloZigueZague = 0.6f;

        Camera cam;
        Vector2 velocidade;
        float proximaVirada;

        void Awake()
        {
            cam = Camera.main;
        }

        protected override void OnMinigameStart()
        {
            float speed = ByDifficulty(velocidadeFacil, velocidadeDificil);
            velocidade = Random.insideUnitCircle.normalized * speed;
            balao.transform.localScale = Vector3.one * ByDifficulty(tamanhoFacil, tamanhoDificil);
            proximaVirada = intervaloZigueZague;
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
            if (Level >= nivelDoZigueZague)
            {
                proximaVirada -= Time.deltaTime;
                if (proximaVirada <= 0f)
                {
                    proximaVirada = intervaloZigueZague;
                    velocidade = Random.insideUnitCircle.normalized * velocidade.magnitude;
                }
            }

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
