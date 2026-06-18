using _Root.Scripts.Guard.Core;
using UnityEngine;

namespace _Root.Scripts.Guard.Behaviours
{
    public class GuardObstacleAvoidance : GuardDesiredVelocityProvider
    {
        [Header("Center probe")]
        [SerializeField, Range(0.5f, 8f)] private float lookAheadDistance = 2.2f;
        [SerializeField, Range(0.05f, 1f)] private float probeRadius = 0.25f;

        [Header("Side feelers")]
        [SerializeField, Range(0f, 2f)] private float sideOffset = 0.3f;
        [SerializeField, Range(0.5f, 5f)] private float sideAheadDistance = 1.4f;
        [SerializeField, Range(5f, 70f)] private float diagonalAngle = 40f;

        [Header("Multi-height")]
        [SerializeField] private float heightLow = 0.2f;
        [SerializeField] private float heightMid = 0.7f;
        [SerializeField] private float heightHigh = 1.3f;

        [Header("Force")]
        [SerializeField, Range(1f, 50f)] private float avoidStrength = 14f;
        [SerializeField] private LayerMask obstacleMask = ~0;

        [Header("Stuck escape")]
        [SerializeField] private float stuckCheckInterval = 0.25f;
        [SerializeField] private float stuckDistanceThreshold = 0.12f;
        [SerializeField] private float escapeDuration = 0.8f;

        private float stuckTimer;
        private Vector3 lastCheckedPosition;
        private int consecutiveStuckCount;

        private Vector3 escapeDirection;
        private float escapeTimer;
        private bool isBackingUp;
        private float backupTimer;

        protected override void Awake()
        {
            base.Awake();
            lastCheckedPosition = transform.position;
        }

        public override Vector3 GetDesiredVelocity()
        {
            UpdateStuckDetection();

            if (isBackingUp)
            {
                backupTimer -= Time.deltaTime;
                if (backupTimer <= 0f) isBackingUp = false;
                return -transform.forward * Agent.VelocityLimit;
            }

            if (escapeTimer > 0f)
            {
                escapeTimer -= Time.deltaTime;
                return escapeDirection * Agent.VelocityLimit;
            }

            Vector3 forward = GetForward();
            Vector3 result = ComputeAvoidance(forward);

            result.y = 0f;
            return result.sqrMagnitude > 0.001f
                ? result.normalized * Agent.VelocityLimit
                : Vector3.zero;
        }

        private void UpdateStuckDetection()
        {
            stuckTimer -= Time.deltaTime;
            if (stuckTimer > 0f) return;

            stuckTimer = stuckCheckInterval;
            float moved = Vector3.Distance(transform.position, lastCheckedPosition);
            lastCheckedPosition = transform.position;

            if (moved < stuckDistanceThreshold)
            {
                consecutiveStuckCount++;

                if (consecutiveStuckCount >= 3)
                {
                    isBackingUp = true;
                    backupTimer = 0.35f;
                    consecutiveStuckCount = 0;
                }
                else
                {
                    escapeDirection = FindClearestDirection();
                    escapeTimer = escapeDuration;
                }
            }
            else
            {
                consecutiveStuckCount = Mathf.Max(0, consecutiveStuckCount - 1);
            }
        }

        private Vector3 ComputeAvoidance(Vector3 forward)
        {
            Vector3 result = Vector3.zero;
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

            float[] heights = { heightLow, heightMid, heightHigh };
            float heightWeight = 1f / heights.Length;

            foreach (float h in heights)
            {
                Vector3 origin = transform.position + Vector3.up * h;
                result += ComputeAvoidanceAtHeight(origin, forward, right) * heightWeight;
            }

            return result;
        }

