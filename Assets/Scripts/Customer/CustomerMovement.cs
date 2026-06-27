using UnityEngine;

public class CustomerMovement : MonoBehaviour
{
    public float moveSpeed = 3f;

    private Vector3 targetPosition;

    private void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }

    public void SetTarget(Transform target)
    {
        targetPosition = target.position;
    }
}