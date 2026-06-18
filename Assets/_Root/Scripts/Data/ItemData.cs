using UnityEngine;

namespace _Root.Scripts.Data
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/ItemData")]
    public class ItemData : ScriptableObject
    {
        public string itemName;
        public int cost;
        public float weight;
    }
}