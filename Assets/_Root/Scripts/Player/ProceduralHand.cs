using System.Collections;
using UnityEngine;

namespace _Root.Scripts.Player
{
    public class ProceduralHand : MonoBehaviour
    {
        public float bobFrequency = 10f;
        public float bobAmplitude = 0.05f;
    
        public float punchDistance = 0.5f;
        public float punchDuration = 0.2f;

        public float punchDamage = 25f;
        public float attackRange = 2f;
        public LayerMask enemyLayer;

        public CharacterController playerController; 
        public Inventory inventory;
        private Camera mainCamera;

        private Vector3 startPosition;
        private float bobTimer = 0f;
        private bool isPunching = false;
        private Vector3 punchOffset = Vector3.zero;

        void Start()
        {
            startPosition = transform.localPosition;
            mainCamera = Camera.main;
        }

        void Update()
        {
            if (Input.GetMouseButtonDown(0) && !isPunching && inventory.IsEmpty)
            {
                StartCoroutine(PunchRoutine());
            }

            Vector3 bobOffset = Vector3.zero;
        
            if (playerController != null && playerController.isGrounded && playerController.velocity.magnitude > 0.1f)
            {
                bobTimer += Time.deltaTime * bobFrequency;
                bobOffset.y = Mathf.Sin(bobTimer) * bobAmplitude;
            }
            else
            {
                bobTimer = 0f; 
            }

            Vector3 targetPosition = startPosition + bobOffset + punchOffset;
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * 15f);
        }

        private IEnumerator PunchRoutine()
        {
            isPunching = true;
        
            float halfDuration = punchDuration / 2f;
            float elapsedTime = 0f;

            while (elapsedTime < halfDuration)
            {
                elapsedTime += Time.deltaTime;
                float zOffset = Mathf.Lerp(0, punchDistance, elapsedTime / halfDuration);
                punchOffset = new Vector3(0, 0, zOffset);
                yield return null;
            }

        
            DealDamage();

            elapsedTime = 0f;

            while (elapsedTime < halfDuration)
            {
                elapsedTime += Time.deltaTime;
                float zOffset = Mathf.Lerp(punchDistance, 0, elapsedTime / halfDuration);
                punchOffset = new Vector3(0, 0, zOffset);
                yield return null;
            }

            punchOffset = Vector3.zero;
            isPunching = false;
        }

        private void DealDamage()
        {
            if (Physics.Raycast(mainCamera.transform.position, mainCamera.transform.forward, out RaycastHit hit, attackRange, enemyLayer))
            {
                Health targetHealth = hit.collider.GetComponent<Health>();
            
                if (targetHealth != null)
                {
                    targetHealth.TakeDamage(punchDamage);
                }
            }
        }
    }
}