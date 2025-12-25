using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using Unity.Loading;
public class LevelMoveScript : MonoBehaviour
{
    //public int sceneBuildIndex;

    public static LevelMoveScript instance;

    public static int score = 0;

    public GameObject hiScoreUI;

    public GameObject scoreUI;

    public static TextMeshProUGUI scoreText;

    public TextMeshProUGUI hiScoreText;

    public static int hiScoreCount;


    GameObject slots;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
            hiScoreUI = gameObject.GetComponent<GameObject>();
            scoreUI = gameObject.GetComponent<GameObject>();
            slots = GameObject.Find("Slot (1)").GetComponent<GameObject>();
            slots = GameObject.Find("Slot (2)").GetComponent<GameObject>();
            slots = GameObject.Find("Slot (3)").GetComponent<GameObject>();
            slots = GameObject.Find("Slot (4)").GetComponent<GameObject>();
            slots = GameObject.Find("Slot (5)").GetComponent<GameObject>();
            slots = GameObject.Find("Slot (6)").GetComponent<GameObject>();
            slots = GameObject.Find("Slot (7)").GetComponent<GameObject>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        PlayerPrefs.DeleteKey("HighScore");

        if (PlayerPrefs.HasKey("HighScore"))
        {
            hiScoreCount = PlayerPrefs.GetInt("HighScore");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (score > hiScoreCount)
        {
            hiScoreCount = score;
            PlayerPrefs.SetInt("HighScore", hiScoreCount);
        }

        //hiScoreText.text = "" + hiScoreCount;

        hiScoreText.text = "" + hiScoreCount;
    }

    public void AddScore(int amountToAdd)
    {
        /*if (score > hiScoreCount)
        {
            hiScoreCount = score;
            PlayerPrefs.SetInt("HighScore", hiScoreCount);
        }*/

        score += amountToAdd;
        //hiScoreCount += amountToAdd;
        //scoreText.text = score.ToString();
        scoreText.text = "" + score;
        //hiScoreText.text = " " + hiScoreCount;
    }

    /*private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger Enter");

        if (other.tag == "Player")
        {
            Debug.Log("Switching Scene to " + sceneBuildIndex);

            SceneManager.LoadScene(sceneBuildIndex, LoadSceneMode.Single);
        }
    }*/
}
