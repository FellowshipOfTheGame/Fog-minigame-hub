using System.Collections.Generic;
using FogHub;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FogHub.Minigames.ExemploDesvie
{
    /// <summary>
    /// EXEMPLO de minigame de SOBREVIVÊNCIA: desvie dos meteoros até o tempo acabar.
    /// No ExemploDesvie.asset, "Win On Timeout" está marcado: sobreviveu até o fim, venceu.
    /// (Por isso a duração no nível máximo é igual à do nível 1: menos tempo deixaria mais fácil.)
    ///
    /// Como fica mais difícil:
    ///  - contínuo (ByDifficulty): meteoros mais frequentes e mais rápidos;
    ///  - em degraus (Level): a partir do nível 3 os meteoros ficam maiores;
    ///  - automático (hub): jogo acelerado.
    /// </summary>
    public class ExemploDesvieMinigame : Minigame
    {
        [SerializeField] SpriteRenderer jogador;
        [Tooltip("Objeto desativado na cena, usado como molde para criar os meteoros.")]
        [SerializeField] SpriteRenderer moldeMeteoro;
        [SerializeField] float velocidadeJogador = 9f;

        [Header("Dificuldade: valor no nível 1 → valor no nível máximo")]
        [SerializeField] float intervaloFacil = 0.5f;
        [SerializeField] float intervaloDificil = 0.2f;
        [SerializeField] float velocidadeMeteoroFacil = 6f;
        [SerializeField] float velocidadeMeteoroDificil = 9f;

        [Header("A partir do nível 3")]
        [SerializeField] int nivelDosMeteorosGrandes = 3;
        [SerializeField] float escalaMeteoroGrande = 1.4f;

        readonly List<SpriteRenderer> meteoros = new List<SpriteRenderer>();
        Camera cam;
        float proximoMeteoro;
        float intervalo;
        float velocidadeMeteoro;

        void Awake()
        {
            cam = Camera.main;
        }

        protected override void OnMinigameStart()
        {
            intervalo = ByDifficulty(intervaloFacil, intervaloDificil);
            velocidadeMeteoro = ByDifficulty(velocidadeMeteoroFacil, velocidadeMeteoroDificil);
            if (Level >= nivelDosMeteorosGrandes)
                moldeMeteoro.transform.localScale *= escalaMeteoroGrande;
            proximoMeteoro = 0f;
        }

        void Update()
        {
            if (!IsPlaying) return;

            MoverJogador();
            GerarMeteoros();
            MoverMeteoros();
        }

        void MoverJogador()
        {
            float direcao = 0f;
            var teclado = Keyboard.current;
            if (teclado != null)
            {
                if (teclado.leftArrowKey.isPressed || teclado.aKey.isPressed) direcao -= 1f;
                if (teclado.rightArrowKey.isPressed || teclado.dKey.isPressed) direcao += 1f;
            }

            float limite = cam.orthographicSize * cam.aspect - jogador.bounds.extents.x;
            var pos = jogador.transform.position;
            pos.x = Mathf.Clamp(pos.x + direcao * velocidadeJogador * Time.deltaTime, -limite, limite);
            jogador.transform.position = pos;
        }

        void GerarMeteoros()
        {
            proximoMeteoro -= Time.deltaTime;
            if (proximoMeteoro > 0f) return;
            proximoMeteoro = intervalo;

            float largura = cam.orthographicSize * cam.aspect;
            var meteoro = Instantiate(moldeMeteoro, moldeMeteoro.transform.parent);
            meteoro.transform.position = new Vector3(Random.Range(-largura, largura), cam.orthographicSize + 1f, 0f);
            meteoro.gameObject.SetActive(true);
            meteoros.Add(meteoro);
        }

        void MoverMeteoros()
        {
            Bounds corpo = jogador.bounds;
            for (int i = meteoros.Count - 1; i >= 0; i--)
            {
                var meteoro = meteoros[i];
                meteoro.transform.position += Vector3.down * (velocidadeMeteoro * Time.deltaTime);

                // Colisão simples: o círculo do meteoro encosta no retângulo do jogador?
                Vector2 centro = meteoro.transform.position;
                Vector2 maisProximo = corpo.ClosestPoint(centro);
                if (Vector2.Distance(centro, maisProximo) < meteoro.bounds.extents.x * 0.85f)
                {
                    Lose();
                    return;
                }

                if (centro.y < -cam.orthographicSize - 2f)
                {
                    Destroy(meteoro.gameObject);
                    meteoros.RemoveAt(i);
                }
            }
        }

        protected override void OnMinigameEnd(bool won)
        {
            jogador.color = won ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.35f, 0.3f);
        }
    }
}