        private Vector3 ComputeAvoidanceAtHeight(Vector3 origin, Vector3 forward, Vector3 right)
        {
            Vector3 result = Vector3.zero;

            bool centerBlocked = Physics.SphereCast(origin, probeRadius, forward,
                out RaycastHit centerHit, lookAheadDistance,
                obstacleMask, QueryTriggerInteraction.Ignore);

            float centerClearRatio = 1f;
            if (centerBlocked)
            {
                Vector3 avoid = Vector3.Reflect(forward, centerHit.normal);
                avoid.y = 0f;
                if (avoid.sqrMagnitude < 0.001f)
                    avoid = Vector3.Cross(centerHit.normal, Vector3.up);

                float urgency = 1f - centerHit.distance / lookAheadDistance;
                centerClearRatio = urgency;
                result += avoid.normalized * avoidStrength * urgency;
            }
            else
            {
                centerClearRatio = 0f;
            }
            float sideMultiplier = Mathf.Lerp(0.25f, 1f, centerClearRatio);

            Vector3 diagL = Quaternion.AngleAxis(-diagonalAngle, Vector3.up) * forward;
            Vector3 diagR = Quaternion.AngleAxis(diagonalAngle, Vector3.up) * forward;
            Vector3 leftO = origin - right * sideOffset;
            Vector3 rightO = origin + right * sideOffset;

            float leftScore = 0f, rightScore = 0f;

            if (Physics.Raycast(leftO, forward, out RaycastHit lF, sideAheadDistance, obstacleMask, QueryTriggerInteraction.Ignore))
                leftScore += 1f - lF.distance / sideAheadDistance;

            if (Physics.Raycast(leftO, diagL, out RaycastHit lD, sideAheadDistance, obstacleMask, QueryTriggerInteraction.Ignore))
                leftScore += (1f - lD.distance / sideAheadDistance) * 0.5f;

            if (Physics.Raycast(rightO, forward, out RaycastHit rF, sideAheadDistance, obstacleMask, QueryTriggerInteraction.Ignore))
                rightScore += 1f - rF.distance / sideAheadDistance;

            if (Physics.Raycast(rightO, diagR, out RaycastHit rD, sideAheadDistance, obstacleMask, QueryTriggerInteraction.Ignore))
                rightScore += (1f - rD.distance / sideAheadDistance) * 0.5f;

            float net = (leftScore - rightScore) * avoidStrength * sideMultiplier;
            if (Mathf.Abs(net) > 0.001f)
                result += right * net;

            return result;
        }

        private Vector3 FindClearestDirection()
        {
            float bestScore = -1f;
            Vector3 bestDir = transform.forward;

            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f;
                Vector3 dir = Quaternion.AngleAxis(angle, Vector3.up) * transform.forward;
                float score = ScoreDirection(dir);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestDir = dir;
                }
            }

            bestDir.y = 0f;
            return bestDir.normalized;
        }

        private float ScoreDirection(Vector3 dir)
        {
            float[] heights = { heightLow, heightMid, heightHigh };
            float total = 0f;
            float scanDist = lookAheadDistance * 1.5f;

            foreach (float h in heights)
            {
                Vector3 origin = transform.position + Vector3.up * h;
                float dist = scanDist;

                if (Physics.Raycast(origin, dir, out RaycastHit hit, scanDist, obstacleMask, QueryTriggerInteraction.Ignore))
                    dist = hit.distance;

                total += dist;
            }

            return total;
        }

        private void OnDrawGizmosSelected()
        {
            if (Agent == null) return;
            Vector3 forward = GetForward();
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

            float[] heights = { heightLow, heightMid, heightHigh };
            foreach (float h in heights)
            {
                Vector3 origin = transform.position + Vector3.up * h;
                Gizmos.color = Color.red;
                Gizmos.DrawRay(origin, forward * lookAheadDistance);

                Vector3 diagL = Quaternion.AngleAxis(-diagonalAngle, Vector3.up) * forward;
                Vector3 diagR = Quaternion.AngleAxis(diagonalAngle, Vector3.up) * forward;
                Gizmos.color = new Color(1f, 0.5f, 0f, 0.6f);
                Gizmos.DrawRay(origin - right * sideOffset, forward * sideAheadDistance);
                Gizmos.DrawRay(origin - right * sideOffset, diagL * sideAheadDistance);
                Gizmos.DrawRay(origin + right * sideOffset, forward * sideAheadDistance);
                Gizmos.DrawRay(origin + right * sideOffset, diagR * sideAheadDistance);
            }

            if (escapeTimer > 0f)
            {
                Gizmos.color = Color.magenta;
                Gizmos.DrawRay(transform.position + Vector3.up, escapeDirection * 2f);
            }

            if (isBackingUp)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawRay(transform.position + Vector3.up, -transform.forward * 1.5f);
            }
        }

        private Vector3 GetForward()
        {
            Vector3 f = Agent.Velocity;
            f.y = 0f;
            if (f.sqrMagnitude > 0.01f) return f.normalized;
            f = transform.forward;
            f.y = 0f;
            return f.sqrMagnitude > 0.01f ? f.normalized : Vector3.forward;
        }
    }
}
