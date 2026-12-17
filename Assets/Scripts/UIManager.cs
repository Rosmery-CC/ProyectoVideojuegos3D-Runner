using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Textos")]
    public TMP_Text cointText;   // texto de monedas (0 / 5)
    public TMP_Text timeText;    // texto del temporizador

    [Header("Tiempo")]
    public float startTime = 30f; // Ajusta los segundos del nivel desde el Inspector

    private int totalCoins = 0;
    private int collectedCoins = 0;
    private float timeLeft;
    private bool terminado = false;

    private void Start()
    {
        EnsureUI();
        CountCoins();
        UpdateCoinText();

        timeLeft = startTime;
        UpdateTimeText();
    }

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

    private void CountCoins()
    {
        GameObject[] taggedCoins = GameObject.FindGameObjectsWithTag("Coin");
        if (taggedCoins.Length > 0)
        {
            totalCoins = taggedCoins.Length;
            return;
        }

        // Fallback para escenas donde las monedas no tienen tag "Coin"
        Transform[] all = FindObjectsByType<Transform>(FindObjectsSortMode.None);
        int count = 0;
        for (int i = 0; i < all.Length; i++)
        {
            string n = all[i].name.ToLower();
            bool looksLikeCoin = n.Contains("cion") || n.Contains("coin") || (n.Contains("moneda") && !n.Contains("monedas"));
            if (!looksLikeCoin)
                continue;

            // Evitar contar contenedores/prefabs padre sin collider propio de moneda
            if (all[i].GetComponent<Collider>() != null || all[i].childCount == 0)
                count++;
        }

        totalCoins = count;
    }

    private void Update()
    {
        if (terminado) return;

        timeLeft -= Time.deltaTime;
        timeLeft = Mathf.Max(timeLeft, 0f);
        UpdateTimeText();

        if (timeLeft <= 0f)
        {
            terminado = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void CoinCollected()
    {
        if (terminado) return;

        // Sonido al recoger la moneda
        if (AudioManager.instance != null)
            AudioManager.instance.Reproducir(AudioManager.instance.sonidoMoneda);

        collectedCoins++;
        UpdateCoinText();

        if (totalCoins > 0 && collectedCoins >= totalCoins)
        {
            terminado = true;
            StartCoroutine(CompletarNivelConSonido());
        }
    }

    private IEnumerator CompletarNivelConSonido()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.DetenerMusica();
            AudioManager.instance.Reproducir(AudioManager.instance.sonidoNivelCompletado);
        }

        // Breve espera para que se escuche la fanfarria antes de cambiar de escena
        yield return new WaitForSeconds(1.2f);

        LoadNextLevel();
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

    private void LoadNextLevel()
    {
        int siguiente = SceneManager.GetActiveScene().buildIndex + 1;

        if (siguiente < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(siguiente);
        }
        else
        {
            // Regresa al menú principal (escena 0) al terminar el Nivel 2
            SceneManager.LoadScene(0);
        }
    }
}
