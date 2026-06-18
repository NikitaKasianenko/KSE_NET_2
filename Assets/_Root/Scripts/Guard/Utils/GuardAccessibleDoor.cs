using System.Collections;
using _Root.Scripts.Guard.Core;
using SojaExiles;
using UnityEngine;

namespace _Root.Scripts.Guard.Utils
{
    public class GuardAccessibleDoor : MonoBehaviour
    {
        [SerializeField] private float closeDelay = 2f;

        private opencloseDoor door;
        private opencloseDoor1 door1;
        private Animator doorAnimator;
        private bool isOpen;
        private Coroutine closeCoroutine;
        private int guardsInside;

        private void Awake()
        {
            door = GetComponentInParent<opencloseDoor>();
            door1 = GetComponentInParent<opencloseDoor1>();

            if (door != null)
                doorAnimator = door.openandclose;
            else if (door1 != null)
                doorAnimator = door1.openandclose1;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<GuardAgent>() == null) return;

            guardsInside++;

            if (closeCoroutine != null)
            {
                StopCoroutine(closeCoroutine);
                closeCoroutine = null;
            }

            OpenDoor();
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<GuardAgent>() == null) return;

            guardsInside = Mathf.Max(0, guardsInside - 1);

            if (guardsInside == 0)
                closeCoroutine = StartCoroutine(CloseAfterDelay());
        }

        private void OpenDoor()
        {
            if (isOpen || doorAnimator == null) return;
            isOpen = true;

            if (door != null)
            {
                door.open = true;
                doorAnimator.Play("Opening");
            }
            else if (door1 != null)
            {
                door1.open = true;
                doorAnimator.Play("Opening 1");
            }
        }

        private IEnumerator CloseAfterDelay()
        {
            yield return new WaitForSeconds(closeDelay);
            CloseDoor();
        }

        private void CloseDoor()
        {
            if (!isOpen || doorAnimator == null) return;
            isOpen = false;

            if (door != null)
            {
                door.open = false;
                doorAnimator.Play("Closing");
            }
            else if (door1 != null)
            {
                door1.open = false;
                doorAnimator.Play("Closing 1");
            }
        }

        private void OnDrawGizmosSelected()
        {
            Collider col = GetComponent<Collider>();
            if (col == null) return;
            Gizmos.color = new Color(0f, 0.8f, 1f, 0.3f);
            Gizmos.matrix = transform.localToWorldMatrix;
            if (col is BoxCollider box)
                Gizmos.DrawCube(box.center, box.size);
        }
    }
}
