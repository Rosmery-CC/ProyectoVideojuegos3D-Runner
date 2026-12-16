using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Textos")]
    public TMP_Text cointText;   // Texto de monedas (0 / 5)
    public TMP_Text timeText;    // Texto del temporizador

    [Header("Tiempo")]
    public float startTime = 10f;

    [HideInInspector] public bool pausado = false;

    private int totalCoins = 0;
    private int collectedCoins = 0;
    private float timeLeft;
    private bool terminado = false;

    // ==========================================
    // INICIALIZACIÓN DE HUD Y CONTEO DE MONEDAS
    // ==========================================

    private void Start()
    {
        // Si hay un video de introducción activo en la escena, el reloj arranca pausado desde el inicio
        VideoIntroController intro = FindFirstObjectByType<VideoIntroController>();
        if (intro != null && intro.gameObject.activeInHierarchy)
            pausado = true;

        EnsureUI();
        CountCoins();
        UpdateCoinText();

        timeLeft = startTime;
        UpdateTimeText();
    }

    // Crea automáticamente el Canvas y los textos si no están asignados en escena
    private void EnsureUI()
    {
        if (cointText != null && timeText != null)
            return;

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGO = new GameObject("HUD_Canvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }

        if (cointText == null)
            cointText = CreateText(canvas.transform, "CoinText", new Vector2(20, -20), new Vector2(0, 1), new Vector2(0, 1), TextAlignmentOptions.TopLeft);

        if (timeText == null)
            timeText = CreateText(canvas.transform, "TimeText", new Vector2(-20, -20), new Vector2(1, 1), new Vector2(1, 1), TextAlignmentOptions.TopRight);
    }

    private TMP_Text CreateText(Transform parent, string name, Vector2 anchoredPos, Vector2 anchorMin, Vector2 anchorMax, TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);

        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        text.fontSize = 36;
        text.color = Color.white;
        text.alignment = alignment;
        text.text = "";

        RectTransform rect = text.rectTransform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = anchorMax;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = new Vector2(400, 80);

        return text;
    }

    // Cuenta el total de monedas presentes en el nivel actual
    private void CountCoins()
    {
        GameObject[] taggedCoins = GameObject.FindGameObjectsWithTag("Coin");
        if (taggedCoins.Length > 0)
        {
            totalCoins = taggedCoins.Length;
            return;
        }

        // Búsqueda de respaldo por nombre si las monedas no tienen el tag "Coin"
        Transform[] all = FindObjectsByType<Transform>(FindObjectsSortMode.None);
        int count = 0;
        for (int i = 0; i < all.Length; i++)
        {
            string n = all[i].name.ToLower();
            bool looksLikeCoin = n.Contains("cion") || n.Contains("coin") || (n.Contains("moneda") && !n.Contains("monedas"));
            if (!looksLikeCoin)
                continue;

            // Evita contar objetos padre contenedores sin collider propio
            if (all[i].GetComponent<Collider>() != null || all[i].childCount == 0)
                count++;
        }

        totalCoins = count;
    }

    // ==========================================
    // TEMPORIZADOR Y PROGRESO DE NIVEL
    // ==========================================

    private void Update()
    {
        // No descuenta tiempo si el nivel terminó o está pausado por el video de intro
        if (terminado || pausado) return;

        timeLeft -= Time.deltaTime;
        timeLeft = Mathf.Max(timeLeft, 0f);
        UpdateTimeText();

        // Reinicia el nivel si se agota el tiempo
        if (timeLeft <= 0f)
        {
            terminado = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // Suma una moneda recogida y avanza de nivel al completar el objetivo
    public void CoinCollected()
    {
        if (terminado) return;

        collectedCoins++;
        UpdateCoinText();

        if (totalCoins > 0 && collectedCoins >= totalCoins)
        {
            terminado = true;
            LoadNextLevel();
        }
    }

    private void UpdateCoinText()
    {
        if (cointText != null)
            cointText.text = $"{collectedCoins} / {totalCoins}";
    }

    private void UpdateTimeText()
    {
        if (timeText != null)
            timeText.text = timeLeft.ToString("F2");
    }

    // Carga la siguiente escena registrada en Build Settings
    private void LoadNextLevel()
    {
        int siguiente = SceneManager.GetActiveScene().buildIndex + 1;

        if (siguiente < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(siguiente);
        }
        else
        {
            Debug.Log("No hay más niveles en Build Settings.");
        }
    }
}