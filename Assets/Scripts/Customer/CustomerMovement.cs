using UnityEngine;

public class CustomerMovement : MonoBehaviour
{
    public float moveSpeed = 3f;

    private Vector3 targetPosition;
    private bool reachedTarget = false;

    private void Update()
    {
        if (reachedTarget)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            reachedTarget = true;

            Customer customer = GetComponent<Customer>();

            if (customer != null)
            {
                customer.ShowOrder();
            }
        }
    }

    public void SetTarget(Transform target)
    {
        targetPosition = target.position;
        reachedTarget = false;
    }
}
