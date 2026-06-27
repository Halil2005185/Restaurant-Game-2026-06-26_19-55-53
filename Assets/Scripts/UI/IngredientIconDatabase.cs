using UnityEngine;

[System.Serializable]
public class IngredientIcon
{
    public Ingredient ingredient;
    public Sprite icon;
}

[System.Serializable]
public class SauceIcon
{
    public Sauce sauce;
    public Sprite icon;
}

[System.Serializable]
public class DrinkIcon
{
    public Drink drink;
    public Sprite icon;
}

[System.Serializable]
public class FoodIcon
{
    public Food food;
    public Sprite icon;
}

public class IngredientIconDatabase : MonoBehaviour
{
    public IngredientIcon[] ingredientIcons;
    public SauceIcon[] sauceIcons;
    public DrinkIcon[] drinkIcons;
    public FoodIcon[] foodIcons;

    public Sprite GetIcon(Ingredient ingredient)
    {
        foreach (IngredientIcon item in ingredientIcons)
        {
            if (item.ingredient == ingredient)
                return item.icon;
        }
        return null;
    }

    public Sprite GetSauceIcon(Sauce sauce)
    {
        foreach (SauceIcon item in sauceIcons)
        {
            if (item.sauce == sauce)
                return item.icon;
        }
        return null;
    }

    public Sprite GetDrinkIcon(Drink drink)
    {
        foreach (DrinkIcon item in drinkIcons)
        {
            if (item.drink == drink)
                return item.icon;
        }
        return null;
    }

    public Sprite GetFoodIcon(Food food)
    {
        foreach (FoodIcon item in foodIcons)
        {
            if (item.food == food)
                return item.icon;
        }
        return null;
    }
}