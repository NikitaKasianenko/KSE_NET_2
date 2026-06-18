using UnityEngine;

namespace _Root.Scripts.Swarm
{
    public class SwarmAlignment : SwarmDesiredVelocityProvider
    {
        [SerializeField, Range(1f, 20f)] private float neighborRadius = 5f;

        public override Vector3 GetDesiredVelocity()
        {
            var neighbors = SwarmManager.Instance?.ActiveUnits;
            if (neighbors == null || neighbors.Count <= 1) return Vector3.zero;

            Vector3 avgVelocity = Vector3.zero;
            int count = 0;

            foreach (var unit in neighbors)
            {
                if (unit == null || unit.gameObject == gameObject) continue;
                float d = Vector3.Distance(transform.position, unit.transform.position);
                if (d < neighborRadius)
                {
                    avgVelocity += unit.AgentVelocity;
                    count++;
                }
            }

            if (count == 0) return Vector3.zero;

            avgVelocity /= count;
            if (avgVelocity.sqrMagnitude < 0.001f) return Vector3.zero;

            return avgVelocity.normalized * Agent.VelocityLimit;
        }
    }
}