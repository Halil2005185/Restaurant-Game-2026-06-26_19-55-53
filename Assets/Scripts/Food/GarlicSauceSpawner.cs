using UnityEngine;

public class GarlicSauceSpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject garlicSauce;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        garlicSauce.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.SetSauce(Sauce.Garlic);
            FoodController.Instance.RegisterVisual(garlicSauce);
        }
    }
}