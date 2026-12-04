using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using FMODUnity;

public class MenuHandler : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] private string sceneToLoad;

    [Header("SFX")]
    [SerializeField] private EventReference normalButtonSound;
    [SerializeField] private EventReference antiButtonSound;

    public void LoadScene()
    {
        SceneManager.LoadSceneAsync(sceneToLoad);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void PlayNormalSound()
    {
        AudioManager.instance.PlayOneShotNonAttached(normalButtonSound.Guid.ToString(), default);
    }

    public void PlayAntiSound()
    {
        AudioManager.instance.PlayOneShotNonAttached(antiButtonSound.Guid.ToString(), default);
    }
}
