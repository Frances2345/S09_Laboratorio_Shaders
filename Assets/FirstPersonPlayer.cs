using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonPlayer : MonoBehaviour, @InputSystem_Actions.IPlayerActions
{
    [Header("Movimiento")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;

    [Header("Camara")]
    public Camera playerCamera;
    public float mouseSensitivity = 0.12f;

    [Header("Animaciones")]
    public Animator animator;
    public AnimationClip idleAnimation;
    public AnimationClip walkAnimation;
    public AnimationClip runAnimation;
    public AnimationClip jumpAnimation;

    [Header("Ataque")]
    public ParticleSystem attackParticle;
    public Transform attackSpawnPoint;

    private @InputSystem_Actions actions;
    private @InputSystem_Actions.PlayerActions playerActions;
    private InputAction rightClickAction;
    private CharacterController characterController;

    private Vector2 moveInput;
    private Vector2 lookInput;
    private Vector3 velocity;
    private bool isRunning;
    private bool isGrounded;
    private float cameraPitch;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();

        if (attackSpawnPoint == null)
            attackSpawnPoint = transform;

        actions = new @InputSystem_Actions();
        playerActions = actions.Player;
        rightClickAction = new InputAction("AttackRightClick", InputActionType.Button, "<Mouse>/rightButton");
    }

    void OnEnable()
    {
        playerActions.AddCallbacks(this);
        rightClickAction.started += OnRightClickStarted;
        playerActions.Enable();
        rightClickAction.Enable();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnDisable()
    {
        playerActions.RemoveCallbacks(this);
        rightClickAction.started -= OnRightClickStarted;
        playerActions.Disable();
        rightClickAction.Disable();
        Cursor.lockState = CursorLockMode.None;
    }

    void OnDestroy()
    {
        actions.Dispose();
        rightClickAction.Dispose();
    }

    void Update()
    {
        isGrounded = characterController.isGrounded;

        if (isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        Vector3 movimiento = transform.right * moveInput.x + transform.forward * moveInput.y;
        float velocidad = isRunning ? runSpeed : walkSpeed;
        characterController.Move(movimiento * velocidad * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);

        ReproducirAnimacion();
    }

    void LateUpdate()
    {
        transform.Rotate(Vector3.up * lookInput.x * mouseSensitivity);

        cameraPitch -= lookInput.y * mouseSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -80f, 80f);

        if (playerCamera != null)
            playerCamera.transform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    void ReproducirAnimacion()
    {
        if (animator == null)
            return;

        AnimationClip clip = idleAnimation;

        if (!isGrounded)
            clip = jumpAnimation;
        else if (moveInput.sqrMagnitude > 0.01f)
            clip = isRunning ? runAnimation : walkAnimation;

        if (clip != null && animator.GetCurrentAnimatorClipInfo(0).Length == 0)
            animator.Play(clip.name);

        animator.SetBool("IsRunning", isGrounded && isRunning && moveInput.sqrMagnitude > 0.01f);
        animator.SetBool("IsWalking", isGrounded && !isRunning && moveInput.sqrMagnitude > 0.01f);
        animator.SetBool("IsJumping", !isGrounded);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)
            moveInput = context.ReadValue<Vector2>();
        else if (context.canceled)
            moveInput = Vector2.zero;
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        if (context.performed)
            lookInput = context.ReadValue<Vector2>();
        else if (context.canceled)
            lookInput = Vector2.zero;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!context.started || !isGrounded)
            return;

        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.started || context.performed)
            isRunning = true;
        else if (context.canceled)
            isRunning = false;
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
    }

    public void OnPrevious(InputAction.CallbackContext context)
    {
    }

    public void OnNext(InputAction.CallbackContext context)
    {
    }

    private void OnRightClickStarted(InputAction.CallbackContext context)
    {
        if (attackParticle == null)
            return;

        if (attackSpawnPoint != null)
        {
            attackParticle.transform.position = attackSpawnPoint.position;
            attackParticle.transform.rotation = attackSpawnPoint.rotation;
        }

        attackParticle.Play();
    }
}
