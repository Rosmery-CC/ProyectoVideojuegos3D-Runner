using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSystem : MonoBehaviour
{
    // Nombres exactos de tus escenas (como aparecen en Assets/Scenes)
    [SerializeField] private string escenaMenu = "Menu";
    [SerializeField] private string escenaNiveles = "Niveles";
    [SerializeField] private string escenaNivel1 = "Nivel 1";
    [SerializeField] private string escenaNivel2 = "escena2";

    // ==========================================
    // MENÚ PRINCIPAL Y NAVEGACIÓN GENERAL
    // ==========================================

    // Botón JUGAR: inicia directo en el Nivel 1
    public void Jugar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaNivel1);
    }

    // Botón NIVELES: abre la pantalla de selección de niveles
    public void Niveles()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaNiveles);
    }

    // Botón VOLVER AL MENÚ: regresa al menú principal
    public void VolverMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }

    // Botón SALIR A MENÚ: para el engranaje o el botón de pausa dentro de un nivel
    public void SalirAMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }

    // Botón SALIR DEL JUEGO: cierra la aplicación
    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ==========================================
    // SELECCIÓN DE NIVELES (solo tienes 2)
    // ==========================================

    public void AbrirNivel1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaNivel1);
    }

    public void AbrirNivel2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaNivel2);
    }
}