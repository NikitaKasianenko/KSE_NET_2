using UnityEngine;

namespace _Root.Scripts.Swarm
{
    public class SwarmCohesion : SwarmDesiredVelocityProvider
    {
        [SerializeField, Range(1f, 20f)] private float neighborRadius = 6f;

        public override Vector3 GetDesiredVelocity()
        {
            var neighbors = SwarmManager.Instance?.ActiveUnits;
            if (neighbors == null || neighbors.Count <= 1) return Vector3.zero;

            Vector3 center = Vector3.zero;
            int count = 0;

            foreach (var unit in neighbors)
            {
                if (unit == null || unit.gameObject == gameObject) continue;
                float d = Vector3.Distance(transform.position, unit.transform.position);
                if (d < neighborRadius)
                {
                    center += unit.transform.position;
                    count++;
                }
            }

            if (count == 0) return Vector3.zero;

            center /= count;
            Vector3 toCenter = center - transform.position;
            if (toCenter.sqrMagnitude < 0.001f) return Vector3.zero;

            return toCenter.normalized * Agent.VelocityLimit;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.15f);
            Gizmos.DrawWireSphere(transform.position, neighborRadius);
        }
    }
}