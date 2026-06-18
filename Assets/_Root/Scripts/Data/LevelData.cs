using UnityEngine;

namespace _Root.Scripts.Data
{
    [CreateAssetMenu(fileName = "LevelData", menuName = "Game/LevelData")]
    public class LevelData : ScriptableObject
    {
        public int targetScore;
        public float guardSpeedMultiplier = 2.5f;
        public float guardSteeringMultiplier = 2f;
        public float guardVisionRangeMultiplier = 0.5f;
        public float guardHearingRadiusMultiplier = 2.5f;
    }
}