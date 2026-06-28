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
        }
        else
        {
            Debug.LogWarning("FoodController.Instance is null! Make sure there is an active FoodController in the scene.");
        }
    }
}