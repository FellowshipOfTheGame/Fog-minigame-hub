using System;
using UnityEngine;

namespace FogHub
{
    /// <summary>
    /// Classe base de todo minigame do hub.
    ///
    /// Como usar:
    ///   1. Crie um script que herda de <see cref="Minigame"/> e coloque-o em um objeto da sua cena
    ///      (o assistente "FoG > Criar novo minigame" já faz isso pra você).
    ///   2. Comece a lógica do jogo em <see cref="OnMinigameStart"/>.
    ///   3. Chame <see cref="Win"/> ou <see cref="Lose"/> quando o jogador vencer ou perder.
    ///      Se o tempo acabar antes disso, o resultado é definido pela opção
    ///      "Vence quando o tempo acaba" do seu MinigameInfo.
    ///   4. Deixe o jogo mais difícil conforme <see cref="Difficulty"/> / <see cref="Level"/> sobem.
    ///
    /// Dificuldade: durante a partida o nível sobe (1, 2, 3... até o máximo). O hub já deixa
    /// o jogo mais rápido (Time.timeScale) e diminui o tempo (duração no nível máximo do
    /// MinigameInfo). O resto é com você: obstáculos mais rápidos, mais inimigos, alvos menores...
    ///
    /// Antes de <see cref="OnMinigameStart"/> o tempo fica congelado (Time.timeScale = 0)
    /// enquanto a instrução aparece na tela. Não altere Time.timeScale nem carregue cenas:
    /// o hub cuida disso.
    /// </summary>
    public abstract class Minigame : MonoBehaviour
    {
        static MinigameRunner Runner => MinigameRunner.Instance;

        /// <summary>True enquanto o jogo está valendo (entre o início e Win/Lose/tempo esgotado).</summary>
        public bool IsPlaying => Runner != null && Runner.IsPlaying(this);

        /// <summary>
        /// Nível atual: 1 (mais fácil) até <see cref="MaxLevel"/>. Sobe durante a partida.
        /// Bom para mudanças "em degraus": <c>if (Level >= 3) { /* mais um inimigo */ }</c>.
        /// Já vale no Start(); no Awake() ainda pode estar desatualizado.
        /// </summary>
        public int Level => Runner != null ? Runner.Level : 1;

        /// <summary>Nível mais alto que a partida alcança.</summary>
        public int MaxLevel => Runner != null ? Runner.MaxLevel : 1;

        /// <summary>
        /// Dificuldade de 0 (nível 1) a 1 (nível máximo). Bom para valores contínuos;
        /// veja <see cref="ByDifficulty"/>.
        /// </summary>
        public float Difficulty => Runner != null ? Runner.Difficulty : 0f;

        /// <summary>Velocidade atual do jogo (Time.timeScale aplicado pelo hub). 1 = normal.</summary>
        public float Speed => Runner != null ? Runner.Speed : 1f;

        /// <summary>Segundos restantes (tempo real).</summary>
        public float TimeLeft => Runner != null ? Runner.TimeLeft : 0f;

        /// <summary>Duração desta rodada em segundos (tempo real; diminui com o nível).</summary>
        public float TimeLimit => Runner != null ? Runner.TimeLimit : 0f;

        /// <summary>
        /// Valor entre <paramref name="easy"/> (nível 1) e <paramref name="hard"/> (nível máximo),
        /// de acordo com a dificuldade atual. Ex.: <c>velocidade = ByDifficulty(3f, 8f);</c>
        /// Para quantidades inteiras: <c>Mathf.RoundToInt(ByDifficulty(2, 6))</c>.
        /// </summary>
        public float ByDifficulty(float easy, float hard) => Mathf.Lerp(easy, hard, Difficulty);

        /// <summary>O jogador venceu. Ignorado se o jogo já terminou.</summary>
        public void Win()
        {
            if (Runner != null) Runner.Report(this, true);
        }

        /// <summary>O jogador perdeu. Ignorado se o jogo já terminou.</summary>
        public void Lose()
        {
            if (Runner != null) Runner.Report(this, false);
        }

        /// <summary>Chamado quando o jogo começa de verdade (depois da instrução sumir).</summary>
        protected virtual void OnMinigameStart() { }

        /// <summary>
        /// Chamado quando o jogo termina, com o resultado. O jogo continua rodando por
        /// ~1 segundo depois disso, então dá para mostrar uma animação de vitória/derrota.
        /// </summary>
        protected virtual void OnMinigameEnd(bool won) { }

        internal void NotifyStart()
        {
            try { OnMinigameStart(); }
            catch (Exception e) { Debug.LogException(e, this); }
        }

        internal void NotifyEnd(bool won)
        {
            try { OnMinigameEnd(won); }
            catch (Exception e) { Debug.LogException(e, this); }
        }
    }
}
