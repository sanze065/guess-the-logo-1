using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public Slider volumeSlider;
    public AudioSource musicSource;

    void Start()
    {
        // Če je glasnost že shranjena, jo naloži
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);

        volumeSlider.value = savedVolume;
        musicSource.volume = savedVolume;

        // Ko premakneš slider, se pokliče funkcija
        volumeSlider.onValueChanged.AddListener(ChangeVolume);
    }

    public void ChangeVolume(float volume)
    {
        musicSource.volume = volume;

        // Shrani glasnost
        PlayerPrefs.SetFloat("Volume", volume);
        PlayerPrefs.Save();
    }
}