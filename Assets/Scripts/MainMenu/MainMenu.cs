using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string _GameplayTestSceneName;
    [SerializeField] private string _UITestSceneName;

    public void LoadGameplayTestScene()
    {
        SceneManager.LoadScene(_GameplayTestSceneName);
    }

    public void LoadUITestScene()
    {
        SceneManager.LoadScene(_UITestSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
