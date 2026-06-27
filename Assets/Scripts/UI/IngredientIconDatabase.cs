using UnityEngine;

[System.Serializable]
public class IngredientIcon
{
    public Ingredient ingredient;
    public Sprite icon;
}

public class IngredientIconDatabase : MonoBehaviour
{
    public IngredientIcon[] ingredientIcons;

    public Sprite GetIcon(Ingredient ingredient)
    {
        foreach (IngredientIcon item in ingredientIcons)
        {
            if (item.ingredient == ingredient)
            {
                return item.icon;
            }
        }

        return null;
    }
}