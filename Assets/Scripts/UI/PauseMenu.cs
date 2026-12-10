using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private string _MainMenuSceneName;
    public GameObject pauseMenuContainer;
    public GameObject gameplayUIContainer;
    [SerializeField] private InputActionReference _pauseToggleAction;

    private void Update()
    {
        if (_pauseToggleAction != null && _pauseToggleAction.action.triggered)
        {
            if (pauseMenuContainer.activeSelf)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void ResumeGame()
    {
        Cursor.lockState = CursorLockMode.Locked;
        pauseMenuContainer.SetActive(false);
        gameplayUIContainer.SetActive(true);
        Time.timeScale = 1f; // Resume the game
    }

    public void PauseGame()
    {
        Cursor.lockState = CursorLockMode.Confined;
        pauseMenuContainer.SetActive(true);
        gameplayUIContainer.SetActive(false);
        Time.timeScale = 0f; // Pause the game
    }

    public void LoadMainMenuScene()
    {
        Time.timeScale = 1f; // Ensure time scale is reset before loading the main menu
        SceneManager.LoadScene(_MainMenuSceneName);
    }
}
