using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerManagerScript : MonoBehaviour
{
    //public static bool isGameOver;

    //public GameObject gameOverScreen;

    public GameObject gameOverUI;

    public GameObject roundOneUI;

    private void Awake()
    {
        //isGameOver = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        /*if (isGameOver)
        {
            gameOverScreen.SetActive(true);
        }*/
    }

    /*public void ReplayLevel()
    {
        SceneManager.LoadScene("M1R1");

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        if (HealthManagerScript.health == 2)
        {
            HealthManagerScript.health = 2;
            LevelMoveScript.score = 0;
            LevelMoveScript.scoreText.text = "0";
        }
        if (HealthManagerScript.health == 1)
        {
            HealthManagerScript.health = 1;
            LevelMoveScript.score = 0;
            LevelMoveScript.scoreText.text = "0";
        }
        if (HealthManagerScript.health == 0)
        {
            HealthManagerScript.health = 3;
            LevelMoveScript.score = 0;
            LevelMoveScript.scoreText.text = "0";
            LevelMoveScript.hiScoreCount = 0;
            LevelMoveScript.instance.hiScoreText.text = "0";
            //LevelMoveScript. = 0;
        }
    }*/

    public void gameOver()
    {
        gameOverUI.SetActive(true);
    }

    public void roundOne()
    {
        roundOneUI.SetActive(true);
    }

    public void ReplayLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        HealthManagerScript.health = 3;
        LevelMoveScript.score = 0;
        LevelMoveScript.scoreText.text = "0";
        LevelMoveScript.hiScoreCount = 0;
        LevelMoveScript.instance.hiScoreText.text = "0";
    }

    public void RoundOneLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        //HealthManagerScript.health = 2;
        LevelMoveScript.score = 0;
        LevelMoveScript.scoreText.text = "0";
    }
}
