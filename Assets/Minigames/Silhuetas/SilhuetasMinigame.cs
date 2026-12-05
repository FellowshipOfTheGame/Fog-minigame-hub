using System.Collections;
using System.Collections.Generic;
using FogHub;
using Minigames.Silhuetas;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FogHub.Minigames.Silhuetas
{
    /// <summary>
    /// Silhuetas — por Salmaze, Mauricio
    ///
    /// Como funciona:
    ///  - Chame Win() quando o jogador vencer e Lose() quando ele perder.
    ///  - Se o tempo acabar antes, vale a opção "Win On Timeout" do arquivo Silhuetas.asset.
    ///  - IsPlaying diz se o jogo está valendo. Use Time.deltaTime nos movimentos.
    ///  - Dê Play nesta cena para testar: a cada rodada o nível sobe (1, 2, 3...) para você ver todas as dificuldades.
    ///
    /// Dificuldade (o jogo PRECISA ficar mais difícil com o nível):
    ///  - ByDifficulty(fácil, difícil) devolve um valor entre os dois conforme o nível. Ex.: velocidade, quantidade.
    ///  - Level (1 até MaxLevel) serve para mudanças em degraus. Ex.: if (Level >= 3) { mais um inimigo }.
    ///  - O hub já diminui o tempo (Duration At Max Level no Silhuetas.asset) e acelera o jogo (Time.timeScale).
    /// </summary>
    public class SilhuetasMinigame : Minigame
    {
        [Header("Timing")] 
        [SerializeField] private float timeToFlash;
        
        [Header("Dificuldade: valor no nível 1 → valor no nível máximo")]
        [SerializeField] float flashFacil = 1;
        [SerializeField] float flashDificil = 0.3f;
        [SerializeField] private int numeroSilhuetasFacil = 2;
        [SerializeField] int numeroSilhuetasDificil = 6;
        [SerializeField] private List<GameObject> pontosSilheuta1;
        [SerializeField] private List<GameObject> pontosSilheuta2;
        [SerializeField] private List<GameObject> pontosSilheuta3;
        [SerializeField] private List<GameObject> portas;
        [SerializeField] private List<GameObject> portasAbertas;
        [SerializeField] private List<GameObject> silhuetas;
        private float _flashDuracao;
        private int _numeroSilhuetas;
        private List<GameObject> _pontosAdequados;
        private List<GameObject> _silhuetasUsadas;
        private GameObject _silhuetaCorreta;
        private GameObject _pontoEscolhido;
        private int _numeroPontoEscolhido;
        private GameObject _portaAberta;
        private GameObject _silhueta;

        // Chamado quando o jogo começa (logo depois da instrução sumir da tela).
        protected override void OnMinigameStart()
        {
            Debug.Log("1");
            _flashDuracao = ByDifficulty(flashFacil, flashDificil);
            _numeroSilhuetas = (int)ByDifficulty(numeroSilhuetasFacil, numeroSilhuetasDificil);

            switch (Level)
            {
                case 1:
                case 2:
                    _pontosAdequados = pontosSilheuta1;
                    portas[0].SetActive(true);
                    _portaAberta =  portasAbertas[0];
                    break;
                case 3:
                case 4:
                    _pontosAdequados = pontosSilheuta2;
                    portas[1].SetActive(true);
                    _portaAberta =  portasAbertas[1];
                    break;
                case 5:
                    _pontosAdequados = pontosSilheuta3;
                    portas[2].SetActive(true);
                    _portaAberta =  portasAbertas[2];
                    break;
            }
            
            _silhuetasUsadas = PegarAleatorios(silhuetas, _numeroSilhuetas);
            _silhuetaCorreta = _silhuetasUsadas[Random.Range(0, _silhuetasUsadas.Count)];

            _numeroPontoEscolhido = Random.Range(0, _pontosAdequados.Count);
            _pontoEscolhido = _pontosAdequados[_numeroPontoEscolhido];
            
            _silhueta = Instantiate(_silhuetaCorreta, _pontoEscolhido.transform);

            StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            _silhueta.SetActive(false);
            _portaAberta.SetActive(false);
            yield return new WaitForSeconds(timeToFlash);
            _portaAberta.SetActive(true);
            _silhueta.SetActive(true);
            yield return new WaitForSeconds(_flashDuracao);
            _silhueta.SetActive(false);
            _portaAberta.SetActive(false);
        }
        
        List<T> PegarAleatorios<T>(List<T> origem, int quantidade)
        {
            quantidade = Mathf.Clamp(quantidade, 0, origem.Count);

            List<T> copia = new List<T>(origem); // copia para não mexer na original

            // Embaralha só as primeiras "quantidade" posições
            for (int i = 0; i < quantidade; i++)
            {
                int j = Random.Range(i, copia.Count);
                (copia[i], copia[j]) = (copia[j], copia[i]);
            }

            return copia.GetRange(0, quantidade);
        }

        public void DoorButtonFunction(int doorNumber)
        {
            if (doorNumber != _numeroPontoEscolhido)
            {
                Lose();
                return;
            }
            
            LigarTelaDeSilhueta();
        }

        [Header("Parte2")] public GameObject buttonPrefab;
        [SerializeField] private Transform parent;
        [SerializeField] private GameObject textObject;
        
        public void LigarTelaDeSilhueta()
        {
            textObject.SetActive(true);
            parent.gameObject.SetActive(true);
            foreach (var silhueta in _silhuetasUsadas)
            {
                GameObject go = Instantiate(buttonPrefab, parent);
                go.GetComponent<OnSilhuetteButton>().Initialize(
                    silhueta.GetComponent<Image>().sprite,
                    silhueta == _silhuetaCorreta,
                    this
                        );
            }
        }

        public void SilhuetteGuessResponse(bool isCorrect)
        {
            if (isCorrect)
            {
                Win();
            }
            else
            {
                Lose();
            }
        }

        void Update()
        {
            if (!IsPlaying) return;
        }

        // Chamado quando o jogo termina (vitória, derrota ou fim do tempo).
        // O jogo ainda roda ~1 segundo depois disso, dá para mostrar uma animação.
        protected override void OnMinigameEnd(bool won)
        {
        }
    }
}
