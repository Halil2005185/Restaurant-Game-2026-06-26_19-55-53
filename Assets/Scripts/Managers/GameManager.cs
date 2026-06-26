using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Settings")]
    public float gameTime = 180f; // 3 minutes

    [Header("Game State")]
    public bool isGameRunning = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        isGameRunning = true;
    }

  private void Update()
{
    if (!isGameRunning)
        return;

    gameTime -= Time.deltaTime;

    if (gameTime <= 0)
    {
        gameTime = 0;
        isGameRunning = false;

        Debug.Log("Game Over");
        Debug.Log("Game Over");
        Debug.Log("Game Over");
        Debug.Log("Game Over");
        Debug.Log("Game Over");
        Debug.Log("Game Over");
    }
}
}