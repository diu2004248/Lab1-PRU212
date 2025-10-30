using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public Text scoreText;
    private int score;

    void Start() => UpdateText();

    public void AddScore(int amount)
    {
        score += amount;
        UpdateText();
    }

    void UpdateText()
    {
        if (scoreText)
            scoreText.text = "Score: " + score;
    }

    public void EndGame()
    {
        PlayerPrefs.SetInt("FinalScore", score);
        SceneManager.LoadScene("EndGame");
    }
}
