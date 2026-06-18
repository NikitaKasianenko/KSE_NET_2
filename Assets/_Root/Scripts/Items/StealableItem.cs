using _Root.Scripts.Core;
using _Root.Scripts.Data;
using TMPro;
using UnityEngine;

namespace _Root.Scripts.Items
{
    public class StealableItem : MonoBehaviour, IStealable
    {
        public ItemData itemData;

        [Header("World Space UI")]
        public GameObject promptObject; 
        public TextMeshPro floatingText; 
        public float interactionDistance = 3f;
    
        private Transform playerCamera;

        private void Start()
        {
            if (promptObject != null && floatingText != null)
            {
                floatingText.text = $"Click to take: {itemData.itemName}";
                promptObject.SetActive(false);
            }
            if (Camera.main != null) 
            {
                playerCamera = Camera.main.transform;
            }
        }

        private void OnMouseOver()
        {
            if (IsWithinDistance())
            {
                if (promptObject != null) promptObject.SetActive(true);
            }
            else
            {
                if (promptObject != null) promptObject.SetActive(false);
            }
        }

        private void OnMouseExit()
        {
            if (promptObject != null) promptObject.SetActive(false);
        }

        private void OnMouseDown()
        {
            if (IsWithinDistance())
            {
                if (promptObject != null) promptObject.SetActive(false);
                Steal();
            }
        }

        public void Steal()
        {
            EventBus.ItemStolen(itemData, gameObject);
        }

        private bool IsWithinDistance()
        {
            if (playerCamera == null) return false;
        
            return Vector3.Distance(transform.position, playerCamera.position) <= interactionDistance;
        }
    }
}
   