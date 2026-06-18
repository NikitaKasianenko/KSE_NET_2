using _Root.Scripts.Core;
using _Root.Scripts.Sound;
using UnityEngine;

namespace _Root.Scripts.Interactables
{
    public class CarDoor : MonoBehaviour
    {
        private void OnMouseDown()
        {
            EventBus.RequestFadeOutAndAdvanceDay();
            SoundManager.Instance.PlaySound(SoundType.CarEngine);
        }
    }
}