using _Root.Scripts.Core;
using TMPro;
using UnityEngine;

namespace _Root.Scripts.UI
{
    public class UIManager : MonoBehaviour
    {
        public TextMeshProUGUI scoreText;      
        public TextMeshProUGUI targetText;     
        public TextMeshProUGUI remainingText;  
        [SerializeField] private TextMeshProUGUI healthText;
        [SerializeField] private Health playerHealth; 

        private void OnEnable()
        {
            EventBus.OnScoreChanged += UpdateScoreUI;
            if (playerHealth != null)
                playerHealth.OnHealthChanged += OnPlayerHealthChanged;
        }

        private void OnDisable()
        {
            EventBus.OnScoreChanged -= UpdateScoreUI;
            if (playerHealth != null)
                playerHealth.OnHealthChanged -= OnPlayerHealthChanged;
        }

        private void Start()
        {
            RefreshHealthUI();
        }

        private void OnPlayerHealthChanged(float _)
        {
            RefreshHealthUI();
        }

        private void RefreshHealthUI()
        {
            if (healthText == null || playerHealth == null) return;
            int cur = Mathf.RoundToInt(playerHealth.CurrentHealth);
            int max = Mathf.RoundToInt(playerHealth.MaxHealth);
            healthText.text = $"HP: {cur}/{max}";
        }

        private void UpdateScoreUI(int currentScore, int target, int remaining)
        {
            if (scoreText != null) 
                scoreText.text = $"Stolen: {currentScore}$";
            
            if (targetText != null) 
                targetText.text = $"Target: {target}$";
            
            if (remainingText != null) 
                remainingText.text = $"Remain: {remaining}$";
        }
    }
}