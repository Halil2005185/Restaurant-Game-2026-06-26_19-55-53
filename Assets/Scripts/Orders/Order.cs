using System.Collections.Generic;

[System.Serializable]
public class Order
{
    public Food food;

    public List<Ingredient> ingredients = new();

    public Sauce sauce;

    public List<DrinkOrder> drinks = new();
}

[System.Serializable]
public class DrinkOrder
{
    public Drink drink;
    public int amount;
}