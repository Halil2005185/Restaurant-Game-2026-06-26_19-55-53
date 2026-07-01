using UnityEngine;

public class SauceSpawner : MonoBehaviour
{
    public GameObject bread;
    public GameObject sauce;
    public Sauce sauceType = Sauce.None;

    private void OnMouseDown()
    {
        if (!bread.activeSelf)
            return;

        sauce.SetActive(true);

        if (FoodController.Instance != null)
        {
            FoodController.Instance.SetSauce(sauceType);
            FoodController.Instance.RegisterVisual(sauce);
        }
    }
}