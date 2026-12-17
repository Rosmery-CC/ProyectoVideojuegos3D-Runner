using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Configuración de Intro")]
    public bool esperarFinDeVideo = true;
    private bool audioActivo = false;

    [Header("Música de Fondo")]
    public AudioClip musicaNivel;
    [Range(0f, 1f)] public float volumenMusica = 0.4f;

    [Header("Efectos del Jugador (Kaya)")]
    public AudioClip sonidoSalto;

    [Header("Efectos de Persecución")]
    public AudioClip sonidoPlacajePolicia;
    public AudioClip sonidoSilbatoPolicia;
    public AudioClip sonidoLadridoPerro;

    [Header("Efectos de Juego y UI")]
    public AudioClip sonidoMoneda;
    public AudioClip sonidoNivelCompletado;
    public AudioClip sonidoGameOver;
    public AudioClip sonidoBotonUI;

    private AudioSource sfxSource;
    private AudioSource musicSource;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.ignoreListenerPause = true;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = volumenMusica;
    }

    void Start()
    {
        if (!esperarFinDeVideo)
        {
            IniciarAudioDelNivel();
        }
    }

    public void IniciarAudioDelNivel()
    {
        audioActivo = true;

        if (musicaNivel != null && !musicSource.isPlaying)
        {
            musicSource.clip = musicaNivel;
            musicSource.Play();
        }
    }

    public void Reproducir(AudioClip clip)
    {
        if (!audioActivo) return;

        if (clip != null && sfxSource != null)
        {
            sfxSource.pitch = 1f;
            sfxSource.PlayOneShot(clip);
        }
    }

    public void ReproducirUI(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.pitch = 1f;
            sfxSource.PlayOneShot(clip);
        }
    }

    public void DetenerMusica()
    {
        if (musicSource != null)
            musicSource.Stop();
    }
}
