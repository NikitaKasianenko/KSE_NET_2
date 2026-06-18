using _Root.Scripts.Guard.Behaviours;
using _Root.Scripts.Guard.Core;
using _Root.Scripts.Swarm;
using UnityEngine;

namespace _Root.Scripts.Guard.FSM
{
    public class GuardFSM : MonoBehaviour
    {
        public enum GuardState
        {
            Patrol,
            Chase,
            Investigate,
            Attack,
            FleeToAlarm
        }

        [Header("Speed per state")]
        [SerializeField] private float patrolSpeed = 4.5f;
        [SerializeField] private float chaseSpeed = 8f;
        [SerializeField] private float investigateSpeed = 5f;
        [SerializeField] private float approachSpeed = 2.5f;
        [SerializeField] private float fleeSpeed = 9f;

        [Header("Investigate")]
        [SerializeField] private float searchWaitSeconds = 2.5f;

        [Header("Timing")] [SerializeField] private float minTimeInState = 0.25f;

        [Header("Flee to Alarm")] [SerializeField]
        private Health guardHealth;

        [SerializeField, Range(0f, 1f)] private float fleeHealthRatio = 0.35f;
        [SerializeField] private Transform alarmSwitch;

        private GuardVision vision;
        private GuardAgent agent;
        private GuardWander wander;
        private GuardChase chase;
        private GuardInvestigate investigate;
        private GuardAttack attack;
        private GuardFlee flee;

        private Health playerHealth;
        private bool isAlerted;
        private bool isSlowingForAttack;
        private bool alarmTriggered;

        public GuardState CurrentState { get; private set; }

        private float searchTimer;
        private float stateTimer;
    
        private void Awake()
        {
            vision = GetComponent<GuardVision>();
            agent = GetComponent<GuardAgent>();
            wander = GetComponent<GuardWander>();
            chase = GetComponent<GuardChase>();
            investigate = GetComponent<GuardInvestigate>();
            attack = GetComponent<GuardAttack>();
            flee = GetComponent<GuardFlee>();

            if (guardHealth == null) guardHealth = GetComponent<Health>();
        }

        private void Start() => SetState(GuardState.Patrol);

        private void Update()
        {
            if (playerHealth == null && vision.Player != null)
                playerHealth = vision.Player.GetComponent<Health>();

            EnforceState();

            if (stateTimer > 0f)
            {
                stateTimer -= Time.deltaTime;
                return;
            }

            EvaluateCurrentState();
        }

        private void EnforceState()
        {
            bool isPatrol = CurrentState == GuardState.Patrol;
            bool isChase = CurrentState == GuardState.Chase;
            bool isInv = CurrentState == GuardState.Investigate;
            bool isAtk = CurrentState == GuardState.Attack;
            bool isFlee = CurrentState == GuardState.FleeToAlarm;

            SetEnabled(wander, isPatrol);
            SetEnabled(chase, isChase);
            SetEnabled(investigate, isInv);
            SetEnabled(attack, isAtk);
            SetEnabled(flee, isFlee);
        }

        private void SetEnabled(MonoBehaviour comp, bool active)
        {
            if (comp != null && comp.enabled != active) comp.enabled = active;
        }

