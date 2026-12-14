using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MovimientoJugador : MonoBehaviour
{
    private CharacterController controller;

    public float runSpeed = 6f;
    public float jumpForce = 7f;
    public float gravity = -18f;
    public float rotationSmoothness = 15f;

    [Header("Referencias")]
    public Transform modelTransform;
    public Transform cameraPivot;
    public Animator animator;

    [HideInInspector] public bool atrapado = false;
    [HideInInspector] public bool enCinematica = false;

    private bool isRunning;
    private bool jumpRequested;
    private Vector2 moveInput;
    private float verticalVelocity;

    private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
    private static readonly int GroundedHash = Animator.StringToHash("Grounded");
    private static readonly int VerticalVelocityHash = Animator.StringToHash("VerticalVelocity");
    private static readonly int JumpHash = Animator.StringToHash("Jump");

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        // Guarda siempre si tienes la tecla presionada, incluso durante el video
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (enCinematica || atrapado) return;

        if (context.performed && controller.isGrounded)
        {
            jumpRequested = true;
        }
    }

    private void Update()
    {
        bool bloqueado = atrapado || enCinematica;

        // Si está atrapada o en el video no se mueve, pero apenas termine el video usa el moveInput que ya tenías presionado
        Vector3 desiredMoveDirection = bloqueado ? Vector3.zero : GetDesiredMoveDirection();
        desiredMoveDirection = Vector3.ClampMagnitude(desiredMoveDirection, 1f);

        isRunning = !bloqueado && desiredMoveDirection.sqrMagnitude > 0.01f;

        if (isRunning && modelTransform != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(desiredMoveDirection, Vector3.up);
            modelTransform.rotation = Quaternion.Slerp(
                modelTransform.rotation,
                targetRotation,
                rotationSmoothness * Time.deltaTime
            );
        }

        Vector3 move = isRunning ? desiredMoveDirection * runSpeed : Vector3.zero;

        bool isGrounded = controller.isGrounded;

        if (isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (jumpRequested && !bloqueado)
        {
            verticalVelocity = jumpForce;
            jumpRequested = false;

            if (animator != null)
            {
                animator.SetTrigger(JumpHash);
            }
        }

        verticalVelocity += gravity * Time.deltaTime;

        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        if (animator != null && !atrapado)
        {
            animator.SetBool(IsRunningHash, isRunning);
            animator.SetBool(GroundedHash, controller.isGrounded);
            animator.SetFloat(VerticalVelocityHash, verticalVelocity);
        }
    }

    private Vector3 GetDesiredMoveDirection()
    {
        if (cameraPivot == null)
        {
            return new Vector3(moveInput.x, 0f, moveInput.y);
        }

        Vector3 forward = cameraPivot.forward;
        Vector3 right = cameraPivot.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        return forward * moveInput.y + right * moveInput.x;
    }
}
