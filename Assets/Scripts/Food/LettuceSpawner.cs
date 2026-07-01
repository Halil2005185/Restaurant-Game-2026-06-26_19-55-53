using UnityEngine;

public class LettuceSpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject lettuce;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        lettuce.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.AddIngredient(Ingredient.Lettuce);
            FoodController.Instance.RegisterVisual(lettuce);
        }
    }
}