using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Birdy : MonoBehaviour
{
    public float velocity = 3f;
    public bool isDead;
    public Rigidbody2D rb2D;
    public GameManager managerGame;
    public GameObject GameOverScreen;
    void Update()
    {
        if(isDead){
            return;
        }
        
        if (Input.GetMouseButtonDown(0)|| Input.GetKeyDown("space")){
            rb2D.linearVelocity = Vector2.up * velocity;
        }
    }
    void OnTriggerEnter2D(Collider2D collision){
        if(collision.gameObject.name == "scorepass"){
            managerGame.UpdateScore();
        }
    }

    IEnumerator DeathSequence(){
        isDead = true;                    // Stop inputs
        GameOverScreen.SetActive(true);   // Show game over immediately
        yield return new WaitForSeconds(5f); // Wait 5 seconds
        Time.timeScale = 0;               // Freeze game
    }

    void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.tag == "DeathZone"){
            StartCoroutine(DeathSequence());
        }
    }
}

