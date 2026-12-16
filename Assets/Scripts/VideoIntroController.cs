using UnityEngine;
using UnityEngine.Video;
using UnityEngine.InputSystem;
using System.Collections;

public class VideoIntroController : MonoBehaviour
{
    [Header("Referencias del Video")]
    public VideoPlayer videoPlayer;
    public float duracionTransicion = 0.8f;

    [Header("Ventaja de Salida")]
    public float ventajaSalidaKaya = 0.7f; // Segundos que corre Kaya antes de que salga el policía

    [Header("Scripts de Juego")]
    public MovimientoJugador scriptKaya;
    public MovimientoNPC scriptPolicia;
    public UIManager uiManager;

    [Header("Interfaz Visual (CanvasGroup)")]
    public CanvasGroup canvasGroupHUD; // Aquí arrastraremos el componente CanvasGroup del Panel

    private bool terminando = false;

    // ==========================================
    // REPRODUCCIÓN DE INTRO Y SALTO CON TECLA
    // ==========================================

    private void Start()
    {
        if (uiManager == null)
            uiManager = FindFirstObjectByType<UIManager>();
        if (scriptKaya == null)
            scriptKaya = FindFirstObjectByType<MovimientoJugador>();
        if (scriptPolicia == null)
            scriptPolicia = FindFirstObjectByType<MovimientoNPC>();

        // Bloquea jugador, policía y temporizador mientras se reproduce el video
        if (scriptKaya != null) scriptKaya.enCinematica = true;
        if (scriptPolicia != null) scriptPolicia.enabled = false;
        if (uiManager != null) uiManager.pausado = true;

        // Oculta visualmente el HUD sin desactivar los objetos ni romper el video
        if (canvasGroupHUD != null)
        {
            canvasGroupHUD.alpha = 0f;
            canvasGroupHUD.interactable = false;
            canvasGroupHUD.blocksRaycasts = false;
        }

        if (videoPlayer != null)
        {
            videoPlayer.targetCameraAlpha = 1f;
            videoPlayer.loopPointReached += AlTerminarVideo;
            videoPlayer.Play();
        }
        else
        {
            StartCoroutine(ArrancarConVentaja());
        }
    }

    private void Update()
    {
        if (terminando || Keyboard.current == null) return;

        // Permite omitir el video con Enter, Espacio o Escape (New Input System)
        bool teclaSaltar = Keyboard.current.enterKey.wasPressedThisFrame
                        || Keyboard.current.numpadEnterKey.wasPressedThisFrame
                        || Keyboard.current.spaceKey.wasPressedThisFrame
                        || Keyboard.current.escapeKey.wasPressedThisFrame;

        if (teclaSaltar)
        {
            SaltarIntro();
        }
    }

    public void SaltarIntro()
    {
        if (terminando) return;
        StartCoroutine(TransicionHaciaElJuego());
    }

    private void AlTerminarVideo(VideoPlayer vp)
    {
        if (!terminando)
        {
            StartCoroutine(TransicionHaciaElJuego());
        }
    }

    // ==========================================
    // TRANSICIÓN SUAVE AL GAMEPLAY
    // ==========================================

    private IEnumerator TransicionHaciaElJuego()
    {
        terminando = true;

        // Desvanece el video primero para que el jugador vea la pantalla limpia al arrancar
        if (videoPlayer != null)
        {
            float tiempo = 0f;
            while (tiempo < duracionTransicion)
            {
                tiempo += Time.deltaTime;
                videoPlayer.targetCameraAlpha = 1f - (tiempo / duracionTransicion);
                yield return null;
            }
            videoPlayer.targetCameraAlpha = 0f;
            videoPlayer.Stop();
            videoPlayer.enabled = false;
        }

        // Arranca el juego dando ventaja inicial a Kaya
        yield return StartCoroutine(ArrancarConVentaja());

        gameObject.SetActive(false);
    }

    // Libera primero a Kaya y al reloj, y activa al policía tras la ventaja de salida
    private IEnumerator ArrancarConVentaja()
    {
        if (scriptKaya != null) scriptKaya.enCinematica = false;
        if (uiManager != null) uiManager.pausado = false;

        // Vuelve a mostrar el HUD (temporizador y monedas) justo cuando empieza el juego
        if (canvasGroupHUD != null)
        {
            canvasGroupHUD.alpha = 1f;
            canvasGroupHUD.interactable = true;
            canvasGroupHUD.blocksRaycasts = true;
        }

        yield return new WaitForSeconds(ventajaSalidaKaya);

        if (scriptPolicia != null) scriptPolicia.enabled = true;
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= AlTerminarVideo;
        }
    }
}