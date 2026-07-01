using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    public TextMeshProUGUI timerText;

    private void Update()
    {
        if (GameManager.Instance == null || timerText == null)
            return;

        float time = GameManager.Instance.gameTime;

        if (time < 0f)
            time = 0f;

        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
