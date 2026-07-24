using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{ 
   public int score;
   public Text ScoreText;
   public Text ScoreNum;
   public GameObject GameOverScreen;
   public ScoreCounter scoreCounter;
   public Birdy birdy;
   
       void Start()
    {
         Time.timeScale = 1;

    }

    // Update is called once per frame
    public void UpdateScore(){
       score++; 
       ScoreText.text = score.ToString();
       scoreCounter.ScoreUpdate();
    }
   

    public void RestartGame(){
      SceneManager.LoadScene(0);
      GameOverScreen.SetActive(false);
      birdy.isDead = false;
    }
}
