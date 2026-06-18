using _Root.Scripts.Core;
using UnityEngine;

namespace _Root.Scripts.Player
{
    public class PlayerScore : MonoBehaviour
    {
        public int levelTarget = 5000; 
        public int totalScore = 0;

        private void Start()
        {
            EventBus.OnItemStored += AddPoints;
            BroadcastScore();
        }

        public void AddPoints(int points)
        {
            totalScore += points;
        
            BroadcastScore();

            if (totalScore >= levelTarget)
            {
                Debug.Log("Level Completed!");
            }
        }

        private void BroadcastScore()
        {
            int remaining = Mathf.Max(0, levelTarget - totalScore);
            EventBus.ScoreChanged(totalScore, levelTarget, remaining);
        }
    
        public void ForceBroadcast()
        {
            BroadcastScore();
        }
    }
}