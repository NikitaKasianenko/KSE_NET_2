using UnityEngine;

namespace _Root.Scripts.Swarm
{
    public class SwarmObstacleAvoidance : SwarmDesiredVelocityProvider
    {
        [Header("Probes")]
        [SerializeField, Range(0.5f, 8f)] private float lookAheadDistance = 2f;
        [SerializeField, Range(0.05f, 1f)] private float probeRadius = 0.2f;
        [SerializeField, Range(5f, 60f)]  private float diagonalAngle = 35f;
        [SerializeField, Range(1f, 50f)]  private float avoidStrength = 16f;
        [SerializeField] private LayerMask obstacleMask  = ~0;

        [Header("Stuck escape")]
        [SerializeField] private float stuckCheckInterval = 0.3f;
        [SerializeField] private float stuckDistanceThreshold = 0.1f;
        [SerializeField] private float escapeDuration = 0.6f;

        private float _stuckTimer;
        private Vector3 _lastCheckedPosition;
        private Vector3 _escapeDirection;
        private float _escapeTimer;
        private int _consecutiveStuck;

        protected override void Awake()
        {
            base.Awake();
            _lastCheckedPosition = transform.position;
        }

        public override Vector3 GetDesiredVelocity()
        {
            UpdateStuckDetection();

            if (_escapeTimer > 0f)
            {
                _escapeTimer -= Time.deltaTime;
                return _escapeDirection * Agent.VelocityLimit;
            }

            Vector3 forward = GetForward();
            Vector3 result  = ComputeAvoidance(forward);

            return result.sqrMagnitude > 0.001f
                ? result.normalized * Agent.VelocityLimit
                : Vector3.zero;
        }

        private Vector3 ComputeAvoidance(Vector3 forward)
        {
            Vector3 result = Vector3.zero;
            Vector3 origin = transform.position;

            if (Physics.SphereCast(origin, probeRadius, forward,
                    out RaycastHit centerHit, lookAheadDistance, obstacleMask, QueryTriggerInteraction.Ignore))
            {
                Vector3 avoid = Vector3.Reflect(forward, centerHit.normal);
                float urgency = 1f - centerHit.distance / lookAheadDistance;
                result += avoid.normalized * avoidStrength * urgency;
            }

            Vector3 diagL = Quaternion.AngleAxis(-diagonalAngle, Vector3.up) * forward;
            Vector3 diagR = Quaternion.AngleAxis( diagonalAngle, Vector3.up) * forward;

            AddRayAvoidance(origin, diagL, ref result);
            AddRayAvoidance(origin, diagR, ref result);

            AddRayAvoidance(origin, Vector3.up,   ref result, 1.2f);
            AddRayAvoidance(origin, Vector3.down, ref result, 1.0f);

            return result;
        }

        private void AddRayAvoidance(Vector3 origin, Vector3 dir, ref Vector3 result, float distMult = 1f)
        {
            float dist = lookAheadDistance * distMult;
            if (Physics.Raycast(origin, dir, out RaycastHit hit, dist, obstacleMask, QueryTriggerInteraction.Ignore))
            {
                float urgency = 1f - hit.distance / dist;
                result += hit.normal * avoidStrength * urgency * 0.5f;
            }
        }

        private void UpdateStuckDetection()
        {
            _stuckTimer -= Time.deltaTime;
            if (_stuckTimer > 0f) return;

            _stuckTimer = stuckCheckInterval;
            float moved = Vector3.Distance(transform.position, _lastCheckedPosition);
            _lastCheckedPosition = transform.position;

            if (moved < stuckDistanceThreshold)
            {
                _consecutiveStuck++;
                if (_consecutiveStuck >= 2)
                {
                    _escapeDirection  = FindClearestDirection();
                    _escapeTimer      = escapeDuration;
                    _consecutiveStuck = 0;
                }
            }
            else
            {
                _consecutiveStuck = Mathf.Max(0, _consecutiveStuck - 1);
            }
        }

        private Vector3 FindClearestDirection()
        {
            float   bestScore = -1f;
            Vector3 bestDir   = transform.up; 

            for (int i = 0; i < 8; i++)
            {
                float   angle = i * 45f;
                Vector3 dir   = Quaternion.AngleAxis(angle, Vector3.up) * transform.forward;
                float   score = ScoreDirection(dir);
                if (score > bestScore) { bestScore = score; bestDir = dir; }
            }

            float scoreUp   = ScoreDirection(Vector3.up);
            float scoreDown = ScoreDirection(Vector3.down);
            if (scoreUp > bestScore)   { bestScore = scoreUp;   bestDir = Vector3.up;   }
            if (scoreDown > bestScore) {                        bestDir = Vector3.down; }

            return bestDir.normalized;
        }

        private float ScoreDirection(Vector3 dir)
        {
            float dist = lookAheadDistance * 2f;
            if (Physics.Raycast(transform.position, dir, out RaycastHit hit,
                    dist, obstacleMask, QueryTriggerInteraction.Ignore))
                dist = hit.distance;
            return dist;
        }

        private Vector3 GetForward()
        {
            if(Agent == null) return transform.forward;
            Vector3 f = Agent.Velocity;
            f.y = 0f;
            if (f.sqrMagnitude > 0.01f) return f.normalized;
            f = transform.forward;
            f.y = 0f;
            return f.sqrMagnitude > 0.01f ? f.normalized : Vector3.forward;
        }
    
    }
}
