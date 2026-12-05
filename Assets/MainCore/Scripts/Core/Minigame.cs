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
    ///
    /// Antes de <see cref="OnMinigameStart"/> o tempo fica congelado (Time.timeScale = 0)
    /// enquanto a instrução aparece na tela. Não altere Time.timeScale nem carregue cenas:
    /// o hub cuida disso.
    /// </summary>
    public abstract class Minigame : MonoBehaviour
    {
        MinigameRunner runner;

        /// <summary>True enquanto o jogo está valendo (entre o início e Win/Lose/tempo esgotado).</summary>
        public bool IsPlaying => runner != null && runner.IsPlaying(this);

        /// <summary>
        /// Nível de dificuldade: começa em 1 e sobe durante a maratona.
        /// Use para deixar o jogo mais difícil (mais inimigos, alvos menores...).
        /// A velocidade (Time.timeScale) já aumenta sozinha.
        /// </summary>
        public int Level => runner != null ? runner.Level : 1;

        /// <summary>Velocidade atual do jogo (Time.timeScale aplicado pelo hub). 1 = normal.</summary>
        public float Speed => runner != null ? runner.Speed : 1f;

        /// <summary>Segundos restantes (tempo do jogo, já acelerado pela velocidade).</summary>
        public float TimeLeft => runner != null ? runner.TimeLeft : 0f;

        /// <summary>Duração total deste minigame em segundos.</summary>
        public float TimeLimit => runner != null ? runner.TimeLimit : 0f;

        /// <summary>O jogador venceu. Ignorado se o jogo já terminou.</summary>
        public void Win()
        {
            if (runner != null) runner.Report(this, true);
        }

        /// <summary>O jogador perdeu. Ignorado se o jogo já terminou.</summary>
        public void Lose()
        {
            if (runner != null) runner.Report(this, false);
        }

        /// <summary>Chamado quando o jogo começa de verdade (depois da instrução sumir).</summary>
        protected virtual void OnMinigameStart() { }

        /// <summary>
        /// Chamado quando o jogo termina, com o resultado. O jogo continua rodando por
        /// ~1 segundo depois disso, então dá para mostrar uma animação de vitória/derrota.
        /// </summary>
        protected virtual void OnMinigameEnd(bool won) { }

        internal void NotifyStart(MinigameRunner owner)
        {
            runner = owner;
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
