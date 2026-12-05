using System.Collections.Generic;
using FogHub;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FogHub.Minigames.ExemploDesvie
{
    /// <summary>
    /// EXEMPLO de minigame de SOBREVIVÊNCIA: desvie dos meteoros até o tempo acabar.
    /// No ExemploDesvie.asset, "Win On Timeout" está marcado: sobreviveu até o fim, venceu.
    /// </summary>
    public class ExemploDesvieMinigame : Minigame
    {
        [SerializeField] SpriteRenderer jogador;
        [Tooltip("Objeto desativado na cena, usado como molde para criar os meteoros.")]
        [SerializeField] SpriteRenderer moldeMeteoro;
        [SerializeField] float velocidadeJogador = 9f;
        [SerializeField] float velocidadeMeteoro = 7f;
        [SerializeField] float intervaloEntreMeteoros = 0.45f;

        readonly List<SpriteRenderer> meteoros = new List<SpriteRenderer>();
        Camera cam;
        float proximoMeteoro;

        void Awake()
        {
            cam = Camera.main;
        }

        protected override void OnMinigameStart()
        {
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

            // Dificuldade: mais meteoros a cada nível.
            proximoMeteoro = Mathf.Max(0.12f, intervaloEntreMeteoros - (Level - 1) * 0.08f);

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

                if (centro.y < -cam.orthographicSize - 1f)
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
