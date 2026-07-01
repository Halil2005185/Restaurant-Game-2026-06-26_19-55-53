using UnityEngine;

public class PicklesSpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject pickles;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        pickles.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.AddIngredient(Ingredient.Pickle);
            FoodController.Instance.RegisterVisual(pickles);
        }
    }
}