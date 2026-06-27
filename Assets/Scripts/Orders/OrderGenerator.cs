using System.Collections.Generic;
using UnityEngine;

public static class OrderGenerator
{
    public static Order GenerateOrder()
    {
        Order order = new Order();

        order.food = Food.Shawarma;

        List<Ingredient> allIngredients = new()
        {
            Ingredient.Fries,
            Ingredient.Pickle,
            Ingredient.Parsley,
            Ingredient.Onion,
            Ingredient.Tomato,
            Ingredient.Lettuce
        };

        int ingredientCount = Random.Range(0, 4);

        for (int i = 0; i < ingredientCount; i++)
        {
            int index = Random.Range(0, allIngredients.Count);
            order.ingredients.Add(allIngredients[index]);
            allIngredients.RemoveAt(index);
        }

Sauce[] sauces =
{
    Sauce.None,
    Sauce.Garlic,
    Sauce.Hot,
    Sauce.Mustard,
    Sauce.BBQ,
    Sauce.Ketchup
};        order.sauce = sauces[Random.Range(0, sauces.Length)];

        List<Drink> allDrinks = new()
        {
            Drink.Cola,
            Drink.Fanta,
            Drink.Sprite,
            Drink.Water,
            Drink.Ayran
        };

        int drinkTypes = Random.Range(0, 3);

        for (int i = 0; i < drinkTypes; i++)
        {
            int index = Random.Range(0, allDrinks.Count);
            DrinkOrder drinkOrder = new DrinkOrder();
            drinkOrder.drink = allDrinks[index];
            drinkOrder.amount = Random.Range(1, 3);
            order.drinks.Add(drinkOrder);
            allDrinks.RemoveAt(index);
        }

        return order;
    }
}