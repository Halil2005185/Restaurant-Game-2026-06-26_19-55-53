using UnityEngine;

public class DrinkManager : MonoBehaviour
{
    private static DrinkManager _instance;
    public static DrinkManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<DrinkManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("DrinkManager");
                    _instance = go.AddComponent<DrinkManager>();
                    Debug.Log("DrinkManager auto-created.");
                }
            }
            return _instance;
        }
    }

    public Drink selectedDrink = Drink.None;

    private void Awake()
    {
        _instance = this;
    }

    public void GiveDrink(Drink drink)
    {
        selectedDrink = drink;

        if (FoodController.Instance != null)
        {
            FoodController.Instance.SetDrink(drink);
        }

        Debug.Log("Selected Drink: " + drink);
    }

    public void ClearDrink()
    {
        selectedDrink = Drink.None;

        if (FoodController.Instance != null)
        {
            FoodController.Instance.SetDrink(Drink.None);
        }
    }
}