using UnityEngine;

public class CoinDetect : MonoBehaviour
{
    public UIManager uiManager;
    private int Coin = 0;

    private void Start()
    {
        if (uiManager == null)
            uiManager = FindFirstObjectByType<UIManager>();

        if (uiManager == null)
        {
            GameObject ui = new GameObject("UIManager_Auto");
            uiManager = ui.AddComponent<UIManager>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsCoin(other.gameObject))
            return;

        Coin++;
        Debug.Log("Monedas recogidas: " + Coin);

        if (uiManager != null)
            uiManager.CoinCollected();

        Destroy(other.gameObject);
    }

    private bool IsCoin(GameObject obj)
    {
        if (obj.CompareTag("Coin"))
            return true;

        string name = obj.name.ToLower();
        return name.Contains("coin") || name.Contains("cion") || name.Contains("moneda");
    }
}