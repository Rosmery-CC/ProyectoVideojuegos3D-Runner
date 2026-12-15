using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Textos")]
    public TMP_Text cointText;   // texto de monedas (0 / 5)
    public TMP_Text timeText;    // texto del temporizador

    [Header("Tiempo")]
    public float startTime = 10f;

    private int totalCoins = 0;
    private int collectedCoins = 0;
    private float timeLeft;
    private bool terminado = false;

    private void Start()
    {
        GameObject[] coins = GameObject.FindGameObjectsWithTag("Coin");
        totalCoins = coins.Length;
        UpdateCoinText();

        timeLeft = startTime;
        UpdateTimeText();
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

        collectedCoins++;
        UpdateCoinText();

        if (collectedCoins >= totalCoins)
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