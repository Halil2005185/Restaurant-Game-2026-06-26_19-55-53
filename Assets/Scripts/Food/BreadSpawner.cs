using UnityEngine;

public class BreadSpawner : MonoBehaviour
{
    public GameObject bread;

    private bool hasBread = false;

    private void OnMouseDown()
    {
        if (hasBread)
            return;

        bread.SetActive(true);
        hasBread = true;
    }

    public void ResetBread()
    {
        hasBread = false;
        bread.SetActive(false);
    }
}