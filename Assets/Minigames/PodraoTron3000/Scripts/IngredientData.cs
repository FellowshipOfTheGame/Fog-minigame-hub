using UnityEngine;

namespace FogHub.Minigames.PodraoTron3000
{ 
    public enum LayerIngrediente
    {
        Pao = 0,
        Salsicha = 10,
        Recheios = 20,
        EmCima = 30,
        Molhos = 40
    }

    [CreateAssetMenu(fileName = "NovoIngrediente", menuName = "PodraoTron3000/Ingrediente")]
    public class IngredientData : ScriptableObject
    {
        public string id;
        public string displayName;
        public Sprite sprite;

        public LayerIngrediente layer;

        [Tooltip("Ingrediente-base (pão): precisa ser o primeiro e só pode haver um por bandeja.")]
        public bool isBase;

        [Tooltip("Permite colocar o mesmo ingrediente mais de uma vez.")]
        public bool allowDuplicates;
    }
}
