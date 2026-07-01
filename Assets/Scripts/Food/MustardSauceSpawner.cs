using UnityEngine;

public class MustardSauceSpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject mustardSauce;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        mustardSauce.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.SetSauce(Sauce.Mustard);
            FoodController.Instance.RegisterVisual(mustardSauce);
        }
    }
}