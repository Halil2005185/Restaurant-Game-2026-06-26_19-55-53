using UnityEngine;

public class DrinkManager : MonoBehaviour
{
    public static DrinkManager Instance;

    public Drink selectedDrink = Drink.None;

    private void Awake()
    {
        Instance = this;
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