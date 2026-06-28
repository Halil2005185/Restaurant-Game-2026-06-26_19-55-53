using System.Collections.Generic;
using UnityEngine;

public class FoodController : MonoBehaviour
{
    public static FoodController Instance;

    [Header("Current Doner")]
    public List<Ingredient> ingredients = new();

    public Sauce sauce = Sauce.None;

    public Drink drink = Drink.None;

    [Header("Visual Reset References")]
    public BreadSpawner breadSpawner;
    public List<GameObject> ingredientVisuals = new();

    private void Awake()
    {
        Instance = this;
    }

    public void AddIngredient(Ingredient ingredient)
    {
        if (!ingredients.Contains(ingredient))
        {
            ingredients.Add(ingredient);
            Debug.Log("Added Ingredient: " + ingredient);
        }
    }

    public void SetSauce(Sauce newSauce)
    {
        sauce = newSauce;
        Debug.Log("Sauce: " + sauce);
    }

    public void SetDrink(Drink newDrink)
    {
        drink = newDrink;
        Debug.Log("Drink: " + drink);
    }

    public bool HasIngredient(Ingredient ingredient)
    {
        return ingredients.Contains(ingredient);
    }

    public void ClearFood()
    {
        ingredients.Clear();
        sauce = Sauce.None;
        drink = Drink.None;

        if (breadSpawner != null)
        {
            breadSpawner.ResetBread();
        }

        foreach (GameObject visual in ingredientVisuals)
        {
            if (visual != null)
            {
                visual.SetActive(false);
            }
        }
    }
}