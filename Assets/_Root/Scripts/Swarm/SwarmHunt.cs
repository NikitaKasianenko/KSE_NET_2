using System;
using UnityEngine;

namespace _Root.Scripts.Swarm
{
    public class SwarmHunt : SwarmDesiredVelocityProvider
    {
        [SerializeField, Range(0f, 1.5f)] private float predictionTime = 0.45f;
        [SerializeField]                  private float arriveSlowRadius = 3f;

        private Transform       _player;
        private CharacterController _playerCC;
        
        private void Start()
        {
            _player   = SwarmManager.Instance.PlayerTransform;
            _playerCC = _player.GetComponent<CharacterController>();
        }

        public override Vector3 GetDesiredVelocity()
        {
            if (_player == null) return Vector3.zero;

            Vector3 playerVel = _playerCC != null
                ? _playerCC.velocity
                : Vector3.zero;

            Vector3 predicted = _player.position + playerVel * predictionTime;
            Vector3 toTarget  = predicted - transform.position;

            float dist  = toTarget.magnitude;
            if (dist < 0.1f) return Vector3.zero;

            float speed = dist < arriveSlowRadius
                ? Agent.VelocityLimit * (dist / arriveSlowRadius)
                : Agent.VelocityLimit;

            return toTarget.normalized * speed;
        }

        private void OnDrawGizmosSelected()
        {
            if (_player == null) return;
            Vector3 playerVel = _playerCC != null ? _playerCC.velocity : Vector3.zero;
            Vector3 predicted = _player.position + playerVel * predictionTime;

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(predicted, 0.15f);
            Gizmos.DrawLine(transform.position + Vector3.up * 0.5f, predicted);
        }
    }
}
