using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Settings")]
    public float gameTime = 180f; // 3 minutes

    [Header("Game State")]
    public bool isGameRunning = false;

    [Header("UI")]
    public GameOverUI gameOverUI;

    private void Awake()
    {
        Debug.Log("Awake");

        if (Instance == null)
        {
            Instance = this;
            Debug.Log("Instance Set");
        }
        else
        {
            Debug.Log("Duplicate");
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Debug.Log("Start");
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

            if (gameOverUI != null)
            {
                gameOverUI.ShowGameOver();
            }
        }
    }
}