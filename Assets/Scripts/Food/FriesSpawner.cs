using UnityEngine;

public class FriesSpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject fries;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        fries.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.AddIngredient(Ingredient.Fries);
            FoodController.Instance.RegisterVisual(fries);
        }
    }
}