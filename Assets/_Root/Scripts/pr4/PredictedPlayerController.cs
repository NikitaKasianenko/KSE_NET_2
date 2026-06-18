using FishNet.Transporting;
using FishNet.Object;
using FishNet.Object.Prediction;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PredictedPlayerController : NetworkBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    [Header("Dash Ability")]
    public float dashForce = 10f;

    private CharacterController controller;
    private Vector3 velocity;

    private float _inputX;
    private float _inputZ;
    private bool _jumpQueued;
    private bool _dashQueued;

    [Header("Camera Setup")]
    public Camera playerCamera;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public override void OnStartNetwork()
    {
        base.OnStartNetwork();

        TimeManager.OnTick += TimeManager_OnTick;
        TimeManager.OnPostTick += TimeManager_OnPostTick;

        if (playerCamera != null)
        {
            playerCamera.gameObject.SetActive(base.Owner.IsLocalClient);
            AudioListener listener = playerCamera.GetComponent<AudioListener>();
            if (listener != null) listener.enabled = base.Owner.IsLocalClient;
        }
    }

    public override void OnStopNetwork()
    {
        base.OnStopNetwork();
        if (TimeManager != null)
        {
            TimeManager.OnTick -= TimeManager_OnTick;
            TimeManager.OnPostTick -= TimeManager_OnPostTick;
        }
    }

    private void Update()
    {
        if (base.IsOwner)
        {
            _inputX = Input.GetAxisRaw("Horizontal");
            _inputZ = Input.GetAxisRaw("Vertical");

            if (Input.GetButtonDown("Jump"))
                _jumpQueued = true;

            if (Input.GetKeyDown(KeyCode.V))
                _dashQueued = true;
        }
    }

    private void TimeManager_OnTick()
    {
        Replicate(BuildInput());
    }

    private void TimeManager_OnPostTick()
    {
        CreateReconcile();
    }

    private PlayerInputData BuildInput()
    {
        if (!base.IsOwner)
            return default;

        PlayerInputData input = new PlayerInputData()
        {
            Horizontal = _inputX,
            Vertical = _inputZ,
            Forward = transform.forward,
            Right = transform.right,
            Jump = _jumpQueued,
            Dash = _dashQueued
        };

        _jumpQueued = false;
        _dashQueued = false;

        return input;
    }

    [Replicate]
    private void Replicate(PlayerInputData input, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
    {
        float delta = (float)base.TimeManager.TickDelta;

        Vector3 moveDirection = input.Right * input.Horizontal + input.Forward * input.Vertical;
        controller.Move(moveDirection * speed * delta);

        bool isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (input.Jump && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * delta;
        controller.Move(velocity * delta);

        if (input.Dash)
        {
            controller.Move(input.Forward * dashForce * delta);
        }
    }

    public override void CreateReconcile()
    {
        PlayerStateData stateData = new PlayerStateData
        {
            Position = transform.position,
            Rotation = transform.rotation,
            VerticalVelocity = velocity.y
        };

        Reconciliation(stateData);
    }

    [Reconcile]
    private void Reconciliation(PlayerStateData reconcileData, Channel channel = Channel.Unreliable)
    {
        if (!base.IsServer)
        {
            float distance = Vector3.Distance(transform.position, reconcileData.Position);
            if (distance > 0.05f)
            {
                Debug.LogWarning($"[Network Diff] predicted: {transform.position} | from server: {reconcileData.Position} | delta: {distance}");
            }
        }
        controller.enabled = false;

        transform.position = reconcileData.Position;
        transform.rotation = reconcileData.Rotation;
        velocity.y = reconcileData.VerticalVelocity;

        controller.enabled = true;
    }
}