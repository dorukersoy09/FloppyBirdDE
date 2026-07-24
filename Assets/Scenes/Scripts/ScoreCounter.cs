using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ScoreCounter : MonoBehaviour
{
    private int highScore;
    public int currentScore;
    public GameManager gameManager;
    public Birdy Kus;
    public Text HighScoreNum;
    public Text ScoreNum;
    public void ScoreUpdate(){
        
        currentScore = gameManager.score;
        ScoreNum.text = currentScore.ToString();

        if(gameManager.score > highScore){
            highScore = gameManager.score;
            HighScoreNum.text = highScore.ToString();
            ScoreNum.text = currentScore.ToString();
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }
    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        HighScoreNum.text = highScore.ToString();
    }
    public void StartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(1);
    }
}
