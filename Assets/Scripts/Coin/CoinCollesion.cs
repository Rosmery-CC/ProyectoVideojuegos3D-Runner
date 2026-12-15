using UnityEngine;

public class CoinDetect : MonoBehaviour
{
    public UIManager uiManager;
    private int Coin = 0;

    private void Start()
    {
        if (uiManager == null)
            uiManager = FindFirstObjectByType<UIManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            Coin++;
            Debug.Log(Coin);

            if (uiManager != null)
                uiManager.CoinCollected();

            Destroy(other.gameObject);
        }
    }
}