using System.Collections.Generic;
using UnityEngine;

public static class OrderGenerator
{
    public static Order GenerateOrder()
    {
        Order order = new Order();

        // Main food
        order.food = Food.Shawarma;

        // ---------------- Ingredients ----------------

        List<Ingredient> allIngredients = new()
        {
            Ingredient.Fries,
            Ingredient.Pickle,
            Ingredient.Parsley,
            Ingredient.Onion,
            Ingredient.Tomato,
            Ingredient.Lettuce
        };

        int ingredientCount = Random.Range(0, 4); // 0-3 ingredients

        for (int i = 0; i < ingredientCount; i++)
        {
            int index = Random.Range(0, allIngredients.Count);

            order.ingredients.Add(allIngredients[index]);

            // Remove so it can't be selected twice
            allIngredients.RemoveAt(index);
        }

        // ---------------- Sauce ----------------

        Sauce[] sauces =
        {
            Sauce.None,
            Sauce.Garlic,
            Sauce.Hot
        };

        order.sauce = sauces[Random.Range(0, sauces.Length)];

        // ---------------- Drinks ----------------

        List<Drink> allDrinks = new()
        {
            Drink.Cola,
            Drink.Fanta,
            Drink.Sprite,
            Drink.Water,
            Drink.Ayran
        };

        int drinkTypes = Random.Range(0, 3); // 0-2 different drinks

        for (int i = 0; i < drinkTypes; i++)
        {
            int index = Random.Range(0, allDrinks.Count);

            DrinkOrder drinkOrder = new DrinkOrder();
            drinkOrder.drink = allDrinks[index];
            drinkOrder.amount = Random.Range(1, 3); // 1-2

            order.drinks.Add(drinkOrder);

            allDrinks.RemoveAt(index);
        }

        return order;
    }
}