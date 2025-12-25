using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreHandleScript : MonoBehaviour
{
    public GameObject highScore;

    private Text highScoreText;

    // Start is called before the first frame update
    void Start()
    {
        highScoreText = highScore.GetComponent<Text>();

        highScoreText.text = PlayerPrefs.GetString("HighScore");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
