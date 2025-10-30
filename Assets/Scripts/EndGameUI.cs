using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndGameUI : MonoBehaviour
{
    public TMP_Text finalScoreText;

    public void Start()
    {
        int score = PlayerPrefs.GetInt("FinalScore", 0);
        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + score;
    }
    public void PlayAgain()
    {
        SceneManager.LoadScene("Gameplay"); 
    }
    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu"); 
    }
    public void QuitGame()
    {
        Application.Quit(); 
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; 
#endif
    }
}
