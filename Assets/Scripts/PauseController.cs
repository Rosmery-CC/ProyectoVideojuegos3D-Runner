using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    [Header("UI de Pausa")]
    public GameObject panelPausa;
    public GameObject botonPausaHUD;
    public string nombreEscenaMenu = "Menu";

    [Header("Referencia al Jugador (se busca automático si queda vacío)")]
    public MovimientoJugador scriptKaya;

    private bool enPausa = false;

    void Start()
    {
        if (panelPausa != null)
            panelPausa.SetActive(false);

        if (scriptKaya == null)
            scriptKaya = FindFirstObjectByType<MovimientoJugador>();

        if (botonPausaHUD != null)
        {
            bool ocultoPorVideo = scriptKaya != null && scriptKaya.enCinematica;
            botonPausaHUD.SetActive(!ocultoPorVideo);
        }
    }

    public void MostrarBotonPausa()
    {
        if (botonPausaHUD != null && !enPausa)
            botonPausaHUD.SetActive(true);
    }

    void Update()
    {
        // Detecta tecla Escape o P usando el nuevo Input System
        bool teclaPausa = Keyboard.current != null && 
                          (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame);

        if (teclaPausa)
        {
            if (enPausa)
                ReanudarJuego();
            else
                PausarJuego();
        }
    }

    public void PausarJuego()
    {
        if (scriptKaya != null && (scriptKaya.enCinematica || scriptKaya.atrapado))
            return;

        if (AudioManager.instance != null)
            AudioManager.instance.ReproducirUI(AudioManager.instance.sonidoBotonUI);

        enPausa = true;
        if (panelPausa != null) panelPausa.SetActive(true);
        if (botonPausaHUD != null) botonPausaHUD.SetActive(false);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReanudarJuego()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.ReproducirUI(AudioManager.instance.sonidoBotonUI);

        enPausa = false;
        if (panelPausa != null) panelPausa.SetActive(false);
        if (botonPausaHUD != null) botonPausaHUD.SetActive(true);

        Time.timeScale = 1f;
    }

    public void IrAlMenuDesdePausa()
    {
        StartCoroutine(CambiarEscenaConSonido(nombreEscenaMenu));
    }

    private IEnumerator CambiarEscenaConSonido(string escena)
    {
        if (AudioManager.instance != null)
            AudioManager.instance.ReproducirUI(AudioManager.instance.sonidoBotonUI);

        yield return new WaitForSecondsRealtime(0.55f);

        Time.timeScale = 1f;
        SceneManager.LoadScene(escena);
    }
}
