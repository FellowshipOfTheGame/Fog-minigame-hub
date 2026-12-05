using System;
using System.Collections.Generic;
using UnityEngine;

namespace FogHub.Minigames.PodraoTron3000
{
    // A área de soltura. Precisa de um Collider2D (no próprio objeto ou num filho)
    // em uma layer que esteja no "Tray Layer" do DraggableIngredient.
    public class Tray : MonoBehaviour
    {
        [Tooltip("Ponto onde o pão e a salsicha encaixam.")]
        [SerializeField] private Transform centerPoint;

        [Tooltip("Tamanho da área em volta do centro onde as coberturas podem ficar.")]
        [SerializeField] private Vector2 freeAreaSize = new(2f, 0.4f);

        [Tooltip("Sorting order do sprite da bandeja; ingredientes ficam acima dele.")]
        [SerializeField] private int baseSortingOrder = 10;

        private readonly List<IngredientData> ingredients = new();
        private readonly List<ArrastarIngrediente> placedItems = new();

        public IReadOnlyList<IngredientData> Ingredients => ingredients;
        public event Action<IngredientData> IngredientAdded;

        private Vector3 Center => centerPoint != null ? centerPoint.position : transform.position;

        public bool HasBase
        {
            get
            {
                foreach (IngredientData data in ingredients)
                {
                    if (data.isBase) return true;
                }
                return false;
            }
        }

        public bool CanAccept(IngredientData data)
        {
            if (data.isBase) return !HasBase;                                       // só um pão
            if (!HasBase) return false;                                             // nada antes do pão
            if (!data.allowDuplicates && ingredients.Contains(data)) return false;
            return true;
        }

        public bool TryAdd(ArrastarIngrediente item, Vector2 dropPoint)
        {
            IngredientData data = item.Data;
            if (!CanAccept(data)) return false;

            // Vira filho: passa a andar junto com a bandeja na esteira.
            item.transform.SetParent(transform, worldPositionStays: true);
            item.transform.position = GetSnapPosition(data, dropPoint);
            item.SetSortingOrder(baseSortingOrder + (int)data.layer + ingredients.Count);

            ingredients.Add(data);
            placedItems.Add(item);
            IngredientAdded?.Invoke(data);
            return true;
        }

        // Esvazia a bandeja
        public void Clear()
        {
            foreach (ArrastarIngrediente item in placedItems)
            {
                if (item != null) Destroy(item.gameObject);
            }
            placedItems.Clear();
            ingredients.Clear();
        }

        private Vector3 GetSnapPosition(IngredientData data, Vector2 dropPoint)
        {
            Vector3 center = Center;
            return center;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(Center, freeAreaSize);
        }
    }
}