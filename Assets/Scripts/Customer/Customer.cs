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
        orderBubbleUI = GetComponentInChildren<OrderBubbleUI>(true);

        if (customerSprites != null && customerSprites.Length > 0)
        {
            int randomIndex = Random.Range(0, customerSprites.Length);
            spriteRenderer.sprite = customerSprites[randomIndex];
        }

        // Generate the customer's order
        order = OrderGenerator.GenerateOrder();
        
        if (orderBubbleUI != null)
        {
            orderBubbleUI.gameObject.SetActive(false);
        }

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
        // 1. If player is holding a drink, give the drink first
        if (DrinkManager.Instance != null && DrinkManager.Instance.selectedDrink != Drink.None)
        {
            Drink heldDrink = DrinkManager.Instance.selectedDrink;
            if (GiveDrink(heldDrink))
            {
                DrinkManager.Instance.ClearDrink();
            }
            return;
        }

        // 2. If the doner has ingredients, deliver it to the customer
        if (order.food != Food.None && FoodController.Instance != null && FoodController.Instance.ingredients.Count > 0)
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
                CheckOrderComplete();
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
            Debug.Log("happy");
            if (MoneyManager.Instance != null)
            {
                MoneyManager.Instance.AddMoney(correctMoneyReward);
                MoneyManager.Instance.AddScore(correctScoreReward);
            }
        }
        else
        {
            Debug.Log("angry");
            if (MoneyManager.Instance != null)
            {
                MoneyManager.Instance.AddMoney(-incorrectMoneyPenalty);
            }
        }

        // Always remove food, ingredients, sauce from order (customer takes it either way)
        order.food = Food.None;
        order.ingredients.Clear();
        order.sauce = Sauce.None;

        if (orderBubbleUI != null)
        {
            orderBubbleUI.ShowOrder(order);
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

        CheckOrderComplete();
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
                        Debug.Log("Sauce check failed.");

            return false;
        }

        return true;
    }

    private void CheckOrderComplete()
    {
        if (order.food == Food.None && order.drinks.Count == 0)
        {
            CustomerTimer timer = GetComponent<CustomerTimer>();
            if (timer != null)
            {
                timer.LeaveRestaurant();
            }
        }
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

// Check if the sauce matches the order
    private bool SauceMatches(Sauce orderSauce, Sauce preparedSauce)
    {
        return orderSauce == preparedSauce;
    }
}