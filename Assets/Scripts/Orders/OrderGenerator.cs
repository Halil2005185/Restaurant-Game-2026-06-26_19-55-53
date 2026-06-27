using System.Collections.Generic;
using UnityEngine;

public static class OrderGenerator
{
    public static Order GenerateOrder()
    {
        Order order = new Order();

        order.food = Food.Shawarma;

        if (Random.value > 0.5f)
            order.ingredients.Add(Ingredient.Onion);

        if (Random.value > 0.5f)
            order.ingredients.Add(Ingredient.Tomato);

        if (Random.value > 0.5f)
            order.ingredients.Add(Ingredient.Lettuce);

        if (Random.value > 0.5f)
            order.ingredients.Add(Ingredient.Pickle);

        if (Random.value > 0.5f)
            order.ingredients.Add(Ingredient.Fries);

        order.sauce = Random.value > 0.5f ? Sauce.Garlic : Sauce.Hot;

        order.drink = (Drink)Random.Range(1, 6);

        order.drinkAmount = Random.Range(1, 4);

        return order;
    }
}