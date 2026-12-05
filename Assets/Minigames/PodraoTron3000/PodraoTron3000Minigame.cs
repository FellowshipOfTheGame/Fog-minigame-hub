using System.Collections.Generic;
using FogHub;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FogHub.Minigames.PodraoTron3000
{
    public class PodraoTron3000Minigame : Minigame
    {
        [Header("Dificuldade: valor no nível 1 → valor no nível máximo")]
        [SerializeField] private int extrasFacil = 1;
        [SerializeField] private int extrasDificil = 4;
        [SerializeField] private float bandejaDurationFacil = 6f;
        [SerializeField] private float bandejaDurationDificil = 3f;

        [Header("Pedido")]
        [Tooltip("Sempre entram no pedido (ex.: pão e salsicha).")]
        [SerializeField] private IngredientData[] obrigatorios;
        [SerializeField] private IngredientData[] carnes;
        [Tooltip("Sorteados conforme a dificuldade (molhos, coberturas).")]
        [SerializeField] private IngredientData[] extras;
        [SerializeField] private OrdemDisplay ordemDisplay;
        [Tooltip("Perde na hora se colocar um ingrediente que não está no pedido.")]
        [SerializeField] private bool perderAoErrar = true;

        [Header("Bandeja (o objeto precisa ter o componente Tray)")]
        [SerializeField] private GameObject bandejaObject;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform targetPoint;

        private readonly List<IngredientData> pedido = new();

        private GameObject currentBandeja;
        private Tray currentTray;
        private float bandejaDuration;
        private float bandejaSpeed;
        private bool entregue;

        // As estações consultam isto antes de deixar o jogador arrastar.
        public bool PodeArrastar => IsPlaying && currentTray != null && !entregue;

        // Chamado quando o jogo começa (logo depois da instrução sumir da tela).
        protected override void OnMinigameStart()
        {
            entregue = false;
            GerarPedido();
            ChangeBandejaDuration(ByDifficulty(bandejaDurationFacil, bandejaDurationDificil));
            SpawnarBandeja();
        }

        private void Update()
        {
            if (!IsPlaying || entregue || currentBandeja == null) return;

            MoverBandeja();

            if (Vector3.Distance(currentBandeja.transform.position, targetPoint.position) < 0.01f)
            {
                Entregar();
            }
        }

        // Chamado quando o jogo termina (vitória, derrota ou fim do tempo).
        // O jogo ainda roda ~1 segundo depois disso, dá para mostrar uma animação.
        protected override void OnMinigameEnd(bool won)
        {
            entregue = true;
        }

        private void GerarPedido()
        {
            pedido.Clear();
            if (obrigatorios != null)
            {
                pedido.AddRange(obrigatorios);
            }
            // Adiciona uma carne
            if (carnes != null && carnes.Length > 0)
            {
                int carneIndex = Random.Range(0, carnes.Length);
                pedido.Add(carnes[carneIndex]);
            }
            if (extras != null && extras.Length > 0)
            {
                // Embaralha uma cópia e pega os primeiros N, sem repetir.
                var sorteio = new List<IngredientData>(extras);
                for (int i = sorteio.Count - 1; i > 0; i--)
                {
                    int j = Random.Range(0, i + 1);
                    (sorteio[i], sorteio[j]) = (sorteio[j], sorteio[i]);
                }
                int quantidade = Mathf.Clamp(
                    Mathf.RoundToInt(ByDifficulty(extrasFacil, extrasDificil)), 0, sorteio.Count);
                pedido.AddRange(sorteio.GetRange(0, quantidade));
            }

            ordemDisplay.Mostrar(pedido);
        }

        private void OnIngredienteAdicionado(IngredientData data)
        {
            if (!IsPlaying || entregue) return;

            if (ordemDisplay != null)
            {
                ordemDisplay.MarcarFeito(data);
            }

            if (perderAoErrar && !pedido.Contains(data))
            {
                entregue = true;
                Lose();
            }

            if (PedidoCompleto())
            {
                entregue = true;
                Win();
            }
        }

        private void Entregar()
        {
            entregue = true;

            if (PedidoCompleto())
            {
                Win();
            }
            else
            {
                Lose();
            }
        }

        private bool PedidoCompleto()
        {
            if (currentTray == null) return false;

            IReadOnlyList<IngredientData> naBandeja = currentTray.Ingredients;
            if (naBandeja.Count != pedido.Count) return false;

            foreach (IngredientData item in pedido)
            {
                if (!Contem(naBandeja, item)) return false;
            }
            return true;
        }

        private static bool Contem(IReadOnlyList<IngredientData> lista, IngredientData item)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i] == item) return true;
            }
            return false;
        }

        public void SpawnarBandeja()
        {
            currentBandeja = Instantiate(bandejaObject, spawnPoint.position, spawnPoint.rotation);
            // Garante que a bandeja fique na cena do minigame, e não na cena ativa do hub.
            SceneManager.MoveGameObjectToScene(currentBandeja, gameObject.scene);
            currentBandeja.SetActive(true);

            currentTray = currentBandeja.GetComponent<Tray>();
            if (currentTray != null)
            {
                currentTray.IngredientAdded += OnIngredienteAdicionado;
            }
            else
            {
                Debug.LogError("PodraoTron3000: o objeto da bandeja precisa do componente Tray.", bandejaObject);
                Debug.LogError("PodraoTron3000: o objeto da bandeja precisa do componente Tray.", bandejaObject);
            }
        }

        private void MoverBandeja()
        {
            currentBandeja.transform.position = Vector3.MoveTowards(
                currentBandeja.transform.position, targetPoint.position, bandejaSpeed * Time.deltaTime);
        }

        public void DestroyBandeja()
        {
            if (currentBandeja == null) return;

            if (currentTray != null)
            {
                currentTray.IngredientAdded -= OnIngredienteAdicionado;
            }
            Destroy(currentBandeja);
            currentBandeja = null;
            currentTray = null;
        }

        public void ChangeBandejaDuration(float newDuration)
        {
            bandejaDuration = Mathf.Max(0.1f, newDuration);
            bandejaSpeed = Vector3.Distance(spawnPoint.position, targetPoint.position) / bandejaDuration;
        }
    }
}