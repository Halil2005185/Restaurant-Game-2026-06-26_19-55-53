using System.Collections.Generic;

[System.Serializable]
public class Order
{
    public Food food;

    public List<Ingredient> ingredients = new();

    public Sauce sauce;

    public Drink drink;

    public int drinkAmount;
}