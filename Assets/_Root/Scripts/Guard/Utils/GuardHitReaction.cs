using UnityEngine;

namespace _Root.Scripts.Guard.Utils
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(Animator))]
    public class GuardHitReaction : MonoBehaviour
    {
        [SerializeField] private string hitTriggerName = "HeadHit";

        private Health health;
        private Animator animator;
        private int hitHash;

        private void Awake()
        {
            health = GetComponent<Health>();
            animator = GetComponent<Animator>();
            hitHash = Animator.StringToHash(hitTriggerName);
        }

        private void OnEnable()
        {
            health.OnDamaged += OnDamaged;
        }

        private void OnDisable()
        {
            health.OnDamaged -= OnDamaged;
        }

        private void OnDamaged(float _)
        {
            if (health != null && health.IsDead) return;
            if (animator != null)
                animator.SetTrigger(hitHash);
        }
    }
}
