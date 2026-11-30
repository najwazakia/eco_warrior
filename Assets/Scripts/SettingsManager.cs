
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public Slider volumeSlider;
    public Toggle fullscreenToggle;

    private void Start()
    {
        float volume = PlayerPrefs.GetFloat("Volume", 1f);
        bool fullscreen =
            PlayerPrefs.GetInt("Fullscreen", 1) == 1;

        volumeSlider.value = volume;
        fullscreenToggle.isOn = fullscreen;

        SetVolume(volume);
        SetFullscreen(fullscreen);

        volumeSlider.onValueChanged.AddListener(SetVolume);
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
    }

    public void SetFullscreen(bool value)
    {
        Screen.fullScreen = value;

        PlayerPrefs.SetInt("Fullscreen", value ? 1 : 0);
    }
}