using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public GameObject instructionsPanel;
    public GameObject optionsPanel;

    public void StartGame() => SceneManager.LoadScene("Gameplay");

    public void ToggleInstructions()
    {
        if (instructionsPanel != null)
            instructionsPanel.SetActive(!instructionsPanel.activeSelf);
    }

    public void ToggleOptions()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(!optionsPanel.activeSelf);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
