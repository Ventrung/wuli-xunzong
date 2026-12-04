using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("“Ù∆µøÿ÷∆")]
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] Slider volumeSlider;

    void Start()
    {
        // ≥ı ºªØ“Ù¡øª¨øÈ
        volumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 0.75f);
    }

    public void SetVolume(float volume)
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }
    
    public void BackToPauseMenu()
    {
        //transform.parent.gameObject.SetActive(false);
        PauseHandler pauseHandler = Object.FindAnyObjectByType<PauseHandler>();
        
        pauseHandler.settingsMenu.SetActive(false);
        pauseHandler.pauseMenu.SetActive(true);
    }
}
