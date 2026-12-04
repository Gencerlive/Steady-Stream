using FMOD.Studio;
using FMODUnity;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("GameObjects")]
    [SerializeField] private GameObject originMenu;
    [SerializeField] private GameObject settingsMenu;
    
    [Header("Audio")]
    [SerializeField] private List<Slider> soundSliders;
    private List<string> busNames = new List<string> { "Master", "Music", "SFX" };
    private Bus[] Buses = new Bus[3];
    private FMOD.System coreSystem;

    [Header("Variables")]
    [HideInInspector] public bool screenOn;

    private void Start()
    {
        settingsMenu.SetActive(false);

        //Grab all the buses from FMOD
        Buses[0] = RuntimeManager.GetBus("bus:/");
        Buses[1] = RuntimeManager.GetBus("bus:/Music");
        Buses[2] = RuntimeManager.GetBus("bus:/SFX");

        FMODUnity.RuntimeManager.StudioSystem.getCoreSystem(out coreSystem);
        
        LoadVolume();
    }

    public void OpenSettings()
    {
        originMenu.SetActive(false);
        settingsMenu.SetActive(true);

        screenOn = true;
    }

    public void CloseSettings()
    {
        originMenu.SetActive(true);
        settingsMenu.SetActive(false);

        screenOn = false;
    }

    //AUDIO METHODS
    private void UpdateVolume(float volume, int index)
    {
        float calculatedVolume = volume;

        Buses[index].setVolume(volume);

        PlayerPrefs.SetFloat(busNames[index], calculatedVolume);
    }

    private void LoadVolume()
    {
        for (int i = 0; i < 3; i++)
        {
            float volume = PlayerPrefs.GetFloat(busNames[i]);

            soundSliders[i].value = volume;

            Buses[i].setVolume(volume);
        }
    }

    //METHODS USED FOR DYNAMIC SLIDERS
    //
    public void UpdateMasterVolume(float volume)
    {
        UpdateVolume(volume, 0);
    }

    public void UpdateMusicVolume(float volume)
    {
        UpdateVolume(volume, 1);
    }

    public void UpdateSFXVolume(float volume)
    {
        UpdateVolume(volume, 2);
    }
    //End dynamic slider methods
}
