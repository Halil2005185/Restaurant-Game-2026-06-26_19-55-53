using UnityEngine;

public class BBQSauceSpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject bbqSauce;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        bbqSauce.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.SetSauce(Sauce.BBQ);
            FoodController.Instance.RegisterVisual(bbqSauce);
        }
    }
}