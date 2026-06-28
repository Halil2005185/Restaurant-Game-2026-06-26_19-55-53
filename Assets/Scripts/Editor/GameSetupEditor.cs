using UnityEngine;
using UnityEditor;

public class GameSetupEditor : MonoBehaviour
{
    [MenuItem("Tools/Setup Game Managers")]
    public static void SetupManagers()
    {
        // 1. FoodController
        if (FindFirstObjectByType<FoodController>() == null)
        {
            GameObject foodController = new GameObject("FoodController");
            foodController.AddComponent<FoodController>();
            Debug.Log("Created FoodController");
        }
        else
        {
            Debug.Log("FoodController already exists");
        }

        // 2. SandwichManager
        if (FindFirstObjectByType<SandwichManager>() == null)
        {
            GameObject sandwichManager = new GameObject("SandwichManager");
            sandwichManager.AddComponent<SandwichManager>();
            Debug.Log("Created SandwichManager");
        }
        else
        {
            Debug.Log("SandwichManager already exists");
        }

        // 3. DrinkManager
        if (FindFirstObjectByType<DrinkManager>() == null)
        {
            GameObject drinkManager = new GameObject("DrinkManager");
            drinkManager.AddComponent<DrinkManager>();
            Debug.Log("Created DrinkManager");
        }
        else
        {
            Debug.Log("DrinkManager already exists");
        }

        // 4. MoneyManager
        if (FindFirstObjectByType<MoneyManager>() == null)
        {
            GameObject moneyManager = new GameObject("MoneyManager");
            moneyManager.AddComponent<MoneyManager>();
            Debug.Log("Created MoneyManager");
        }
        else
        {
            Debug.Log("MoneyManager already exists");
        }

        Debug.Log("===== Game Managers Setup Complete! =====");
    }
}
