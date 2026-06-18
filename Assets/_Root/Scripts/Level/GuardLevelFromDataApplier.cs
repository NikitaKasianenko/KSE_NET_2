using _Root.Scripts.Core;
using _Root.Scripts.Data;
using _Root.Scripts.Guard.Core;
using _Root.Scripts.Guard.FSM;
using UnityEngine;

namespace _Root.Scripts.Level
{
    public class GuardLevelFromDataApplier : MonoBehaviour
    {
        private void OnEnable()
        {
            EventBus.OnLevelSetup += Apply;
        }

        private void OnDisable()
        {
            EventBus.OnLevelSetup -= Apply;
        }

        private void Apply(int _, LevelData data)
        {
            if (data == null) return;

            var agents = FindObjectsByType<GuardAgent>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var agent in agents)
            {
                agent.ApplyLevelMovementScaling(data.guardSpeedMultiplier, data.guardSteeringMultiplier);
                var vision = agent.GetComponent<GuardVision>();
                if (vision != null)
                    vision.ApplyLevelSensoryScaling(data.guardVisionRangeMultiplier, data.guardHearingRadiusMultiplier);
            }
        }
    }
}