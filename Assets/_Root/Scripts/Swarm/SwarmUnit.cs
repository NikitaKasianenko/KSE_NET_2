using System;
using _Root.Scripts.Core;
using _Root.Scripts.Data;
using UnityEngine;

namespace _Root.Scripts.Swarm
{
    [RequireComponent(typeof(SwarmAgent))]
    public class SwarmUnit : MonoBehaviour
    {
        [Header("Combat")]
        [SerializeField] private float attackRange = 1.5f;
        [SerializeField] private float attackDamage = 8f;
        [SerializeField] private float attackCooldown = 1.2f;

        public Vector3 AgentVelocity => _agent.Velocity;

        private SwarmAgent _agent;
        private Health _health;
        private float _attackTimer;
        private Transform _player;

        private void Awake()
        {
            _agent = GetComponent<SwarmAgent>();
            _health = GetComponent<Health>();
        }

        private void Start()
        {
            SwarmManager.Instance?.RegisterUnit(this);
  
            _player = SwarmManager.Instance?.PlayerTransform;
        }

        private void OnEnable()
        {
            _health.OnDeath += Die;
            EventBus.OnLevelSetup += OnLevelSetup;   
        }

        private void OnDisable()
        {
            _health.OnDeath -= Die;
            EventBus.OnLevelSetup -= OnLevelSetup;
        }

        private void Update()
        {
            TryAttackPlayer();
        }
        
        void OnLevelSetup(int arg1, LevelData arg2)
        {
            Die();
        }


        private void TryAttackPlayer()
        {
            if (_player == null) return;
            _attackTimer -= Time.deltaTime;
            if (_attackTimer > 0f) return;

            float dist = Vector3.Distance(transform.position, _player.position);
            if (dist > attackRange) return;

            _attackTimer = attackCooldown;
            _player.GetComponent<Health>()?.TakeDamage(attackDamage);
        }
        

        private void Die()
        {
            SwarmManager.Instance?.UnregisterUnit(this);
            // here we can add some VFX sound or something else, but for now just destroy
            Destroy(gameObject);
        }
    }
}
