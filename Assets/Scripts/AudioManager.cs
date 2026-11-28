using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.UIElements;

public class AudioManager : MonoBehaviour 
{
    public static AudioManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null)
            Debug.LogError("Repeat AudioSetup");

        instance = this;
    }

    public void PlayOneShotAttached(string sound, GameObject gameObject)
    {
        RuntimeManager.PlayOneShotAttached(sound, gameObject);
    }

    public void PlayOneShotNonAttached(string sound, Vector3 pos)
    {
        RuntimeManager.PlayOneShot(sound, pos);
    }

    public EventInstance CreateInstance(EventReference eventReference)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
        return eventInstance;
    }
}
