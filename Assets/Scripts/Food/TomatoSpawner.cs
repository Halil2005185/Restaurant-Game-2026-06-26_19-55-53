using UnityEngine;

public class TomatoSpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject tomato;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        tomato.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.AddIngredient(Ingredient.Tomato);
            FoodController.Instance.RegisterVisual(tomato);
        }
    }
}