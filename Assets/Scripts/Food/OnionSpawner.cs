using UnityEngine;

public class OnionSpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject onion;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        onion.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.AddIngredient(Ingredient.Onion);
            FoodController.Instance.RegisterVisual(onion);
        }
    }
}