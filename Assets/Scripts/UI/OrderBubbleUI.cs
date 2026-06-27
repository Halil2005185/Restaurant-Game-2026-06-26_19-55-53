using UnityEngine;
using UnityEngine.UI;

public class OrderBubbleUI : MonoBehaviour
{
    [Header("References")]
    public IngredientIconDatabase iconDatabase;
    public Transform ingredientContainer;
    public GameObject ingredientIconPrefab;

    public void AddIngredientIcon(Ingredient ingredient)
    {
        GameObject icon = Instantiate(ingredientIconPrefab, ingredientContainer);

        Image image = icon.GetComponent<Image>();

        Sprite sprite = iconDatabase.GetIcon(ingredient);

        if (sprite != null)
        {
            image.sprite = sprite;
        }
    }
}
