using UnityEngine;

public class Customer : MonoBehaviour
{
    public Order order;

    public Sprite[] customerSprites;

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
}