using UnityEngine;

public class SandwichManager : MonoBehaviour
{
    private static SandwichManager _instance;
    public static SandwichManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<SandwichManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("SandwichManager");
                    _instance = go.AddComponent<SandwichManager>();
                    Debug.Log("SandwichManager auto-created.");
                }
            }
            return _instance;
        }
    }

    public bool sandwichReady = false;

    private void Awake()
    {
        _instance = this;
    }

    public void SelectSandwich()
    {
        sandwichReady = true;
        Debug.Log("Sandwich Selected (Saved for delivery)");
    }

    public void ClearSandwich()
    {
        sandwichReady = false;
    }
}