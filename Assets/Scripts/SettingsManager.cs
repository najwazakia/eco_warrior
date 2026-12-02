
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

        SetVolume(volume);
        SetFullscreen(fullscreen);

        if (volumeSlider != null)
        {
            volumeSlider.value = volume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
        else
        {
            Debug.LogWarning("SettingsManager: volumeSlider belum diisi di " + gameObject.scene.name);
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = fullscreen;
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        }
        else
        {
            Debug.LogWarning("SettingsManager: fullscreenToggle belum diisi di " + gameObject.scene.name);
        }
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