using UnityEngine;
using TMPro;

public class MoneyUI : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI scoreText;

    private void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (MoneyManager.Instance != null)
        {
            if (moneyText != null)
            {
                moneyText.text = "Money: $" + MoneyManager.Instance.GetMoney();
            }
            
            if (scoreText != null)
            {
                scoreText.text = "Score: " + MoneyManager.Instance.GetScore();
            }
        }
    }
}
