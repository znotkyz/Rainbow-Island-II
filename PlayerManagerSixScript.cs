using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerManagerSixScript : MonoBehaviour
{
    public GameObject gameOverUI;

    public GameObject roundSixUI;

    //public static Vector2 lastCheckPointPos = new Vector2(-4.6f, 0);

    private ShowPickupScript showPickupScript;

    private void Awake()
    {
        //GameObject.FindGameObjectWithTag("Player").transform.position = lastCheckPointPos;
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void gameOver()
    {
        gameOverUI.SetActive(true);
    }

    public void roundSix()
    {
        roundSixUI.SetActive(true);
    }

    public void ReplayLevel()
    {
        SceneManager.LoadScene("M1R1");
        HealthManagerScript.health = 3;
        LevelMoveScript.score = 0;
        LevelMoveScript.scoreText.text = "0";
        LevelMoveScript.hiScoreCount = 0;
        LevelMoveScript.instance.hiScoreText.text = "0";
    }

    public void RoundSixLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        //HealthManagerScript.health = 2;
        LevelMoveScript.score = 0;
        LevelMoveScript.scoreText.text = "0";
    }
}
