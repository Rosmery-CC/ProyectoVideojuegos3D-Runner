using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class VideoIntroController : MonoBehaviour
{
    [Header("Referencias del Video")]
    public VideoPlayer videoPlayer;
    public float duracionTransicion = 0.8f;

    [Header("Scripts de Juego")]
    public MovimientoJugador scriptKaya;
    public MovimientoJugador2 scriptPolicia;

    private bool terminando = false;

    private void Start()
    {
        if (scriptKaya != null) scriptKaya.enabled = false;
        if (scriptPolicia != null) scriptPolicia.enabled = false;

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
        if (!terminando && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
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
        EmpezarJuego();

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

        // Apaga el reproductor por completo para que no quede ningún fotograma fantasma
        gameObject.SetActive(false);
    }

    private void EmpezarJuego()
    {
        if (scriptKaya != null) scriptKaya.enabled = true;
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
