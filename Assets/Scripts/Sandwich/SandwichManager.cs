using UnityEngine;

public class SandwichManager : MonoBehaviour
{
    public static SandwichManager Instance;

    public bool sandwichReady = false;

    private void Awake()
    {
        Instance = this;
    }

    public void SelectSandwich()
    {
        sandwichReady = true;
        Debug.Log("Sandwich Selected");

        // Try to deliver immediately to the customer at the counter
        CustomerManager customerManager = FindFirstObjectByType<CustomerManager>();
        if (customerManager != null)
        {
            Customer[] customers = FindObjectsByType<Customer>(FindObjectsSortMode.None);
            Customer counterCustomer = null;
            foreach (Customer c in customers)
            {
                CustomerTimer t = c.GetComponent<CustomerTimer>();
                if (t != null && t.myPlace == customerManager.counterPoint)
                {
                    counterCustomer = c;
                    break;
                }
            }

            if (counterCustomer != null)
            {
                counterCustomer.DeliverOrder();
            }
        }
    }

    public void ClearSandwich()
    {
        sandwichReady = false;
    }
}