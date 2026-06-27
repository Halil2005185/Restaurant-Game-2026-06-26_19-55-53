using UnityEngine;

public class BreadSpawner : MonoBehaviour
{
    public GameObject bread;

    private void OnMouseDown()
    {
        bread.SetActive(true);
    }
}