using System.Collections;
using _Root.Scripts.Guard.Core;
using _Root.Scripts.Guard.FSM;
using UnityEngine;

namespace _Root.Scripts.Guard.Utils
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(CharacterController))]
    public class GuardDeathRespawn : MonoBehaviour
    {
        [SerializeField] private Health guardHealth;
        [SerializeField, Min(0.1f)] private float respawnDelay = 60f;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private bool useRootMotionDuringDeath = true;
        [SerializeField] private bool suppressVerticalRootMotion;
        [SerializeField] private bool applyGravityWhenNoVerticalRoot = true;
        [SerializeField] private LayerMask deathGroundMask = ~0;

        private GuardFSM fsm;
        private GuardAgent agent;
        private GuardAnimatorController animController;
        private CharacterController characterController;
        private Animator animator;

        private Vector3 initialPosition;
        private Quaternion initialRotation;
        private bool isInDeathRoutine;
        private bool storedApplyRootMotion;
        private float deathFallVelocity;

        private void Awake()
        {
            if (guardHealth == null) guardHealth = GetComponent<Health>();
            fsm = GetComponent<GuardFSM>();
            agent = GetComponent<GuardAgent>();
            animController = GetComponent<GuardAnimatorController>();
            characterController = GetComponent<CharacterController>();
            animator = GetComponent<Animator>();

            initialPosition = transform.position;
            initialRotation = transform.rotation;
        }

        private void OnEnable()
        {
            if (guardHealth != null)
                guardHealth.OnDeath += OnGuardDied;
        }

        private void OnDisable()
        {
            if (guardHealth != null)
                guardHealth.OnDeath -= OnGuardDied;
        }

        private void OnAnimatorMove()
        {
            if (!isInDeathRoutine || animator == null || !animator.applyRootMotion)
                return;

            Vector3 delta = animator.deltaPosition;
            if (suppressVerticalRootMotion)
                delta.y = 0f;

            transform.position += delta;
            transform.rotation *= animator.deltaRotation;
        }

        private void Update()
        {
            if (!isInDeathRoutine || characterController == null || characterController.enabled)
                return;

            bool verticalFromAnim = useRootMotionDuringDeath && !suppressVerticalRootMotion;
            if (verticalFromAnim || !applyGravityWhenNoVerticalRoot)
                return;

            deathFallVelocity += Physics.gravity.y * Time.deltaTime;
            Vector3 pos = transform.position;
            float dy = deathFallVelocity * Time.deltaTime;
            float offsetToBottom = characterController.center.y - characterController.height * 0.5f;
            float bottomY = pos.y + offsetToBottom;
            float probe = Mathf.Max(2.5f, Mathf.Abs(dy) + 1f);
            Vector3 rayStart = pos + Vector3.up * 0.15f;
            if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, probe, deathGroundMask,
                    QueryTriggerInteraction.Ignore))
            {
                float targetBottom = hit.point.y + 0.02f;
                float nextBottom = bottomY + dy;
                if (dy < 0f && nextBottom < targetBottom)
                {
                    pos.y += targetBottom - bottomY;
                    deathFallVelocity = 0f;
                }
                else
                    pos.y += dy;
            }
            else
                pos.y += dy;

            transform.position = pos;
        }

        private void OnGuardDied()
        {
            if (isInDeathRoutine) return;
            StartCoroutine(DeathAndRespawnRoutine());
        }

        private IEnumerator DeathAndRespawnRoutine()
        {
            isInDeathRoutine = true;
            deathFallVelocity = 0f;

            if (animController != null)
                animController.SetDead(true);
            else if (animator != null)
                animator.SetBool(Animator.StringToHash("Dead"), true);

            if (fsm != null) fsm.enabled = false;
            if (agent != null) agent.enabled = false;

            foreach (var p in GetComponents<GuardDesiredVelocityProvider>())
                p.enabled = false;

            if (characterController != null)
                characterController.enabled = false;

            if (animator != null)
            {
                storedApplyRootMotion = animator.applyRootMotion;
                if (useRootMotionDuringDeath)
                    animator.applyRootMotion = true;
            }

            if (animator != null)
                animator.CrossFadeInFixedTime("Death", 0.08f, 0, 0f);

            float wait = Mathf.Max(0.1f, respawnDelay);
            yield return new WaitForSeconds(wait);

            Vector3 pos = spawnPoint != null ? spawnPoint.position : initialPosition;
            Quaternion rot = spawnPoint != null ? spawnPoint.rotation : initialRotation;

            transform.SetPositionAndRotation(pos, rot);

            guardHealth.RestoreFull();

            if (animController != null)
                animController.SetDead(false);
            else if (animator != null)
                animator.SetBool(Animator.StringToHash("Dead"), false);

            if (animator != null)
                animator.applyRootMotion = storedApplyRootMotion;

            if (characterController != null)
                characterController.enabled = true;

            foreach (var p in GetComponents<GuardDesiredVelocityProvider>())
                p.enabled = true;

            if (agent != null) agent.enabled = true;

            if (fsm != null)
            {
                fsm.RespawnReset();
                fsm.enabled = true;
            }

            isInDeathRoutine = false;
        }
    }
}