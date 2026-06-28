using UnityEngine;

public class CustomerManager : MonoBehaviour
{
    [Header("Customer Settings")]
public GameObject[] customerPrefabs;

    public Transform spawnPoint;
    public Transform counterPoint;
    public Transform queuePoint1;
    public Transform exitPoint;

    [Header("Spawn Settings")]
    public float spawnTime = 5f;
    public int maxCustomers = 2;

    private float timer;

    private bool counterOccupied = false;
    private bool queueOccupied = false;

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (!GameManager.Instance.isGameRunning)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnTime)
        {
            SpawnCustomer();
            timer = 0f;
        }
    }

    void SpawnCustomer()
{
    if (counterOccupied && queueOccupied)
        return;

int randomIndex = Random.Range(0, customerPrefabs.Length);

GameObject customer = Instantiate(
    customerPrefabs[randomIndex],
    spawnPoint.position,
    Quaternion.identity
);
    CustomerMovement movement = customer.GetComponent<CustomerMovement>();
    CustomerTimer customerTimer = customer.GetComponent<CustomerTimer>();

    if (!counterOccupied)
    {
        movement.SetTarget(counterPoint);
        customerTimer.myPlace = counterPoint;
        counterOccupied = true;
    }
    else if (!queueOccupied)
    {
        movement.SetTarget(queuePoint1);
        customerTimer.myPlace = queuePoint1;
        queueOccupied = true;
    }
}

    public void CustomerLeft(Transform place)
    {
        if (place == counterPoint)
            counterOccupied = false;
        else if (place == queuePoint1)
            queueOccupied = false;
    }
}