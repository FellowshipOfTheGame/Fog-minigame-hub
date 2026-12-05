using FogHub;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FogHub.Minigames.Fogzilla
{
    /// <summary>
    /// Fogzilla — por Henrique e Jhonathan
    ///
    /// Como funciona:
    ///  - Chame Win() quando o jogador vencer e Lose() quando ele perder.
    ///  - Se o tempo acabar antes, vale a opção "Win On Timeout" do arquivo Fogzilla.asset.
    ///  - IsPlaying diz se o jogo está valendo. Use Time.deltaTime nos movimentos.
    ///  - Dê Play nesta cena para testar: a cada rodada o nível sobe (1, 2, 3...) para você ver todas as dificuldades.
    ///
    /// Dificuldade (o jogo PRECISA ficar mais difícil com o nível):
    ///  - ByDifficulty(fácil, difícil) devolve um valor entre os dois conforme o nível. Ex.: velocidade, quantidade.
    ///  - Level (1 até MaxLevel) serve para mudanças em degraus. Ex.: if (Level >= 3) { mais um inimigo }.
    ///  - O hub já diminui o tempo (Duration At Max Level no Fogzilla.asset) e acelera o jogo (Time.timeScale).
    /// </summary>
    public class FogzillaMinigame : Minigame
    {
        enum EstadoPersonagem {
            Neutro,
            Aquecendo0,
            Aquecendo1,
            Aquecendo2,
            Atirando,
            Cansado
        }
        
        [Header("UI")]
        [SerializeField] Slider barra;

        [Header("Personagem")]
        [SerializeField] SpriteRenderer personagem;
        [SerializeField] Sprite[] sprites;
        [SerializeField] SpriteRenderer laser;
        [SerializeField] SpriteRenderer explosao;
        EstadoPersonagem estadoAtual = (EstadoPersonagem)(0);

        [Header("Dificuldade: valor no nível 1 → valor no nível máximo")]
        [SerializeField] float perdaFacil = 0.5f;
        [SerializeField] float perdaDificil = 2.0f;

        int apertosQueFaltam;
        
        float cargaFogo;
        float cargaAlvo;
        float cargaAdicionada;
        float cargaDefazada;

        // Chamado quando o jogo começa (logo depois da instrução sumir da tela).
        protected override void OnMinigameStart()
        {
            laser.enabled = false;
            explosao.enabled = false;

            cargaFogo = 0;
            cargaAlvo = 5;
            cargaDefazada = ByDifficulty(perdaFacil, perdaDificil);
            cargaAdicionada = 0.5f;
            AtualizarBarra();
            AtualizarPersonagem(estadoAtual);
            
            //apertosQueFaltam = Mathf.RoundToInt(ByDifficulty(apertosFacil, apertosDificil));
        }

        void Update()
        {
            if (!IsPlaying) return;

            // EXEMPLO: aperte espaço várias vezes (mais vezes nos níveis altos).
            // Apague isto e escreva o seu jogo :)
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            {
                cargaFogo += cargaAdicionada;
                //Debug.Log(cargaFogo);

            }
            cargaFogo -= cargaDefazada * Time.deltaTime;
            cargaFogo = Mathf.Clamp(cargaFogo, 0f, cargaAlvo);
            AtualizarBarra();
            
            AtualizarPersonagem(CalcularEstado());
            
            if (cargaFogo >= cargaAlvo) Win();
        }

        void AtualizarBarra() {
            barra.value = cargaFogo / cargaAlvo;
        }

        EstadoPersonagem CalcularEstado()
        {
            float progresso = cargaFogo / cargaAlvo;

            if (progresso >= 0.75f) return EstadoPersonagem.Aquecendo2;
            if (progresso >= 0.50f) return EstadoPersonagem.Aquecendo1;
            if (progresso >= 0.25f) return EstadoPersonagem.Aquecendo0;
            return EstadoPersonagem.Neutro;
        }

        void AtualizarPersonagem(EstadoPersonagem novoEstado)
        {
            if (novoEstado == estadoAtual) return;

            estadoAtual = novoEstado;
            personagem.sprite = sprites[(int)estadoAtual];
        }

        // Chamado quando o jogo termina (vitória, derrota ou fim do tempo).
        // O jogo ainda roda ~1 segundo depois disso, dá para mostrar uma animação.
        protected override void OnMinigameEnd(bool won)
        {
            if (won) {
                AtualizarPersonagem(EstadoPersonagem.Atirando);
                laser.enabled = true;
                explosao.enabled = true;
            }
            else {
                AtualizarPersonagem(EstadoPersonagem.Cansado);
            }
        }
    }
}
