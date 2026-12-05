using System.Collections;
using System.Collections.Generic;
using FogHub;
using UnityEngine;

namespace Minigames.ChuvaDePalavras
{
    /// <summary>
    /// Chuva de Palavras — por Salmaze, Mauricio
    ///
    /// Como funciona:
    ///  - Chame Win() quando o jogador vencer e Lose() quando ele perder.
    ///  - Se o tempo acabar antes, vale a opção "Win On Timeout" do arquivo ChuvaDePalavras.asset.
    ///  - IsPlaying diz se o jogo está valendo. Use Time.deltaTime nos movimentos.
    ///  - Dê Play nesta cena para testar: a cada rodada o nível sobe (1, 2, 3...) para você ver todas as dificuldades.
    ///
    /// Dificuldade (o jogo PRECISA ficar mais difícil com o nível):
    ///  - ByDifficulty(fácil, difícil) devolve um valor entre os dois conforme o nível. Ex.: velocidade, quantidade.
    ///  - Level (1 até MaxLevel) serve para mudanças em degraus. Ex.: if (Level >= 3) { mais um inimigo }.
    ///  - O hub já diminui o tempo (Duration At Max Level no ChuvaDePalavras.asset) e acelera o jogo (Time.timeScale).
    /// </summary>
    public class ChuvaDePalavrasMinigame : Minigame
    {
        [Header("Dificuldade: valor no nível 1 → valor no nível máximo")]
        [SerializeField] float velocidadeQuedaFacil = 3;
        [SerializeField] float velocidadeQuedaDificil = 10;
        [SerializeField] float spawnRateFacil = 3;
        [SerializeField] float spawnRateDificil = 1;
        private float _spawnRate;
        private float _velocidade;

        [Header("Palavras")] 
        [SerializeField] private GameObject wordPrefab;
        [SerializeField] private GameObject canvasObject;
        [SerializeField] List<string> palavrasRelacionadas;
        [SerializeField] List<string> palavrasNaoRelacionadas;
        [SerializeField] GameObject limiteEsquerda;
        [SerializeField] GameObject limiteDireita;
        [SerializeField] GameObject limiteInferior;
        [SerializeField] GameObject limiteSuperior;
        [SerializeField] private GameObject cover;


        // Chamado quando o jogo começa (logo depois da instrução sumir da tela).
        protected override void OnMinigameStart()
        {
            _velocidade = ByDifficulty(velocidadeQuedaFacil, velocidadeQuedaDificil);
            _spawnRate = ByDifficulty(spawnRateFacil, spawnRateDificil);
            StartCoroutine(SpawnarPalavras());
        }
        
        void Update()
        {
            if (!IsPlaying) return;
        }

        private IEnumerator SpawnarPalavras()
        {
            while (IsPlaying)
            {
                GameObject go = Instantiate(wordPrefab, canvasObject.transform);
                go.transform.position = new Vector3(
                    Random.Range(limiteEsquerda.transform.position.x,limiteDireita.transform.position.x),
                    limiteSuperior.transform.position.y, 0);
                
                // Escolher palavra aleatória
                int rand = Random.Range(0, palavrasRelacionadas.Count +  palavrasNaoRelacionadas.Count);
                
                string palavra;
                bool isRelated;
                if (rand < palavrasRelacionadas.Count)
                {
                    isRelated = true;
                    palavra = palavrasRelacionadas[rand];
                }
                else
                {
                    isRelated = false;
                    palavra = palavrasNaoRelacionadas[rand - palavrasRelacionadas.Count];
                }
                
                go.GetComponent<OnWord>().Initialize(this, isRelated, limiteInferior.transform, _velocidade, palavra);
                yield return new WaitForSeconds(_spawnRate);
            }
        }

        // Chamado quando o jogo termina (vitória, derrota ou fim do tempo).
        // O jogo ainda roda ~1 segundo depois disso, dá para mostrar uma animação.
        protected override void OnMinigameEnd(bool won)
        {
            cover?.SetActive(true);
        }
    }
}
