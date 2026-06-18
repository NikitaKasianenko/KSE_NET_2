using System.Collections;
using _Root.Scripts.Data;
using _Root.Scripts.Player;
using UnityEngine;

namespace _Root.Scripts.Core
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private PlayerScore playerScore;
        [SerializeField] private int currentLevel = 0;
        [SerializeField] private LevelData[] levelData;
        public int CurrentLevel => currentLevel;
    
        private void OnEnable()
        {
            EventBus.OnDeliveryDayAdvanceRequest += StartNewDaySequence;
        }

        private void OnDisable()
        {
            EventBus.OnDeliveryDayAdvanceRequest -= StartNewDaySequence;
        }

        private void Start()
        {
            SetupLevel();
        }

        private void StartNewDaySequence()
        {
            StartCoroutine(NewDayRoutine());
        }

        private IEnumerator NewDayRoutine()
        {
            yield return new WaitForSeconds(1.5f);

            if (playerScore.totalScore >= playerScore.levelTarget)
            {
                currentLevel++;
                if (currentLevel >= levelData.Length) currentLevel = 0; 
            }
            SetupLevel();
            yield return new WaitForSeconds(0.5f);
            EventBus.RequestFadeIn();
        }

        private void SetupLevel()
        {
            if (levelData == null || levelData.Length == 0) return;
        
            currentLevel = Mathf.Clamp(currentLevel, 0, levelData.Length - 1);

            var data = levelData[currentLevel];
            playerScore.levelTarget = data.targetScore;
            playerScore.totalScore = 0;
            playerScore.ForceBroadcast();
            EventBus.NotifyLevelSetup(currentLevel, data);
        }
    }
}

