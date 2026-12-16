using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class DogTrap : MonoBehaviour
{
    [Header("Animacion")]
    public Animator animator;
    public RuntimeAnimatorController animatorController;
    private readonly int animIsWalking = Animator.StringToHash("isWalking");

    [Header("Patrulla")]
    public bool patrullar = true;
    public Vector3 puntoA;
    public Vector3 puntoB;
    public float distanciaPatrulla = 4f;
    public float velocidadPatrulla = 1.6f;
    public float tiempoEspera = 1.2f; // Tiempo que se queda en Idle al llegar a un punto
    public bool usarEjeLocalX = true;
    public float velocidadGiro = 8f;

    [Header("Trampa")]
    public float retrasoReinicio = 2f;

    private bool activada = false;
    private bool esperando = false;
    private Vector3 destinoActual;
    private bool puntosInicializados = false;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        if (animator == null)
            animator = gameObject.AddComponent<Animator>();

        if (animator.runtimeAnimatorController == null && animatorController != null)
            animator.runtimeAnimatorController = animatorController;

        animator.enabled = true;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        // Asegurar que haya un trigger para detectar al CharacterController de Kaya
        AsegurarTrigger();
        InicializarPatrulla();
    }

    private void AsegurarTrigger()
    {
        Collider[] cols = GetComponents<Collider>();
        bool tieneTrigger = false;
        for (int i = 0; i < cols.Length; i++)
        {
            if (cols[i].isTrigger)
            {
                tieneTrigger = true;
                break;
            }
        }

        if (!tieneTrigger)
        {
            BoxCollider trigger = gameObject.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.35f, 0f);
            trigger.size = new Vector3(0.6f, 0.8f, 1.1f);
        }
    }

    private void InicializarPatrulla()
    {
        if (puntosInicializados) return;

        Vector3 basePos = transform.position;
        if (puntoA == Vector3.zero && puntoB == Vector3.zero)
        {
            Vector3 dir = usarEjeLocalX ? transform.right : transform.forward;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) dir = Vector3.right;
            dir.Normalize();

            puntoA = basePos - dir * distanciaPatrulla * 0.5f;
            puntoB = basePos + dir * distanciaPatrulla * 0.5f;
        }

        destinoActual = puntoB;
        puntosInicializados = true;
    }

    private void Update()
    {
        if (activada || !patrullar || esperando)
        {
            ActualizarAnimacion(false);
            return;
        }

        InicializarPatrulla();

        Vector3 actual = transform.position;
        Vector3 destino = destinoActual;
        destino.y = actual.y; // mantener altura

        Vector3 dir = destino - actual;
        dir.y = 0f;
        float dist = dir.magnitude;

        if (dist <= 0.1f)
        {
            StartCoroutine(EsperarYCambiarDestino());
            return;
        }

        // Activar animacion de caminar
        ActualizarAnimacion(true);

        Vector3 mov = dir.normalized * velocidadPatrulla * Time.deltaTime;
        transform.position = actual + mov;

        if (dir.sqrMagnitude > 0.0001f)
        {
            Quaternion rotObjetivo = Quaternion.LookRotation(dir.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotObjetivo, velocidadGiro * Time.deltaTime);
        }
    }

    private IEnumerator EsperarYCambiarDestino()
    {
        esperando = true;
        ActualizarAnimacion(false); // Cambia a Idle Breathing

        yield return new WaitForSeconds(tiempoEspera);

        destinoActual = (Vector3.Distance(destinoActual, puntoB) < 0.01f) ? puntoA : puntoB;
        esperando = false;
    }

    private void ActualizarAnimacion(bool caminando)
    {
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetBool(animIsWalking, caminando);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision != null)
            TryTrap(collision.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryTrap(other);
    }

    private void TryTrap(Collider other)
    {
        if (activada || other == null) return;

        MovimientoJugador jugador = other.GetComponentInParent<MovimientoJugador>();
        if (jugador == null)
        {
            string n = other.name.ToLower();
            bool pareceKaya = other.CompareTag("Player") || n.Contains("kaya") || n.Contains("player");
            if (!pareceKaya) return;
            jugador = other.GetComponentInParent<MovimientoJugador>();
            if (jugador == null) return;
        }

        activada = true;
        ActualizarAnimacion(false); // El perro se detiene en Idle al atrapar a Kaya
        jugador.atrapado = true;

        Animator kayaAnimator = jugador.GetComponentInChildren<Animator>();
        if (kayaAnimator != null)
        {
            kayaAnimator.ResetTrigger("CaerAlPiso");
            kayaAnimator.SetTrigger("CaerAlPiso");
        }

        StartCoroutine(Reiniciar());
    }

    private IEnumerator Reiniciar()
    {
        yield return new WaitForSeconds(retrasoReinicio);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 a = puntoA;
        Vector3 b = puntoB;
        if (a == Vector3.zero && b == Vector3.zero)
        {
            Vector3 dir = usarEjeLocalX ? transform.right : transform.forward;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) dir = Vector3.right;
            dir.Normalize();
            a = transform.position - dir * distanciaPatrulla * 0.5f;
            b = transform.position + dir * distanciaPatrulla * 0.5f;
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawSphere(a, 0.1f);
        Gizmos.DrawSphere(b, 0.1f);
    }
}
