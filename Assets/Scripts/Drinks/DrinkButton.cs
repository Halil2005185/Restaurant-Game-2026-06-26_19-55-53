using UnityEngine;

public class DrinkButton : MonoBehaviour
{
    public Drink drink;

    private void OnMouseDown()
    {
        Debug.Log("Clicked Drink");

        if (DrinkManager.Instance == null)
            return;

        DrinkManager.Instance.GiveDrink(drink);
    }
}