 using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void LoadGame()
    {
        SoundManager.Instance.PlaySFX("click");
        GameManager.Instance.StartGame();
    }
    
    public void ExitGame()
    {
        SoundManager.Instance.PlaySFX("click");
        Application.Quit();
    }

    public void OpenSettings()
    {
        SoundManager.Instance.PlaySFX("click");
        SceneManager.LoadScene(2);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
