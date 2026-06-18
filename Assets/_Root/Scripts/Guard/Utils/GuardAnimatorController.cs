using _Root.Scripts.Guard.Core;
using UnityEngine;

namespace _Root.Scripts.Guard.Utils
{
    [RequireComponent(typeof(GuardAgent))]
    [RequireComponent(typeof(Animator))]
    public class GuardAnimatorController : MonoBehaviour
    {
        [SerializeField, Range(0.05f, 0.3f)] private float smoothTime = 0.12f;

        private static readonly int VelocityHash = Animator.StringToHash("Velocity");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int DeadHash = Animator.StringToHash("Dead");

        private GuardAgent agent;
        private Animator animator;
        private float smoothedSpeed;
        private float dampVelocity;
        private bool isDeadAnim;

        private void Awake()
        {
            agent = GetComponent<GuardAgent>();
            animator = GetComponent<Animator>();
        }

        private void Update()
        {
            if (isDeadAnim) return;

            Vector3 horizontal = agent.Velocity;
            horizontal.y = 0f;
            float rawSpeed = horizontal.magnitude;

            float normalizedSpeed = 0f;
            if (agent.VelocityLimit > 0.001f)
    			normalizedSpeed = Mathf.Clamp01(rawSpeed / agent.VelocityLimit);

            smoothedSpeed = Mathf.SmoothDamp(
                smoothedSpeed, normalizedSpeed, ref dampVelocity, smoothTime);

            animator.SetFloat(VelocityHash, smoothedSpeed);
        }

        public void TriggerAttack()
        {
            animator.SetTrigger(AttackHash);
        }

        public void SetDead(bool dead)
        {
            isDeadAnim = dead;
            animator.SetBool(DeadHash, dead);
            if (dead)
            {
                smoothedSpeed = 0f;
                dampVelocity = 0f;
                animator.SetFloat(VelocityHash, 0f);
            }
        }
    }
}
