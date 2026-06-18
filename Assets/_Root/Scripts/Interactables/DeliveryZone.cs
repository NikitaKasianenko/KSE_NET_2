using _Root.Scripts.Data;
using _Root.Scripts.Player;
using UnityEngine;

namespace _Root.Scripts.Interactables
{
    public class DeliveryZone : MonoBehaviour
    {

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Inventory inventory = other.GetComponent<Inventory>();
                PlayerScore score = other.GetComponent<PlayerScore>();

                if (inventory != null && !inventory.IsEmpty && score != null)
                {
                    ItemData item = inventory.currentItem;
                    score.AddPoints(item.cost);
                    inventory.ConsumeItem();
                }
            }
        }
    }
}

