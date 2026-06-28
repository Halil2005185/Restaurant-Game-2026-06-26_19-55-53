using System.Collections.Generic;
using UnityEngine;

public class Customer : MonoBehaviour
{
    public Order order;

    public Sprite[] customerSprites;

    [Header("Rewards & Penalties")]
    public int correctMoneyReward = 15;
    public int correctScoreReward = 10;
    public int incorrectMoneyPenalty = 5;

    private SpriteRenderer spriteRenderer;
    private OrderBubbleUI orderBubbleUI;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        orderBubbleUI = GetComponentInChildren<OrderBubbleUI>();

        if (customerSprites.Length > 0)
        {
            int randomIndex = Random.Range(0, customerSprites.Length);
            spriteRenderer.sprite = customerSprites[randomIndex];
        }

        // Generate the customer's order
        order = OrderGenerator.GenerateOrder();
        orderBubbleUI.gameObject.SetActive(false);

        Debug.Log("===== NEW ORDER =====");
        Debug.Log("Food: " + order.food);

        foreach (Ingredient ingredient in order.ingredients)
        {
            Debug.Log("Ingredient: " + ingredient);
        }

        Debug.Log("Sauce: " + order.sauce);

        foreach (DrinkOrder drink in order.drinks)
        {
            Debug.Log("Drink: " + drink.drink + " x" + drink.amount);
        }
    }

    public void ShowOrder()
    {
        Debug.Log("Show Order Called");

        if (orderBubbleUI == null)
            return;

        orderBubbleUI.gameObject.SetActive(true);
        orderBubbleUI.ShowOrder(order);
    }

    private void OnMouseDown()
    {
        // 1. If player is holding a drink, try to give the drink first
        if (DrinkManager.Instance != null && DrinkManager.Instance.selectedDrink != Drink.None)
        {
            Drink heldDrink = DrinkManager.Instance.selectedDrink;
            if (GiveDrink(heldDrink))
            {
                DrinkManager.Instance.ClearDrink();
            }
            return;
        }

        // 2. Deliver the order when the sandwich is ready
        if (SandwichManager.Instance != null && SandwichManager.Instance.sandwichReady)
        {
            DeliverOrder();
        }
    }

    public bool GiveDrink(Drink drink)
    {
        if (order == null || order.drinks == null)
            return false;

        for (int i = 0; i < order.drinks.Count; i++)
        {
            if (order.drinks[i].drink == drink && order.drinks[i].amount > 0)
            {
                order.drinks[i].amount--;

                if (order.drinks[i].amount == 0)
                {
                    order.drinks.RemoveAt(i);
                }

                if (orderBubbleUI != null)
                {
                    orderBubbleUI.ShowOrder(order);
                }

                Debug.Log("Correct Drink served to customer!");
                return true;
            }
        }

        Debug.Log("Wrong Drink served to customer!");
        return false;
    }

    public void DeliverOrder()
    {
        bool matches = IsCorrectOrder();

        if (matches)
        {
            Debug.Log("Customer accepted the food! Matches successfully.");
            if (MoneyManager.Instance != null)
            {
                MoneyManager.Instance.AddMoney(correctMoneyReward);
                MoneyManager.Instance.AddScore(correctScoreReward);
            }
        }
        else
        {
            Debug.Log("Customer rejected the food! Incorrect order.");
            if (MoneyManager.Instance != null)
            {
                MoneyManager.Instance.AddMoney(-incorrectMoneyPenalty);
            }
        }

        // Clear workbench visual and records
        if (FoodController.Instance != null)
        {
            FoodController.Instance.ClearFood();
        }

        // Clear the sandwich ready state
        if (SandwichManager.Instance != null)
        {
            SandwichManager.Instance.ClearSandwich();
        }

        // Clear selection state in DrinkManager
        if (DrinkManager.Instance != null)
        {
            DrinkManager.Instance.ClearDrink();
        }

        // Customer walks away
        CustomerTimer timer = GetComponent<CustomerTimer>();
        if (timer != null)
        {
            timer.LeaveRestaurant();
        }
    }

    private bool IsCorrectOrder()
    {
        if (order == null || FoodController.Instance == null)
            return false;

        // 1. Check ingredients
        if (!IngredientsMatch(order.ingredients, FoodController.Instance.ingredients))
        {
            Debug.Log("Ingredients check failed.");
            return false;
        }

        // 2. Check sauce
        if (!SauceMatches(order.sauce, FoodController.Instance.sauce))
        {
            Debug.Log("Sauce check failed.");
            return false;
        }

        // 3. Check if all drinks are served
        if (order.drinks.Count > 0)
        {
            Debug.Log("Drink check failed: Customer still has pending drinks in their order.");
            return false;
        }

        return true;
    }

    private bool IngredientsMatch(List<Ingredient> orderIngredients, List<Ingredient> preparedIngredients)
    {
        if (orderIngredients == null) orderIngredients = new List<Ingredient>();
        if (preparedIngredients == null) preparedIngredients = new List<Ingredient>();

        if (orderIngredients.Count != preparedIngredients.Count)
            return false;

        foreach (Ingredient ingredient in orderIngredients)
        {
            if (!preparedIngredients.Contains(ingredient))
                return false;
        }

        return true;
    }

    private bool SauceMatches(Sauce orderSauce, Sauce preparedSauce)
    {
        return orderSauce == preparedSauce;
    }
}