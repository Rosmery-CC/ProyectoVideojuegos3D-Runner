using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections; // Necesario para la espera antes del Game Over

[RequireComponent(typeof(CharacterController))]
public class MovimientoJugador : MonoBehaviour
{
    private CharacterController controller;

    [Header("Velocidades")]
    public float walkSpeed = 4f;
    public float runSpeed = 6f;
    public float sprintSpeed = 10f;       // velocidad al mantener Shift
    public float jumpForce = 7f;
    public float gravity = -18f;
    public float rotationSmoothness = 15f;

    [Header("Modo Runner")]
    public bool autoCorrer = true;        // true = avanza solo hacia adelante
    public float velocidadLateral = 5f;   // velocidad izquierda/derecha en modo runner

    [Header("Referencias")]
    public Transform modelTransform;
    public Transform cameraPivot;
    public Animator animator;
    public GameOverController gameOverController; // Arrastra aquí UiManager
    public float tiempoEsperaCaida = 1.2f;        // Segundos para ver caer a Kaya antes del cartel

    [HideInInspector] public bool atrapado = false;
    [HideInInspector] public bool enCinematica = false;

    private bool isRunning;
    private bool jumpRequested;
    private bool gameOverLanzado = false; // Evita que se dispare más de una vez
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
            animator = GetComponentInChildren<Animator>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (enCinematica || atrapado) return;

        if (context.performed && controller.isGrounded)
            jumpRequested = true;
    }

    private void Update()
    {
        // Detecta el momento exacto en que el policía atrapa a Kaya
        if (atrapado && !gameOverLanzado)
        {
            gameOverLanzado = true;
            StartCoroutine(MostrarGameOverConRetraso());
        }

        bool bloqueado = atrapado || enCinematica;

        Vector3 desiredMoveDirection = bloqueado ? Vector3.zero : GetDesiredMoveDirection();
        desiredMoveDirection = Vector3.ClampMagnitude(desiredMoveDirection, 1f);

        isRunning = !bloqueado && desiredMoveDirection.sqrMagnitude > 0.01f;

        // Shift para correr más rápido
        bool sprint = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        float velocidadActual = sprint ? sprintSpeed : runSpeed;

        if (isRunning && modelTransform != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(desiredMoveDirection, Vector3.up);
            modelTransform.rotation = Quaternion.Slerp(
                modelTransform.rotation,
                targetRotation,
                rotationSmoothness * Time.deltaTime
            );
        }

        Vector3 move = Vector3.zero;
        if (isRunning)
        {
            if (autoCorrer)
            {
                // Adelante a velocidad de correr + lateral aparte
                Vector3 adelante = GetForward() * velocidadActual;
                Vector3 lateral = GetRight() * (moveInput.x * velocidadLateral);
                move = adelante + lateral;
            }
            else
            {
                move = desiredMoveDirection * velocidadActual;
            }
        }

        bool isGrounded = controller.isGrounded;

        if (isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (jumpRequested && !bloqueado)
        {
            verticalVelocity = jumpForce;
            jumpRequested = false;

            if (animator != null)
                animator.SetTrigger(JumpHash);

            // Reproduce el sonido de salto
            if (AudioManager.instance != null)
                AudioManager.instance.Reproducir(AudioManager.instance.sonidoSalto);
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

    private IEnumerator MostrarGameOverConRetraso()
    {
        // Espera a que termine la animación de Kaya cayendo al piso
        yield return new WaitForSeconds(tiempoEsperaCaida);

        if (gameOverController != null)
            gameOverController.ActivarGameOver();
    }

    private Vector3 GetForward()
    {
        Vector3 f = cameraPivot != null ? cameraPivot.forward : Vector3.forward;
        f.y = 0f;
        return f.normalized;
    }

    private Vector3 GetRight()
    {
        Vector3 r = cameraPivot != null ? cameraPivot.right : Vector3.right;
        r.y = 0f;
        return r.normalized;
    }

    private Vector3 GetDesiredMoveDirection()
    {
        // Modo runner: siempre avanza, A/D mueve a los lados
        if (autoCorrer)
            return GetForward() + GetRight() * moveInput.x;

        // Modo libre: WASD normal
        return GetForward() * moveInput.y + GetRight() * moveInput.x;
    }
}
