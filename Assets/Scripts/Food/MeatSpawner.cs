using UnityEngine;

public class MeatSpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject meat;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        meat.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.AddIngredient(Ingredient.Meat);
            FoodController.Instance.RegisterVisual(meat);
        }
    }
}