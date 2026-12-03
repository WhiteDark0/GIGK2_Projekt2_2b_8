using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string _UITestSceneName;

    public void LoadUITestScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(_UITestSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
