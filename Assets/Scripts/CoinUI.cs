using UnityEngine;
using TMPro;

public class CoinUI : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public int totalCoins;

    private int collected = 0;

    void Start()
    {
        collected = 0;
        UpdateText();
    }

    public void UpdateCoin()
    {
        collected++;
        UpdateText();
    }

    void UpdateText()
    {
        coinText.text = "Coins: " + collected + "/" + totalCoins;
    }
}