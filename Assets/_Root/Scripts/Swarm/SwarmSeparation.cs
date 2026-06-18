using UnityEngine;

namespace _Root.Scripts.Swarm
{
    public class SwarmSeparation : SwarmDesiredVelocityProvider
    {
        [SerializeField, Range(0.3f, 5f)] private float separationRadius = 1.8f;

        public override Vector3 GetDesiredVelocity()
        {
            var neighbors = SwarmManager.Instance?.ActiveUnits;
            if (neighbors == null || neighbors.Count <= 1) return Vector3.zero;

            Vector3 force = Vector3.zero;
            int count = 0;

            foreach (var unit in neighbors)
            {
                if (unit == null || unit.gameObject == gameObject) continue;
                Vector3 diff = transform.position - unit.transform.position;
                float dist = diff.magnitude;

                if (dist > 0.001f && dist < separationRadius)
                {
                    force += diff.normalized / dist;
                    count++;
                }
            }

            if (count == 0) return Vector3.zero;

            force /= count;
            return force.sqrMagnitude > 0.001f
                ? force.normalized * Agent.VelocityLimit
                : Vector3.zero;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.3f, 0f, 0.2f);
            Gizmos.DrawWireSphere(transform.position, separationRadius);
        }
    }
}