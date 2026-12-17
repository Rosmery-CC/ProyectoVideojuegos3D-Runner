using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class MovimientoNPC : MonoBehaviour
{
    private CharacterController controller;

    [Header("Velocidad y Salto")]
    public float runSpeed = 5.5f;
    public float sprintSpeed = 7.5f;
    public float distanciaParaAcelerar = 8f;
    public float jumpForce = 7.2f;
    public float gravity = -18f;
    public float rotationSmoothness = 15f;

    [Header("Detección y Salto de Obstáculos")]
    public LayerMask capaObstaculos;
    public float distanciaSaltoObstaculo = 2.2f;
    public float alturaMaxSaltable = 1.3f;
    public float fuerzaEsquive = 1.8f;

    [Header("Placaje y Captura")]
    public float distanciaPlacaje = 1.65f;
    public float velocidadPlacaje = 7.5f;
    public float duracionPlacaje = 0.55f;
    public float distanciaCaptura = 1.15f;
    public float alturaMaxCaptura = 0.8f;
    public float tiempoRecargaPlacaje = 1.2f;
    public float punteriaPlacaje = 12f;

    [Header("Rescate si cae o se queda atrás")]
    public float distanciaMaximaRescate = 16f;
    public float limiteCaidaY = -10f;

    [Header("Reinicio")]
    public float retrasoReinicio = 3f;

    [Header("Referencias")]
    public Transform objetivo;
    public Transform modelTransform;
    public Animator animator;

    private bool isRunning;
    private bool haciendoPlacaje = false;
    private bool puedeHacerPlacaje = true;
    private bool yaCapturo = false;
    private bool silbatoTocado = false;
    private float verticalVelocity;
    private Vector3 direccionPlacaje;
    private float ultimoSaltoTime = -10f;
    public float cooldownSalto = 0.25f;

    private Vector3 escalaOriginal;
    private Vector3 escalaModeloOriginal;

    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int PlacajeHash = Animator.StringToHash("Placaje");

    private void Start()
    {
        controller = GetComponent<CharacterController>();

        NavMeshAgent agente = GetComponent<NavMeshAgent>();
        if (agente != null)
            agente.enabled = false;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (objetivo == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                objetivo = player.transform;
        }

        escalaOriginal = transform.localScale;
        if (modelTransform != null)
            escalaModeloOriginal = modelTransform.localScale;

        if (capaObstaculos.value == 0)
        {
            int fallback = LayerMask.GetMask("Obstaculo", "Obstacle", "Obstacles");
            if (fallback != 0)
            {
                capaObstaculos = fallback;
            }
        }
    }

    private void LateUpdate()
    {
        if (transform.localScale != escalaOriginal)
            transform.localScale = escalaOriginal;

        if (modelTransform != null && modelTransform.localScale != escalaModeloOriginal)
            modelTransform.localScale = escalaModeloOriginal;
    }

    private void Update()
    {
        if (objetivo == null) return;

        // Toca el silbato una sola vez cuando inicia la persecución activa
        if (!silbatoTocado && AudioManager.instance != null)
        {
            silbatoTocado = true;
            AudioManager.instance.Reproducir(AudioManager.instance.sonidoSilbatoPolicia);
        }

        if (yaCapturo)
        {
            Vector3 quieto = Vector3.zero;
            AplicarGravedad(ref quieto);
            controller.Move(quieto * Time.deltaTime);
            return;
        }

        if (haciendoPlacaje)
        {
            EjecutarMovimientoPlacaje();
            return;
        }

        float distanciaTotal = Vector3.Distance(transform.position, objetivo.position);
        if (transform.position.y < limiteCaidaY || distanciaTotal > distanciaMaximaRescate)
        {
            TeletransportarDetrasDeKaya();
            return;
        }

        Vector3 direccion = objetivo.position - transform.position;
        direccion.y = 0f;
        float distanciaAlObjetivo = direccion.magnitude;

        if (distanciaAlObjetivo <= distanciaPlacaje && puedeHacerPlacaje && controller.isGrounded)
        {
            StartCoroutine(IniciarPlacaje(direccion.normalized));
            return;
        }

        Vector3 desiredMoveDirection = CalcularDireccionEsquivandoMuros(direccion.normalized);
        isRunning = desiredMoveDirection.sqrMagnitude > 0.01f;

        if (isRunning && modelTransform != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(desiredMoveDirection, Vector3.up);
            modelTransform.rotation = Quaternion.Slerp(
                modelTransform.rotation,
                targetRotation,
                rotationSmoothness * Time.deltaTime
            );
        }

        float velocidadActual = (distanciaAlObjetivo > distanciaParaAcelerar) ? sprintSpeed : runSpeed;
        Vector3 move = isRunning ? desiredMoveDirection * velocidadActual : Vector3.zero;

        bool grounded = controller.isGrounded;
        if (grounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        bool obstaculoFrente = isRunning && (
            HayObstaculoSaltableFrente(desiredMoveDirection) ||
            HayObstaculoSaltableFrente(direccion.normalized)
        );

        if (grounded && obstaculoFrente && Time.time >= ultimoSaltoTime + cooldownSalto)
        {
            verticalVelocity = Mathf.Max(verticalVelocity, jumpForce);
            ultimoSaltoTime = Time.time;
            if (animator != null)
            {
                animator.ResetTrigger(JumpHash);
                animator.SetTrigger(JumpHash);
            }
        }

        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        CollisionFlags flags = controller.Move(move * Time.deltaTime);

        bool chocoDeFrente = (flags & CollisionFlags.Sides) != 0;
        if (controller.isGrounded && chocoDeFrente && isRunning && verticalVelocity <= 0.1f && Time.time >= ultimoSaltoTime + cooldownSalto)
        {
            Vector3 dir = desiredMoveDirection.sqrMagnitude > 0.001f ? desiredMoveDirection.normalized : direccion.normalized;
            Vector3 origenAlto = transform.position + Vector3.up * Mathf.Max(alturaMaxSaltable, 1.1f);
            bool muroAlto = RaycastObstaculo(origenAlto, dir, Mathf.Max(0.6f, distanciaSaltoObstaculo));
            if (!muroAlto)
            {
                verticalVelocity = Mathf.Max(verticalVelocity, jumpForce * 0.9f);
                ultimoSaltoTime = Time.time;
                if (animator != null)
                {
                    animator.ResetTrigger(JumpHash);
                    animator.SetTrigger(JumpHash);
                }
            }
        }
    }

    private bool HayObstaculoSaltableFrente(Vector3 direccionFrente)
    {
        if (direccionFrente.sqrMagnitude < 0.001f)
            return false;

        direccionFrente.Normalize();

        Vector3 origenBajo = transform.position + Vector3.up * 0.2f;
        Vector3 origenMedio = transform.position + Vector3.up * 0.6f;
        Vector3 origenAlto = transform.position + Vector3.up * Mathf.Max(alturaMaxSaltable, 1.1f);

        float distancia = Mathf.Max(0.6f, distanciaSaltoObstaculo);

        bool hayObstaculoAbajo = RaycastObstaculo(origenBajo, direccionFrente, distancia);
        bool hayObstaculoMedio = RaycastObstaculo(origenMedio, direccionFrente, distancia);
        bool hayMuroArriba = RaycastObstaculo(origenAlto, direccionFrente, distancia);

        return (hayObstaculoAbajo || hayObstaculoMedio) && !hayMuroArriba;
    }

    private bool RaycastObstaculo(Vector3 origen, Vector3 direccion, float distancia)
    {
        int mask = capaObstaculos.value;
        if (mask == 0)
        {
            mask = LayerMask.GetMask("Obstaculo", "Obstacle", "Obstacles");
            if (mask == 0)
                mask = Physics.DefaultRaycastLayers;
        }

        RaycastHit[] hits = Physics.RaycastAll(origen, direccion, distancia, mask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider col = hits[i].collider;
            if (col == null) continue;
            if (col.transform == transform || col.transform.IsChildOf(transform)) continue;
            if (objetivo != null && (col.transform == objetivo || col.transform.IsChildOf(objetivo))) continue;
            if (hits[i].normal.y > 0.75f && hits[i].point.y <= transform.position.y + 0.15f)
                continue;
            return true;
        }
        return false;
    }

    private Vector3 CalcularDireccionEsquivandoMuros(Vector3 direccionHaciaKaya)
    {
        if (direccionHaciaKaya.sqrMagnitude < 0.001f)
            return direccionHaciaKaya;

        direccionHaciaKaya.Normalize();
        Vector3 origen = transform.position + Vector3.up * Mathf.Max(alturaMaxSaltable, 1.1f);
        Vector3 derecha = Vector3.Cross(Vector3.up, direccionHaciaKaya).normalized;
        float distancia = Mathf.Max(0.6f, distanciaSaltoObstaculo);

        bool choqueCentro = RaycastObstaculo(origen, direccionHaciaKaya, distancia);
        bool choqueDerecha = RaycastObstaculo(origen, (direccionHaciaKaya + derecha * 0.5f).normalized, distancia);
        bool choqueIzquierda = RaycastObstaculo(origen, (direccionHaciaKaya - derecha * 0.5f).normalized, distancia);

        Vector3 desvio = Vector3.zero;

        if (choqueCentro)
        {
            if (!choqueDerecha) desvio = derecha * fuerzaEsquive;
            else if (!choqueIzquierda) desvio = -derecha * fuerzaEsquive;
            else desvio = derecha * fuerzaEsquive;
        }
        else if (choqueDerecha)
        {
            desvio = -derecha * (fuerzaEsquive * 0.6f);
        }
        else if (choqueIzquierda)
        {
            desvio = derecha * (fuerzaEsquive * 0.6f);
        }

        Vector3 resultado = direccionHaciaKaya + desvio;
        if (resultado.sqrMagnitude < 0.001f)
            return direccionHaciaKaya;
        return resultado.normalized;
    }

    private IEnumerator IniciarPlacaje(Vector3 direccionHaciaKaya)
    {
        haciendoPlacaje = true;
        puedeHacerPlacaje = false;
        isRunning = false;
        direccionPlacaje = direccionHaciaKaya;

        if (modelTransform != null)
        {
            modelTransform.rotation = Quaternion.LookRotation(direccionPlacaje, Vector3.up);
        }

        if (animator != null)
        {
            animator.ResetTrigger(PlacajeHash);
            animator.SetTrigger(PlacajeHash);
        }

        yield return new WaitForSeconds(duracionPlacaje);

        haciendoPlacaje = false;

        if (!yaCapturo)
        {
            float tiempoRecuperacion = 0.6f;
            float timer = 0f;
            while (timer < tiempoRecuperacion)
            {
                Vector3 quieto = Vector3.zero;
                AplicarGravedad(ref quieto);
                controller.Move(quieto * Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }

            yield return new WaitForSeconds(tiempoRecargaPlacaje);
            puedeHacerPlacaje = true;
        }
    }

    private void EjecutarMovimientoPlacaje()
    {
        Vector3 haciaKayaActual = objetivo.position - transform.position;
        haciaKayaActual.y = 0f;

        if (haciaKayaActual.sqrMagnitude > 0.01f)
        {
            direccionPlacaje = Vector3.Slerp(direccionPlacaje, haciaKayaActual.normalized, punteriaPlacaje * Time.deltaTime).normalized;
            if (modelTransform != null)
            {
                modelTransform.rotation = Quaternion.LookRotation(direccionPlacaje, Vector3.up);
            }
        }

        Vector3 move = direccionPlacaje * velocidadPlacaje;
        AplicarGravedad(ref move);
        controller.Move(move * Time.deltaTime);

        Vector3 posPoli = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 posKaya = new Vector3(objetivo.position.x, 0f, objetivo.position.z);
        float diferenciaAltura = Mathf.Abs(objetivo.position.y - transform.position.y);

        if (Vector3.Distance(posPoli, posKaya) <= distanciaCaptura && diferenciaAltura <= alturaMaxCaptura && !yaCapturo)
        {
            AtraparYBotarAlPiso();
        }
    }

    private void AtraparYBotarAlPiso()
    {
        yaCapturo = true;
        haciendoPlacaje = false;
        isRunning = false;

        // Reproduce el sonido del placaje/golpe justo al atrapar a Kaya
        if (AudioManager.instance != null)
            AudioManager.instance.Reproducir(AudioManager.instance.sonidoPlacajePolicia);

        Animator kayaAnimator = objetivo.GetComponentInChildren<Animator>();
        if (kayaAnimator != null)
        {
            kayaAnimator.SetTrigger("CaerAlPiso");
            Transform modeloKaya = kayaAnimator.transform;
            modeloKaya.localPosition = new Vector3(
                modeloKaya.localPosition.x,
                modeloKaya.localPosition.y - 0.15f,
                modeloKaya.localPosition.z
            );
        }

        MovimientoJugador scriptKaya = objetivo.GetComponent<MovimientoJugador>();
        if (scriptKaya != null)
        {
            scriptKaya.atrapado = true;
        }

        StartCoroutine(ReiniciarPartida());
    }

    private IEnumerator ReiniciarPartida()
    {
        yield return new WaitForSeconds(retrasoReinicio);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void AplicarGravedad(ref Vector3 move)
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;
    }

    private void TeletransportarDetrasDeKaya()
    {
        controller.enabled = false;
        transform.position = objetivo.position - objetivo.forward * 6f + Vector3.up * 1f;
        verticalVelocity = 0f;
        controller.enabled = true;
    }
}