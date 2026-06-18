using System.Linq;
using UnityEngine;

namespace _Root.Scripts.Swarm
{
    [RequireComponent(typeof(CharacterController))]
    public class SwarmAgent : MonoBehaviour
    {
        [Header("Physics")]
        [SerializeField, Range(0.5f, 10f)] private float mass = 0.8f;
        [SerializeField, Range(0f, 5f)]    private float frictionValue = 0.5f;
        [SerializeField, Range(1f, 30f)]   private float velocityLimit = 7f;
        [SerializeField, Range(1f, 200f)]  private float steeringForceLimit = 18f;
        [SerializeField] private float epsilon = 0.05f;

        public float VelocityLimit => velocityLimit;
        public Vector3 Velocity => _velocity;

        private CharacterController _cc;
        private Vector3 _velocity;
        private Vector3 _acceleration;
        private SwarmDesiredVelocityProvider[] _providers;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _providers = GetComponents<SwarmDesiredVelocityProvider>();

        }

        public void ApplyForce(Vector3 force)
        {
            _acceleration += force / mass;
        }

        private void Update()
        {
            ApplyFriction();
            ApplyForces();
            ApplyVelocity();
            MoveWithController();
        }

        private void ApplyFriction()
        {
            if (_velocity.magnitude < epsilon) return;
            ApplyForce(-_velocity.normalized * frictionValue);
        }

        private void ApplyForces()
        {
            var weighted= Vector3.zero;
            var totalWeight = 0f;

            foreach (var p in _providers.Where(p => p.enabled))
            {
                weighted += p.GetDesiredVelocity() * p.Weight;
                totalWeight += p.Weight;
            }

            if (totalWeight < 0.001f) return;

            var desired = weighted / totalWeight;
            var steering = desired - _velocity;
            ApplyForce(Vector3.ClampMagnitude(steering, steeringForceLimit));
        }

        private void ApplyVelocity()
        {
            _velocity += _acceleration * Time.deltaTime;
            _velocity = Vector3.ClampMagnitude(_velocity, velocityLimit);
            if (_velocity.magnitude < epsilon) _velocity = Vector3.zero;
            _acceleration = Vector3.zero;
        }

        private void MoveWithController()
        {
            _cc.Move(_velocity * Time.deltaTime);

            Vector3 flat = new Vector3(_velocity.x, 0f, _velocity.z);
            if (flat.sqrMagnitude > epsilon * epsilon)
            {
                Quaternion target = Quaternion.LookRotation(flat.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, 10f * Time.deltaTime);
            }
        }

        public void Stop()
        {
            _velocity = Vector3.zero;
            _acceleration = Vector3.zero;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(transform.position, _velocity.normalized * velocityLimit * 0.4f);
        }
    }
}
