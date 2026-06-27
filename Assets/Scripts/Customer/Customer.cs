using UnityEngine;

public class Customer : MonoBehaviour
{
    public Order order;

    public Sprite[] customerSprites;

    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (customerSprites.Length > 0)
        {
            int randomIndex = Random.Range(0, customerSprites.Length);
            spriteRenderer.sprite = customerSprites[randomIndex];
        }

        order = OrderGenerator.GenerateOrder();

        Debug.Log("===== NEW ORDER =====");
        Debug.Log("Food: " + order.food);

        foreach (Ingredient ingredient in order.ingredients)
        {
            Debug.Log("Ingredient: " + ingredient);
        }

        Debug.Log("Sauce: " + order.sauce);
        Debug.Log("Drink: " + order.drink + " x" + order.drinkAmount);
    }
}