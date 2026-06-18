using UnityEngine;

namespace _Root.Scripts.Guard.FSM
{
    public class GuardVision : MonoBehaviour
    {
        [Header("Vision cone")]
        [SerializeField] private float visionRange = 12f;
        [SerializeField, Range(0f, 180f)] private float visionAngle = 70f;
        [SerializeField] private LayerMask visionBlockerMask = ~0;

        [Header("Hearing")]
        [SerializeField] private float hearingRadius = 6f;
        [SerializeField] private float hearingMinSpeed = 0.5f;

        [Header("References")]
        [SerializeField] private Transform player;

        [Header("Sight smoothing")]
        [SerializeField] private float sightHoldTime = 0.6f;
        [SerializeField] private float hearingHoldTime = 0.4f;

        public bool CanSeePlayer { get; private set; }
        public bool CanHearPlayer { get; private set; }

        private float sightTimer;
        private float hearingTimer;
        public Transform Player => player;
        public Vector3 PlayerVelocity { get; private set; }
        public Vector3 LastKnownPlayerPosition { get; private set; }
        public bool HasLastKnownPosition { get; private set; }

        private Vector3 lastPlayerPosition;
        private CharacterController playerController;

        private float baseVisionRange;
        private float baseHearingRadius;

        private void Awake()
        {
            baseVisionRange = visionRange;
            baseHearingRadius = hearingRadius;
        }

        public void ApplyLevelSensoryScaling(float visionRangeMultiplier, float hearingRadiusMultiplier)
        {
            visionRangeMultiplier = Mathf.Max(0.05f, visionRangeMultiplier);
            hearingRadiusMultiplier = Mathf.Max(0.05f, hearingRadiusMultiplier);
            visionRange = baseVisionRange * visionRangeMultiplier;
            hearingRadius = baseHearingRadius * hearingRadiusMultiplier;
        }

        private void Start()
        {
            if (player == null)
            {
                GameObject found = GameObject.FindGameObjectWithTag("Player");
                if (found != null) player = found.transform;
            }

            if (player != null)
            {
                playerController = player.GetComponent<CharacterController>();
                lastPlayerPosition = player.position;
            }
        }

        private void Update()
        {
            if (player == null) return;

            UpdatePlayerVelocity();

            if (CheckVision()) sightTimer = sightHoldTime;
            else sightTimer = Mathf.Max(0f, sightTimer - Time.deltaTime);

            if (CheckHearing()) hearingTimer = hearingHoldTime;
            else hearingTimer = Mathf.Max(0f, hearingTimer - Time.deltaTime);

            CanSeePlayer = sightTimer > 0f;
            CanHearPlayer = hearingTimer > 0f;

            if (CanSeePlayer || CanHearPlayer)
            {
                LastKnownPlayerPosition = player.position;
                HasLastKnownPosition = true;
            }
        }

        private void UpdatePlayerVelocity()
        {
            if (playerController != null)
            {
                PlayerVelocity = playerController.velocity;
            }
            else
            {
                PlayerVelocity = (player.position - lastPlayerPosition) / Mathf.Max(Time.deltaTime, 0.0001f);
                lastPlayerPosition = player.position;
            }

            PlayerVelocity = new Vector3(PlayerVelocity.x, 0f, PlayerVelocity.z);
        }

        private bool CheckVision()
        {
            Vector3 eyePos = transform.position + Vector3.up * 1.5f;
            Vector3 playerPos = player.position + Vector3.up * 1.0f;
            Vector3 toPlayer = playerPos - eyePos;
            float dist = toPlayer.magnitude;

            if (dist > visionRange) return false;

            if (dist <= 2f) return true;

            float angle = Vector3.Angle(transform.forward, toPlayer);
            if (angle > visionAngle * 0.5f) return false;

            if (Physics.Raycast(eyePos, toPlayer.normalized, out RaycastHit hit,
                    dist, visionBlockerMask, QueryTriggerInteraction.Ignore))
            {
                return hit.transform == player || hit.transform.IsChildOf(player);
            }

            return true;
        }

        private bool CheckHearing()
        {
            float distance = Vector3.Distance(transform.position, player.position);
            if (distance > hearingRadius) return false;

            return PlayerVelocity.magnitude > hearingMinSpeed;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 eyePos = transform.position + Vector3.up * 1.5f;

            Gizmos.color = new Color(1f, 0.85f, 0f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, hearingRadius);

            Quaternion leftRot = Quaternion.AngleAxis(-visionAngle * 0.5f, Vector3.up);
            Quaternion rightRot = Quaternion.AngleAxis(visionAngle * 0.5f, Vector3.up);

            Vector3 leftDir = leftRot * transform.forward;
            Vector3 rightDir = rightRot * transform.forward;

            Gizmos.color = CanSeePlayer ? Color.red : new Color(1f, 1f, 0f, 0.8f);
            Gizmos.DrawRay(eyePos, leftDir * visionRange);
            Gizmos.DrawRay(eyePos, rightDir * visionRange);
            Gizmos.DrawRay(eyePos, transform.forward * visionRange);

            Vector3 prev = eyePos + leftDir * visionRange;
            for (int i = 1; i <= 8; i++)
            {
                float t = i / 8f;
                float a = Mathf.Lerp(-visionAngle * 0.5f, visionAngle * 0.5f, t);
                Vector3 dir = Quaternion.AngleAxis(a, Vector3.up) * transform.forward;
                Vector3 curr = eyePos + dir * visionRange;
                Gizmos.DrawLine(prev, curr);
                prev = curr;
            }
        }
    }
}
