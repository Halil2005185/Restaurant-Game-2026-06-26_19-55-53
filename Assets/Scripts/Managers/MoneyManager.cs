using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance;

    [Header("Values")]
    [SerializeField] private int money = 0;
    [SerializeField] private int score = 0;

    [Header("UI Reference")]
    public MoneyUI moneyUI;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public int GetMoney()
    {
        return money;
    }

    public int GetScore()
    {
        return score;
    }

    public void AddMoney(int amount)
    {
        money += amount;
        Debug.Log("Money updated: " + money);
        if (moneyUI != null)
        {
            moneyUI.UpdateUI();
        }
    }

    public void AddScore(int points)
    {
        score += points;
        Debug.Log("Score updated: " + score);
        if (moneyUI != null)
        {
            moneyUI.UpdateUI();
        }
    }

    public void ResetValues()
    {
        money = 0;
        score = 0;
        if (moneyUI != null)
        {
            moneyUI.UpdateUI();
        }
    }
}
