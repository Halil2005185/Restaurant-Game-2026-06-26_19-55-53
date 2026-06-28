using System.Collections.Generic;
using UnityEngine;

public class FoodController : MonoBehaviour
{
    private static FoodController _instance;
    public static FoodController Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<FoodController>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("FoodController");
                    _instance = go.AddComponent<FoodController>();
                    Debug.Log("FoodController auto-created.");
                }
            }
            return _instance;
        }
    }

    [Header("Current Doner")]
    public List<Ingredient> ingredients = new();

    public Sauce sauce = Sauce.None;

    public Drink drink = Drink.None;

    [Header("Visual Reset References")]
    public BreadSpawner breadSpawner;
    public List<GameObject> ingredientVisuals = new();

    // Tracks visuals added at runtime by spawners
    private List<GameObject> activeVisuals = new();

    private void Awake()
    {
        _instance = this;
    }

    public void AddIngredient(Ingredient ingredient)
    {
        if (!ingredients.Contains(ingredient))
        {
            ingredients.Add(ingredient);
            Debug.Log("Added Ingredient: " + ingredient);
        }
    }

    public void RegisterVisual(GameObject visual)
    {
        if (visual != null && !activeVisuals.Contains(visual))
        {
            activeVisuals.Add(visual);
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

        // Auto-find BreadSpawner if not assigned
        if (breadSpawner == null)
        {
            breadSpawner = FindFirstObjectByType<BreadSpawner>();
        }

        if (breadSpawner != null)
        {
            breadSpawner.ResetBread();
        }

        // Hide inspector-assigned visuals
        foreach (GameObject visual in ingredientVisuals)
        {
            if (visual != null)
            {
                visual.SetActive(false);
            }
        }

        // Hide runtime-registered visuals
        foreach (GameObject visual in activeVisuals)
        {
            if (visual != null)
            {
                visual.SetActive(false);
            }
        }
        activeVisuals.Clear();
    }
}