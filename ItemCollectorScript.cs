using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemCollectorScript : MonoBehaviour
{
    public GameObject floatingParentPrefab;

    //public TextMesh floatingScore;

    //public TMP_Text floatingScoreText;

    //public GameObject floatingPointsPrefab;

    //public GameObject popUpPrefab;

    public int scoreValue = 400;

    //public TMP_Text floatingText;

    //public TMP_Text popUpText;

    //public TextMeshProUGUI MyScoreText;

    //private int ScoreNum;

    //private int oranges = 400;

    //[SerializeField] private TextMeshProUGUI scoreText;

    [SerializeField] private AudioSource collectionSoundEffect;


    // Start is called before the first frame update
    private void Start()
    {
        //ScoreNum = 0;

        //MyScoreText.text = "" + ScoreNum;     
    }

    // Update is called once per frame
    void Update()
    {

    }

    /*private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Orange"))
        {
            //ScoreNum += 400;
            Destroy(collision.gameObject);
            //MyScoreText.text = "" + ScoreNum;
            Debug.Log("Orange + 400 points");
            //print("Orange + 400 points");
        }

        if (collision.gameObject.CompareTag("Lemon"))
        {
            //ScoreNum += 350;
            Destroy(collision.gameObject);
            //MyScoreText.text = "" + ScoreNum;
            Debug.Log("Lemon + 350 points");
            //print("Orange + 400 points");
        }
        
        if (collision.gameObject.CompareTag("FlowerWhite"))
        {
            //ScoreNum += 400;
            Destroy(collision.gameObject);
            //MyScoreText.text = "" + ScoreNum;
            Debug.Log("FlowerWhite + 400 points");
            //print("Orange + 400 points");
        }

        if (collision.gameObject.CompareTag("2LeafClover"))
        {
            //ScoreNum += 500;
            Destroy(collision.gameObject);
            //MyScoreText.text = "" + ScoreNum;
            Debug.Log("2LeafClover + 500 points");
            //print("Orange + 400 points");
        }
    }*/

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject scores = Instantiate(floatingParentPrefab, transform.position,Quaternion.identity) as GameObject;

        if (collision.tag == "Player")
        {
            collectionSoundEffect.Play();
            LevelMoveScript.instance.AddScore(scoreValue);
            Destroy(gameObject);
        }

        if (collision.CompareTag("Player"))
        {
            //floatingText.text = scoreValue.ToString();
            //floatingScoreText.text = scoreValue.ToString();
            Instantiate(floatingParentPrefab, transform.position, Quaternion.identity);
            scores.transform.GetChild(0).GetComponent<TextMesh>().text = scoreValue.ToString();
        }
    }
}
