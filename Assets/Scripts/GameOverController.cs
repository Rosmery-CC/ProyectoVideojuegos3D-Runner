using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    [Header("UI de Derrota y Transición")]
    public GameObject panelGameOver;
    public Image panelTransicion; // Arrastra aquí el mismo PanelTransicion negro
    public float duracionFade = 0.6f;

    [Header("Nombre exacto de tu escena de Menú")]
    public string nombreEscenaMenu = "Menu";

    void Start()
    {
        Time.timeScale = 1f;
        
        if (panelGameOver != null)
            panelGameOver.SetActive(false);

        // Asegura que la pantalla negra empiece transparente y no bloquee los clics
        if (panelTransicion != null)
        {
            panelTransicion.gameObject.SetActive(true);
            panelTransicion.raycastTarget = false;
            Color c = panelTransicion.color;
            c.a = 0f;
            panelTransicion.color = c;
        }
    }

    // Esta función inicia la transición suave hacia el Game Over
    public void ActivarGameOver()
    {
        // Oculta el botón de pausa al perder
        PauseController pausa = FindFirstObjectByType<PauseController>();
        if (pausa != null && pausa.botonPausaHUD != null)
            pausa.botonPausaHUD.SetActive(false);

        StartCoroutine(TransicionHaciaGameOver());
    }

    private IEnumerator TransicionHaciaGameOver()
    {
        // Detiene la música de persecución y reproduce el sonido de derrota
        if (AudioManager.instance != null)
        {
            AudioManager.instance.DetenerMusica();
            AudioManager.instance.ReproducirUI(AudioManager.instance.sonidoGameOver);
        }

        // Aseguramos que el panel negro esté hasta adelante para tapar todo
        if (panelTransicion != null)
        {
            panelTransicion.gameObject.SetActive(true);
            panelTransicion.transform.SetAsLastSibling();
            Color c = panelTransicion.color;
            c.a = 0f;
            panelTransicion.color = c;

            // 1. Oscurece a negro sobre la caída de Kaya
            float tiempo = 0f;
            while (tiempo < duracionFade)
            {
                tiempo += Time.unscaledDeltaTime;
                c.a = Mathf.Clamp01(tiempo / duracionFade);
                panelTransicion.color = c;
                yield return null;
            }
        }

        // 2. Activa la pantalla de ¡ATRAPADO! y pausa el juego
        if (panelGameOver != null)
            panelGameOver.SetActive(true);

        // Desbloquea el cursor por si estaba oculto jugando
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;

        // 3. Aclara la pantalla revelando la imagen de ¡ATRAPADO!
        if (panelTransicion != null)
        {
            panelTransicion.transform.SetAsLastSibling();
            float tiempo = 0f;
            Color c = panelTransicion.color;
            while (tiempo < duracionFade)
            {
                tiempo += Time.unscaledDeltaTime;
                c.a = 1f - Mathf.Clamp01(tiempo / duracionFade);
                panelTransicion.color = c;
                yield return null;
            }
        }
    }

    public void ReiniciarNivel()
    {
        StartCoroutine(CargarConSonido(SceneManager.GetActiveScene().name));
    }

    public void IrAlMenu()
    {
        StartCoroutine(CargarConSonido(nombreEscenaMenu));
    }

    private IEnumerator CargarConSonido(string nombreEscena)
    {
        if (AudioManager.instance != null)
            AudioManager.instance.ReproducirUI(AudioManager.instance.sonidoBotonUI);

        // Espera 0.55 segundos en tiempo real para que suene BotonClick antes de cambiar de escena
        yield return new WaitForSecondsRealtime(0.55f);

        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscena);
    }
}
