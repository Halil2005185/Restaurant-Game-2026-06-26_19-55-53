using UnityEngine;

public class CustomerTimer : MonoBehaviour
{
    public float waitTime = 60f;
    public Transform myPlace;

    private float timer;
    private CustomerMovement movement;
    private bool leaving = false;
    private CustomerManager manager;

    private void Start()
    {
        timer = waitTime;
        movement = GetComponent<CustomerMovement>();
        manager = FindFirstObjectByType<CustomerManager>();
    }

    private void Update()
    {
        if (leaving)
        {
            if (Vector3.Distance(transform.position, manager.exitPoint.position) < 0.1f)
            {
                manager.CustomerLeft(myPlace);
                Destroy(gameObject);
            }

            return;
        }

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            LeaveRestaurant();
        }
    }

    public void LeaveRestaurant()
    {
        leaving = true;

        // Hide the order bubble so it doesn't follow the customer
        OrderBubbleUI orderBubble = GetComponentInChildren<OrderBubbleUI>(true);
        if (orderBubble != null)
        {
            orderBubble.gameObject.SetActive(false);
        }

        movement.SetTarget(manager.exitPoint);
    }
}