using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public AudioSource audioSource;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public void StartGame()
    {
        SceneManager.LoadScene("LevelSelect");
    }
    public void SoundOn()
    {
        audioSource.Play();
    }
    public void SoundOff()
    {
        audioSource.Pause();
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void Pause()
    {
        SceneManager.LoadScene("LevelSelect");
    }
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
