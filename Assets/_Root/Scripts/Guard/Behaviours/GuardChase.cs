using _Root.Scripts.Guard.Core;
using _Root.Scripts.Guard.FSM;
using UnityEngine;

namespace _Root.Scripts.Guard.Behaviours
{
    public class GuardChase : GuardDesiredVelocityProvider
    {
        [SerializeField, Range(0f, 1.5f)] private float predictionTime = 0.5f;

        private GuardVision vision;

        protected override void Awake()
        {
            base.Awake();
            vision = GetComponent<GuardVision>();
        }

        public override Vector3 GetDesiredVelocity()
        {
            if (vision == null || vision.Player == null) return Vector3.zero;

            Vector3 predictedPosition = vision.Player.position + vision.PlayerVelocity * predictionTime;
            Vector3 toTarget = predictedPosition - transform.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude < 0.01f) return Vector3.zero;

            return toTarget.normalized * Agent.VelocityLimit;
        }

        private void OnDrawGizmosSelected()
        {
            if (vision == null || vision.Player == null) return;

            Vector3 predicted = vision.Player.position + vision.PlayerVelocity * predictionTime;

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(predicted, 0.15f);
            Gizmos.DrawLine(transform.position + Vector3.up, predicted);
        }
    }
}
