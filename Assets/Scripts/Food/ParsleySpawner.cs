using UnityEngine;

public class ParsleySpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject parsley;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        parsley.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.AddIngredient(Ingredient.Parsley);
            FoodController.Instance.RegisterVisual(parsley);
        }
    }
}