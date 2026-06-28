using UnityEngine;
using UnityEngine.UI;

public class OrderBubbleUI : MonoBehaviour
{
    [Header("References")]
    public IngredientIconDatabase iconDatabase;

    public Image foodIcon;
    public Transform ingredientsContainer;
    public Transform sauceContainer;
    public Transform drinksContainer;

    public GameObject ingredientIconPrefab;

    public void ShowOrder(Order order)
    {
foreach (Transform child in ingredientsContainer)
    {
        Destroy(child.gameObject);
    }

    foreach (Transform child in sauceContainer)
    {
        Destroy(child.gameObject);
    }

    foreach (Transform child in drinksContainer)
    {
        Destroy(child.gameObject);
    }

        // 1. صورة الدونر
        if (order.food == Food.None)
        {
            foodIcon.gameObject.SetActive(false);
        }
        else
        {
            foodIcon.gameObject.SetActive(true);
            Sprite foodSprite = iconDatabase.GetFoodIcon(order.food);
            if (foodSprite != null)
                foodIcon.sprite = foodSprite;
        }

        // 2. المكونات
        foreach (Ingredient ingredient in order.ingredients)
        {
            AddIcon(ingredientsContainer, iconDatabase.GetIcon(ingredient));
        }

        // 3. الصوص
        if (order.sauce != Sauce.None)
        {
            AddIcon(sauceContainer, iconDatabase.GetSauceIcon(order.sauce));
        }

        // 4. المشروبات
        foreach (DrinkOrder drinkOrder in order.drinks)
        {
            for (int i = 0; i < drinkOrder.amount; i++)
            {
                AddIcon(drinksContainer, iconDatabase.GetDrinkIcon(drinkOrder.drink));
            }
        }
    }

    private void AddIcon(Transform container, Sprite sprite)
    {
        if (sprite == null) return;

        GameObject icon = Instantiate(ingredientIconPrefab, container);
        Image image = icon.GetComponent<Image>();
        image.sprite = sprite;
    }
}