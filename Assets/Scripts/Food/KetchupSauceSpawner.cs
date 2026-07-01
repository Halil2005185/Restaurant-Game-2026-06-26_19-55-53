using UnityEngine;

public class KetchupSauceSpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject ketchupSauce;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        ketchupSauce.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.SetSauce(Sauce.Ketchup);
            FoodController.Instance.RegisterVisual(ketchupSauce);
        }
    }
}