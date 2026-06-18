using _Root.Scripts.Core;
using _Root.Scripts.Data;
using UnityEngine;

namespace _Root.Scripts.Player
{
    public class Inventory : MonoBehaviour
    {
        public ItemData currentItem;
        public GameObject currentPhysicalItem; 
        public Transform rightHandPoint; 
        public GameObject emptyHandModel;

        public bool IsEmpty => currentItem == null;

        private void OnEnable()
        {
            EventBus.OnItemStolen += TryAddItem;
        }

        private void OnDisable()
        {
            EventBus.OnItemStolen -= TryAddItem;
        }

        public void TryAddItem(ItemData newItem, GameObject physicalItem)
        {
            if (!IsEmpty) return;

            currentItem = newItem;
            currentPhysicalItem = physicalItem;

            if (emptyHandModel != null) emptyHandModel.SetActive(false);

            physicalItem.transform.SetParent(rightHandPoint);
            physicalItem.transform.localPosition = Vector3.zero;
            physicalItem.transform.localRotation = Quaternion.identity;

            Rigidbody rb = physicalItem.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;
            Collider col = physicalItem.GetComponent<Collider>();
            if (col != null) col.enabled = false;
        }

        public void ConsumeItem()
        {
            if (!IsEmpty)
            {
                Destroy(currentPhysicalItem); 
                currentItem = null;
            
                if (emptyHandModel != null) emptyHandModel.SetActive(true);
            }
        }
    }
}