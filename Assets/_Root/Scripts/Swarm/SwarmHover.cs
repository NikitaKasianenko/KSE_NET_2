using UnityEngine;

namespace _Root.Scripts.Swarm
{
    public class SwarmHover : SwarmDesiredVelocityProvider
    {
        [Header("Hover")]
        [SerializeField, Range(0.5f, 6f)] private float hoverHeight = 2.2f;
        [SerializeField, Range(1f, 30f)]  private float heightCorrection  = 12f;  
        [SerializeField] private LayerMask groundMask= ~0;

        [Header("Bob")]
        [SerializeField, Range(0f, 0.5f)] private float bobAmplitude = 0.12f;
        [SerializeField, Range(0.3f, 3f)] private float bobFrequency = 1.1f;

        private float _bobPhase;

        protected override void Awake()
        {
            base.Awake();
            _bobPhase = Random.Range(0f, Mathf.PI * 2f);
        }

        public override Vector3 GetDesiredVelocity()
        {
            float groundY = GetGroundY();
            float targetY = groundY + hoverHeight + Mathf.Sin(Time.time * bobFrequency + _bobPhase) * bobAmplitude;

            float currentY = transform.position.y;
            float yError = targetY - currentY;

            float yDesired = Mathf.Clamp(yError * heightCorrection, -Agent.VelocityLimit, Agent.VelocityLimit);

            return new Vector3(0f, yDesired, 0f);
        }

        private float GetGroundY()
        {
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit,
                    hoverHeight * 3f, groundMask, QueryTriggerInteraction.Ignore))
                return hit.point.y;

            return transform.position.y - hoverHeight;
        }

        private void OnDrawGizmosSelected()
        {
            float groundY = GetGroundY();
            Vector3 targetPos = new Vector3(transform.position.x, groundY + hoverHeight, transform.position.z);

            Gizmos.color = new Color(0f, 0.8f, 1f, 0.6f);
            Gizmos.DrawLine(transform.position, targetPos);
            Gizmos.DrawWireSphere(targetPos, 0.15f);
        }
    }
}
