using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.InputSystem;
using System.Collections;

public class VideoIntroController : MonoBehaviour
{
    [Header("Referencias del Video y Transición")]
    public VideoPlayer videoPlayer;
    public Image panelNegro;
    public float duracionTransicion = 0.8f;

    [Header("Scripts de Juego")]
    public MovimientoJugador scriptKaya;
    public MovimientoNPC scriptPolicia;

    private bool terminando = false;

    private void Start()
    {
        if (scriptKaya != null) scriptKaya.enCinematica = true;
        if (scriptPolicia != null) scriptPolicia.enabled = false;

        if (panelNegro != null)
        {
            Color c = panelNegro.color;
            c.a = 0f;
            panelNegro.color = c;
        }

        if (videoPlayer != null)
        {
            videoPlayer.targetCameraAlpha = 1f;
            videoPlayer.loopPointReached += AlTerminarVideo;
            videoPlayer.Play();
        }
        else
        {
            EmpezarJuego();
        }
    }

    private void Update()
    {
        if (terminando) return;

        // 1. Iniciar el fundido ANTES de que el video termine
        if (videoPlayer != null && videoPlayer.isPlaying && videoPlayer.length > 0)
        {
            double tiempoRestante = videoPlayer.length - videoPlayer.time;
            if (tiempoRestante <= duracionTransicion)
            {
                StartCoroutine(TransicionHaciaElJuego());
                return;
            }
        }

        // 2. Saltar intro con Enter o Escape
        bool saltar = Keyboard.current != null &&
                      (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame);

        if (saltar)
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

    private IEnumerator TransicionHaciaElJuego()
    {
        terminando = true;
        float tiempo = 0f;

        if (panelNegro != null)
        {
            Color c = panelNegro.color;
            while (tiempo < duracionTransicion)
            {
                tiempo += Time.deltaTime;
                c.a = Mathf.Clamp01(tiempo / duracionTransicion);
                panelNegro.color = c;
                yield return null;
            }
        }

        if (videoPlayer != null)
        {
            videoPlayer.targetCameraAlpha = 0f;
            videoPlayer.Stop();
            videoPlayer.enabled = false;
        }

        EmpezarJuego();

        if (panelNegro != null)
        {
            tiempo = 0f;
            Color c = panelNegro.color;
            while (tiempo < duracionTransicion)
            {
                tiempo += Time.deltaTime;
                c.a = 1f - Mathf.Clamp01(tiempo / duracionTransicion);
                panelNegro.color = c;
                yield return null;
            }
        }

        gameObject.SetActive(false);
    }

    private void EmpezarJuego()
    {
        if (scriptKaya != null) scriptKaya.enCinematica = false;
        if (scriptPolicia != null) scriptPolicia.enabled = true;

        // Activa la música y los efectos de sonido al terminar el video
        if (AudioManager.instance != null)
            AudioManager.instance.IniciarAudioDelNivel();

        // Enciende el botón de pausa justo al terminar el video
        PauseController pausa = FindFirstObjectByType<PauseController>();
        if (pausa != null)
            pausa.MostrarBotonPausa();
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= AlTerminarVideo;
        }
    }
}
