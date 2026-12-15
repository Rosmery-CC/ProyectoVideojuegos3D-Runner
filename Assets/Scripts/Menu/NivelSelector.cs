using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNiveles : MonoBehaviour
{
    // Nombres exactos de tus escenas (como aparecen en Assets/Scenes)
    [SerializeField] private string menuPrincipal = "Menu";
    [SerializeField] private string pantallaNiveles = "Niveles";
    [SerializeField] private string nivel1 = "Nivel 1";
    [SerializeField] private string nivel2 = "escena2";

    // Botón "Jugar" del Menu -> lleva a la pantalla de selección
    public void IrASeleccionNiveles()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(pantallaNiveles);
    }

    // Botones de la pantalla "Niveles"
    public void CargarNivel1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nivel1);
    }

    public void CargarNivel2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nivel2);
    }

    // Botón "Menú" dentro de los niveles o del panel de pausa
    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuPrincipal);
    }

    // Botón "Salir"
    public void Salir()
    {
        Debug.Log("Saliendo del juego...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}