using _Root.Scripts.Guard.Core;
using _Root.Scripts.Guard.FSM;
using UnityEngine;

namespace _Root.Scripts.Guard.Behaviours
{
    public class GuardInvestigate : GuardDesiredVelocityProvider
    {
        [SerializeField] private float arriveSlowRadius = 2.5f;
        [SerializeField] private float reachedDistance = 1.2f;

        private GuardVision vision;

        public bool HasReachedDestination { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            vision = GetComponent<GuardVision>();
        }

        private void OnEnable()
        {
            HasReachedDestination = false;
        }

        public override Vector3 GetDesiredVelocity()
        {
            if (!vision.HasLastKnownPosition) return Vector3.zero;

            Vector3 target = vision.LastKnownPlayerPosition;
            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;

            float distance = toTarget.magnitude;
            HasReachedDestination = distance <= reachedDistance;

            if (HasReachedDestination) return Vector3.zero;

            float speed = distance < arriveSlowRadius
                ? Agent.VelocityLimit * (distance / arriveSlowRadius)
                : Agent.VelocityLimit;

            return toTarget.normalized * speed;
        }

        private void OnDrawGizmosSelected()
        {
            if (vision == null || !vision.HasLastKnownPosition) return;

            Gizmos.color = new Color(1f, 0.5f, 0f, 0.9f);
            Gizmos.DrawSphere(vision.LastKnownPlayerPosition, 0.2f);
            Gizmos.DrawLine(transform.position + Vector3.up, vision.LastKnownPlayerPosition);

            Gizmos.color = new Color(1f, 0.5f, 0f, 0.2f);
            Gizmos.DrawWireSphere(vision.LastKnownPlayerPosition, reachedDistance);
        }
    }
}
