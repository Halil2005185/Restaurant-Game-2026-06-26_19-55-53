using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public Image buttonImage;

    public Sprite soundOnButton;
    public Sprite soundOffButton;

    private bool isMuted;

    private void Start()
    {
        isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;

        AudioListener.pause = isMuted;

        buttonImage.sprite = isMuted ? soundOffButton : soundOnButton;
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;

        AudioListener.pause = isMuted;

        buttonImage.sprite = isMuted ? soundOffButton : soundOnButton;

        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
        PlayerPrefs.Save();
    }
}