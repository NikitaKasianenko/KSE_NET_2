using UnityEngine;

namespace _Root.Scripts.Player
{
    [RequireComponent(typeof(CharacterMovement))]
    public class PlayerController : MonoBehaviour
    {
        private CharacterMovement movement;

        void Start()
        {
            movement = GetComponent<CharacterMovement>();
        }

        void Update()
        {
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");

            Vector3 moveDirection = transform.right * x + transform.forward * z;
        
            movement.Move(moveDirection);
            if (Input.GetButtonDown("Jump"))
            {
                movement.Jump();
            }
        }
    }
}