        private void EvaluateCurrentState()
        {
            if (!alarmTriggered && ShouldFleeToAlarm() && CurrentState != GuardState.FleeToAlarm)
            {
                SetState(GuardState.FleeToAlarm);
                return;
            }

            switch (CurrentState)
            {
                case GuardState.Patrol:
                    if (vision.CanSeePlayer || vision.CanHearPlayer)
                        SetState(GuardState.Chase);
                    break;

                case GuardState.Chase:
                    if (PlayerIsDead())
                    {
                        isAlerted = false;
                        SetState(GuardState.Patrol);
                        break;
                    }

                    if (attack != null && vision.Player != null)
                    {
                        UpdateChaseSpeed(HorizontalDistToPlayer());
                        if (attack.IsInAttackRange) SetState(GuardState.Attack);
                    }

                    break;

                case GuardState.Investigate:
                    if (PlayerIsDead())
                    {
                        isAlerted = false;
                        SetState(GuardState.Patrol);
                        break;
                    }

                    if (vision.CanSeePlayer || vision.CanHearPlayer || isAlerted)
                    {
                        SetState(GuardState.Chase);
                        break;
                    }

                    if (investigate.HasReachedDestination)
                    {
                        searchTimer -= Time.deltaTime;
                        if (searchTimer <= 0f) SetState(GuardState.Patrol);
                    }

                    break;

                case GuardState.Attack:
                    if (PlayerIsDead())
                    {
                        isAlerted = false;
                        SetState(GuardState.Patrol);
                        break;
                    }

                    if (attack != null && attack.HasPlayerEscaped)
                        SetState(GuardState.Chase);
                    break;

                case GuardState.FleeToAlarm:
                    if (flee != null && flee.HasReachedAlarm)
                        OnAlarmReached();
                    break;
            }
        }

        private void SetState(GuardState newState)
        {
            if (newState == GuardState.Patrol && isAlerted && !PlayerIsDead()) return;

            CurrentState = newState;
            stateTimer = minTimeInState;

            SetEnabled(wander, false);
            SetEnabled(chase, false);
            SetEnabled(investigate, false);
            SetEnabled(attack, false);
            SetEnabled(flee, false);

            isSlowingForAttack = false;

            switch (newState)
            {
                case GuardState.Patrol:
                    agent.SetMaxSpeed(patrolSpeed);
                    SetEnabled(wander, true);
                    break;

                case GuardState.Chase:
                    isAlerted = true;
                    agent.SetMaxSpeed(chaseSpeed);
                    if (chase != null)
                    {
                        chase.Weight = 3f;
                        SetEnabled(chase, true);
                    }
                    break;

                case GuardState.Investigate:
                    agent.SetMaxSpeed(investigateSpeed);
                    SetEnabled(investigate, true);
                    searchTimer = searchWaitSeconds;
                    break;

                case GuardState.Attack:
                    agent.Stop();
                    agent.SetMaxSpeed(approachSpeed);
                    SetEnabled(attack, true);
                    break;

                case GuardState.FleeToAlarm:
                    isAlerted = true;
                    agent.SetMaxSpeed(fleeSpeed);
                    if (flee != null)
                    {
                        flee.SetAlarmTarget(alarmSwitch);
                        SetEnabled(flee, true);
                    }

                    break;
            }
        }

    
        private void OnAlarmReached()
        {
            if (alarmTriggered) return;
            alarmTriggered = true;

            Debug.Log($"[Guard] {name} triggered the alarm!");
            SwarmManager.Instance?.TriggerSwarm();

            SetState(GuardState.Chase);
        }

    
        private bool ShouldFleeToAlarm()
        {
            if (alarmSwitch == null) return false;
            if (guardHealth == null) return false;
            return guardHealth.NormalizedHealth < fleeHealthRatio;
        }

        private void UpdateChaseSpeed(float distToPlayer)
        {
            float slowZone = attack.AttackRange * 2.5f;
            float fastZone = attack.AttackRange * 3.5f;

            if (!isSlowingForAttack && distToPlayer < slowZone)
            {
                isSlowingForAttack = true;
                agent.SetMaxSpeed(approachSpeed);
            }
            else if (isSlowingForAttack && distToPlayer > fastZone)
            {
                isSlowingForAttack = false;
                agent.SetMaxSpeed(chaseSpeed);
            }
        }

        private float HorizontalDistToPlayer()
        {
            if (vision.Player == null) return float.MaxValue;
            Vector3 d = vision.Player.position - transform.position;
            d.y = 0f;
            return d.magnitude;
        }

        private bool PlayerIsDead() => playerHealth != null && playerHealth.IsDead;
    
        public void RespawnReset()
        {
            alarmTriggered = false;
            isAlerted = false;
            isSlowingForAttack = false;
            stateTimer = 0f;
            searchTimer = 0f;
            SetState(GuardState.Patrol);
        }
    }
}
