using _Root.Scripts.Guard.Core;
using UnityEngine;

namespace _Root.Scripts.Guard.Behaviours
{
    public class GuardWander : GuardDesiredVelocityProvider
    {
        [Header("Wander Circle")]
        [SerializeField, Range(0f, 4f)] private float circleDistance = 0f;
        [SerializeField, Range(0.2f, 3f)] private float circleRadius = 1.6f;
        [SerializeField, Range(0.5f, 2f)] private float gizmoHeight = 1.0f;

        [Header("Angle Jitter")]
        [SerializeField, Range(1, 60)] private int angleChangeStep = 18;
        [SerializeField, Range(0f, 1f)] private float changeChance = 0.2f;

        private float angle;

        private void Start()
        {
            angle = Random.Range(0f, 360f);
        }

        public override Vector3 GetDesiredVelocity()
        {
            float rnd = Random.value;
            if (rnd < changeChance)
                angle += angleChangeStep;
            else if (rnd > 1f - changeChance)
                angle -= angleChangeStep;

            Vector3 forwardDir = Agent.Velocity.sqrMagnitude > 0.01f
                ? Agent.Velocity.normalized
                : transform.forward;
            forwardDir.y = 0f;
            if (forwardDir.sqrMagnitude < 0.01f) forwardDir = transform.forward;

            Vector3 circleCenter = transform.position + forwardDir * circleDistance;

            Vector3 displacement = new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                0f,
                Mathf.Sin(angle * Mathf.Deg2Rad)) * circleRadius;

            Vector3 target = circleCenter + displacement;
            Vector3 direction = target - transform.position;
            direction.y = 0f;

            return direction.normalized * Agent.VelocityLimit;
        }

        private void OnDrawGizmosSelected()
        {
            if (Agent == null) return;

            Vector3 forwardDir = Agent.Velocity.sqrMagnitude > 0.01f
                ? Agent.Velocity.normalized
                : transform.forward;
            forwardDir.y = 0f;

            Vector3 chestOffset = Vector3.up * gizmoHeight;
            Vector3 circleCenter = transform.position + chestOffset + forwardDir * circleDistance;

            Gizmos.color = new Color(0.2f, 0.9f, 0.2f, 0.2f);
            Gizmos.DrawWireSphere(circleCenter, circleRadius);

            Vector3 target = circleCenter + new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                0f,
                Mathf.Sin(angle * Mathf.Deg2Rad)) * circleRadius;

            Gizmos.color = Color.green;
            Gizmos.DrawSphere(target, 0.1f);

            Gizmos.color = new Color(0.4f, 1f, 0.4f, 0.8f);
            Gizmos.DrawLine(transform.position + chestOffset, target);
        }
    }
}