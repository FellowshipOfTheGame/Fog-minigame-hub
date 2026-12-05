using System.Collections.Generic;
using UnityEngine;

namespace FogHub.Minigames.PodraoTron3000
{
    // Mostra o pedido como ícones lado a lado (SpriteRenderers na cena).
    // Ingredientes já colocados ficam apagados.
    public class OrdemDisplay : MonoBehaviour
    {
        [Tooltip("Um SpriteRenderer por ingrediente. Crie tantos quanto o maior pedido possível.")]
        [SerializeField] private SpriteRenderer[] slots;
        [SerializeField] private Color corPendente = Color.white;
        [SerializeField] private Color corFeito = new(1f, 1f, 1f, 0.3f);

        private readonly List<IngredientData> mostrados = new();

        public void Mostrar(IReadOnlyList<IngredientData> pedido)
        {
            mostrados.Clear();

            Debug.Log($"Mostrar: {pedido.Count} itens, {slots.Length} slots");
            if (pedido.Count > slots.Length)
            {
                Debug.LogWarning($"OrderDisplay: o pedido tem {pedido.Count} itens, mas só há {slots.Length} slots.", this);
            }

            for (int i = 0; i < slots.Length; i++)
            {
                bool usado = i < pedido.Count;
                slots[i].gameObject.SetActive(usado);
                if (!usado) continue;

                slots[i].sprite = pedido[i].sprite;
                slots[i].color = corPendente;
                mostrados.Add(pedido[i]);
            }
        }

        public void MarcarFeito(IngredientData data)
        {
            int i = mostrados.IndexOf(data);
            if (i >= 0)
            {
                slots[i].color = corFeito;
            }
        }
    }
}