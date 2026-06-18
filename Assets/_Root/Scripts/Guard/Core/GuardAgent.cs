using System.Linq;
using UnityEngine;

namespace _Root.Scripts.Guard.Core
{
    [RequireComponent(typeof(CharacterController))]
    public class GuardAgent : MonoBehaviour
    {
        [Header("Physics")]
        [SerializeField, Range(0.5f, 10f)] private float mass = 1f;
        [SerializeField, Range(0f, 5f)] private float frictionValue = 0.4f;
        [SerializeField, Range(1f, 100f)] private float velocityLimit = 4.5f;
        [SerializeField, Range(1f, 200f)] private float steeringForceLimit = 5f;
        [SerializeField] private float epsilon = 0.05f;

        [Header("Gravity")]
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float groundCheckDistance = 0.15f;
        [SerializeField] private LayerMask groundMask = ~0;

        private CharacterController cc;
        private Vector3 velocity;
        private Vector3 acceleration;
        private float verticalVelocity;

        private float baseVelocityLimit;
        private float baseSteeringForceLimit;
        private float speedLevelMultiplier = 1f;
        private float lastFsmUnscaledSpeed = -1f;

        public float VelocityLimit => velocityLimit;
        public float SteeringForceLimit => steeringForceLimit;
        public Vector3 Velocity => velocity;

        public void SetMaxSpeed(float speed)
        {
            lastFsmUnscaledSpeed = speed;
            velocityLimit = Mathf.Max(0.1f, speed * speedLevelMultiplier);
        }

        //stops guard completely when entering Attack state, because we don't want him to keep moving when attack
        public void Stop()
        {
            velocity = Vector3.zero;
            acceleration = Vector3.zero;
        }

        private void Awake()
        {
            cc = GetComponent<CharacterController>();
            verticalVelocity = -2f;
            baseVelocityLimit = velocityLimit;
            baseSteeringForceLimit = steeringForceLimit;
        }

        public void ApplyLevelMovementScaling(float speedMultiplier, float steeringMultiplier)
        {
            speedLevelMultiplier = Mathf.Max(0.05f, speedMultiplier);
            steeringMultiplier = Mathf.Max(0.05f, steeringMultiplier);
            steeringForceLimit = baseSteeringForceLimit * steeringMultiplier;
            if (lastFsmUnscaledSpeed >= 0f)
                velocityLimit = Mathf.Max(0.1f, lastFsmUnscaledSpeed * speedLevelMultiplier);
            else
                velocityLimit = Mathf.Max(0.1f, baseVelocityLimit * speedLevelMultiplier);
        }

        public void ApplyForce(Vector3 force)
        {
            acceleration += force / mass;
        }

        private void Update()
        {
            ApplyFriction();
            CollectAndApplySteeringForces();
            IntegrateVelocity();
            MoveWithController();
        }

        private void ApplyFriction()
        {
            if (velocity.magnitude < epsilon) return;
            ApplyForce(-velocity.normalized * frictionValue);
        }

        private void CollectAndApplySteeringForces()
        {
            var providers = GetComponents<GuardDesiredVelocityProvider>();
            var weighted = Vector3.zero;
            var totalWeight = 0f;

            foreach (var p in providers.Where(p => p.enabled))
            {
                weighted += p.GetDesiredVelocity() * p.Weight;
                totalWeight += p.Weight;
            }

            if (totalWeight < 0.001f) return;

            var desired = weighted / totalWeight;
            var steering = desired - velocity;
            ApplyForce(Vector3.ClampMagnitude(steering, steeringForceLimit));
        }

        private void IntegrateVelocity()
        {
            velocity += acceleration * Time.deltaTime;
            velocity = Vector3.ClampMagnitude(velocity, velocityLimit);
            if (velocity.magnitude < epsilon) velocity = Vector3.zero;
            acceleration = Vector3.zero;
        }

        private void MoveWithController()
        {
            bool grounded = IsGrounded();

            if (grounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += gravity * Time.deltaTime;
            verticalVelocity = Mathf.Max(verticalVelocity, gravity);

            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
            Vector3 motion = horizontal + Vector3.up * verticalVelocity;
            cc.Move(motion * Time.deltaTime);

            if (horizontal.sqrMagnitude > epsilon * epsilon)
            {
                Quaternion target = Quaternion.LookRotation(horizontal.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, 12f * Time.deltaTime);
            }
        }

        private bool IsGrounded()
        {
            float r = cc.radius;
            Vector3 bottom = transform.position + cc.center + Vector3.down * (cc.height * 0.5f - r);

            return Physics.SphereCast(
                bottom,
                r * 0.9f,
                Vector3.down,
                out _,
                groundCheckDistance + cc.skinWidth,
                groundMask,
                QueryTriggerInteraction.Ignore);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawRay(transform.position + Vector3.up * 0.5f,
                velocity.normalized * velocityLimit * 0.4f);
        }
    }
}
