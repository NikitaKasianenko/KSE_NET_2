using _Root.Scripts.Guard.Core;
using _Root.Scripts.Guard.FSM;
using _Root.Scripts.Guard.Utils;
using UnityEngine;

namespace _Root.Scripts.Guard.Behaviours
{
    public class GuardAttack : GuardDesiredVelocityProvider
    {
        [Header("Attack")]
        [SerializeField] private float attackRange = 1.8f;
        [SerializeField] private float attackDamage = 15f;
        [SerializeField, Range(0.5f, 5f)] private float attackCooldown = 1.5f;

        [Header("Movement")]
        [SerializeField] private float arriveSlowRadius = 3.5f;

        private GuardVision vision;
        private GuardAnimatorController animController;
        private float attackTimer;

        public float AttackRange => attackRange;

        public bool IsInAttackRange
        {
            get
            {
                if (vision == null || vision.Player == null) return false;
                return HorizontalDistance() <= attackRange;
            }
        }

        public bool HasPlayerEscaped
        {
            get
            {
                if (vision == null || vision.Player == null) return true;
                return HorizontalDistance() > attackRange * 1.6f;
            }
        }

        private float HorizontalDistance()
        {
            Vector3 toPlayer = vision.Player.position - transform.position;
            toPlayer.y = 0f;
            return toPlayer.magnitude;
        }

        protected override void Awake()
        {
            base.Awake();
            vision = GetComponent<GuardVision>();
            animController = GetComponent<GuardAnimatorController>();
        }

        private void OnEnable()
        {
            attackTimer = attackCooldown * 0.4f; 
        }

        public override Vector3 GetDesiredVelocity()
        {
            if (vision == null || vision.Player == null) return Vector3.zero;

            Vector3 toPlayer = vision.Player.position - transform.position;
            toPlayer.y = 0f;
            float distance = toPlayer.magnitude;

            if (distance <= attackRange * 0.8f) return Vector3.zero;

            float speed = distance < arriveSlowRadius
                ? Agent.VelocityLimit * (distance / arriveSlowRadius)
                : Agent.VelocityLimit;

            return toPlayer.normalized * speed;
        }

        private void Update()
        {
            if (!IsInAttackRange)
            {
                attackTimer = attackCooldown * 0.4f;
                return;
            }

            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                attackTimer = attackCooldown;
                DealDamage();
            }
        }

        private void DealDamage()
        {
            if (vision.Player == null) return;

            animController?.TriggerAttack();

            Health playerHealth = vision.Player.GetComponent<Health>();
            if (playerHealth != null)
                playerHealth.TakeDamage(attackDamage);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, attackRange);

            Gizmos.color = new Color(1f, 0.5f, 0f, 0.15f);
            Gizmos.DrawWireSphere(transform.position, attackRange * 1.6f);
        }
    }
}
