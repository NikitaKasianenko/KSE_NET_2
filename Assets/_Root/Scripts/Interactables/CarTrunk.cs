using System;
using _Root.Scripts.Core;
using _Root.Scripts.Data;
using _Root.Scripts.Player;
using TMPro;
using UnityEngine;

namespace _Root.Scripts.Interactables
{
    public class CarTrunk : MonoBehaviour
    {
        [Header("Коробки в багажнике")]
        [Tooltip("Перетащи сюда все заранее расставленные коробки из багажника")]
        public GameObject[] preplacedBoxes; 

        private int currentBoxCount = 0; // Счетчик включенных коробок

        [Header("World Space UI")]
        public GameObject promptObject; 
        public TextMeshPro floatingText; 

        [SerializeField] private Inventory playerInventory;

        private void Start()
        {
            foreach (var box in preplacedBoxes)
            {
                box.SetActive(false);
            }

            if (promptObject != null) promptObject.SetActive(false);
        }

        private void OnEnable()
        {
            EventBus.OnLevelSetup += OnLevelSetup;
        }

        private void OnLevelSetup(int arg1, LevelData _)
        {
            if (arg1 == 1)
            {
                currentBoxCount = 0;
                foreach (var box in preplacedBoxes)
                {
                    box.SetActive(false);
                }
            }
            
        }

        private void OnMouseEnter()
        {
            if (playerInventory == null || playerInventory.IsEmpty) 
            {
                ShowPrompt("Take an item first!");
                return;
            }

            if (currentBoxCount < preplacedBoxes.Length)
            {
                ShowPrompt($"Click to put {playerInventory.currentItem.itemName} in trunk");
            }
            else
            {
                ShowPrompt("Trunk is full!");
            }
        }

        private void OnMouseExit()
        {
            HidePrompt();
        }

        private void OnMouseDown()
        {
            if (playerInventory == null || playerInventory.IsEmpty) return;
            if (currentBoxCount >= preplacedBoxes.Length) return;

            preplacedBoxes[currentBoxCount].SetActive(true);
            currentBoxCount++;

            EventBus.ItemStored(playerInventory.currentItem.cost);

            playerInventory.ConsumeItem();

            HidePrompt();
            OnMouseEnter(); 
        }

        private void ShowPrompt(string text)
        {
            if (floatingText != null) floatingText.text = text;
            if (promptObject != null) promptObject.SetActive(true);
        }

        private void HidePrompt()
        {
            if (promptObject != null) promptObject.SetActive(false);
        }
    }
}