using _Root.Scripts.Guard.Core;
using _Root.Scripts.Guard.FSM;
using UnityEngine;

namespace _Root.Scripts.Guard.Behaviours
{
    public class GuardFlee : GuardDesiredVelocityProvider
    {
        [Header("Arrive")]
        [SerializeField] private float arriveSlowRadius = 2.5f;
        [SerializeField] private float reachedDistance  = 1.0f;

        [Header("Flee mix")]
        [SerializeField, Range(0f, 1f)] private float fleeBlend = 0.25f;

        [Header("Wall avoidance")]
        [SerializeField] private LayerMask obstacleMask = ~0;
        [SerializeField, Min(0.1f)] private float lookAhead = 1.15f;
        [SerializeField, Min(0.05f)] private float probeRadius = 0.32f;
        [SerializeField, Min(0.05f)] private float probeHeight = 0.45f;

        public bool HasReachedAlarm { get; private set; }

        private Transform _alarmTarget;
        private GuardVision _vision;

        protected override void Awake()
        {
            base.Awake();
            _vision = GetComponent<GuardVision>();
        }

        private void OnEnable()
        {
            HasReachedAlarm = false;
        }

        public void SetAlarmTarget(Transform alarm)
        {
            _alarmTarget     = alarm;
            HasReachedAlarm = false;
        }

        public override Vector3 GetDesiredVelocity()
        {
            if (_alarmTarget == null) return Vector3.zero;

            Vector3 toAlarm = _alarmTarget.position - transform.position;
            toAlarm.y = 0f;
            float distance = toAlarm.magnitude;

            HasReachedAlarm = distance <= reachedDistance;
            if (HasReachedAlarm) return Vector3.zero;

            float speed = distance < arriveSlowRadius
                ? Agent.VelocityLimit * (distance / arriveSlowRadius)
                : Agent.VelocityLimit;

            Vector3 goalDir = toAlarm / distance;
            Vector3 seekAlarm = goalDir * speed;
            seekAlarm = SteerAroundWalls(seekAlarm, goalDir);

            Vector3 fleePlayer = Vector3.zero;
            if (_vision != null && _vision.Player != null)
            {
                Vector3 awayFromPlayer = transform.position - _vision.Player.position;
                awayFromPlayer.y = 0f;
                if (awayFromPlayer.sqrMagnitude > 0.01f)
                    fleePlayer = awayFromPlayer.normalized * Agent.VelocityLimit;
            }

            return Vector3.Lerp(seekAlarm, fleePlayer, fleeBlend);
        }

        private Vector3 SteerAroundWalls(Vector3 desiredVel, Vector3 flatGoalDir)
        {
            if (desiredVel.sqrMagnitude < 0.0001f) return desiredVel;

            float speed = desiredVel.magnitude;
            Vector3 dir = desiredVel.normalized;
            Vector3 origin = transform.position + Vector3.up * probeHeight;

            if (!IsBlocked(origin, dir, lookAhead))
                return desiredVel;

            const float angleStep = 22.5f;
            float bestDot = -2f;
            Vector3 bestDir = dir;

            for (int i = 1; i <= 8; i++)
            {
                float a = angleStep * i;
                for (int k = 0; k < 2; k++)
                {
                    float yaw = k == 0 ? a : -a;
                    Vector3 test = Quaternion.Euler(0f, yaw, 0f) * dir;
                    test.y = 0f;
                    if (test.sqrMagnitude < 0.01f) continue;
                    test.Normalize();
                    if (IsBlocked(origin, test, lookAhead * 0.9f)) continue;

                    float dot = Vector3.Dot(test, flatGoalDir);
                    if (dot > bestDot)
                    {
                        bestDot = dot;
                        bestDir = test;
                    }
                }
            }

            if (bestDot < -0.5f)
                bestDir = SlideAlongHit(origin, dir, flatGoalDir);

            return bestDir * speed;
        }

        private bool IsBlocked(Vector3 origin, Vector3 dir, float dist)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return true;
            dir.Normalize();

            var hits = Physics.SphereCastAll(origin, probeRadius, dir, dist, obstacleMask, QueryTriggerInteraction.Ignore);
            foreach (var h in hits)
            {
                if (h.collider == null) continue;
                if (h.collider.transform == transform || h.collider.transform.IsChildOf(transform))
                    continue;
                if (h.distance < 0.02f && Vector3.Dot(h.normal, Vector3.up) > 0.65f)
                    continue;
                return true;
            }

            return false;
        }

        private Vector3 SlideAlongHit(Vector3 origin, Vector3 dir, Vector3 flatGoalDir)
        {
            dir.y = 0f;
            dir.Normalize();
            if (!Physics.SphereCast(origin, probeRadius, dir, out RaycastHit hit, lookAhead, obstacleMask,
                    QueryTriggerInteraction.Ignore))
                return dir;

            if (hit.collider != null &&
                (hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform)))
                return dir;

            Vector3 n = hit.normal;
            n.y = 0f;
            if (n.sqrMagnitude < 0.01f) return dir;
            n.Normalize();

            Vector3 slide = Vector3.Cross(Vector3.up, n);
            slide.y = 0f;
            if (slide.sqrMagnitude < 0.01f) return dir;
            slide.Normalize();
            if (Vector3.Dot(slide, flatGoalDir) < 0f) slide = -slide;

            return IsBlocked(origin, slide, lookAhead * 0.55f) ? dir : slide;
        }

        private void OnDrawGizmosSelected()
        {
            if (_alarmTarget == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position + Vector3.up, _alarmTarget.position);
            Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.2f);
            Gizmos.DrawWireSphere(_alarmTarget.position, reachedDistance);
        }
    }
}