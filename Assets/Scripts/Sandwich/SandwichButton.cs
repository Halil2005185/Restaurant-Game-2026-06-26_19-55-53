using UnityEngine;

public class SandwichButton : MonoBehaviour
{
    private void OnMouseDown()
    {
        if (SandwichManager.Instance == null)
            return;

        SandwichManager.Instance.SelectSandwich();
    }
}