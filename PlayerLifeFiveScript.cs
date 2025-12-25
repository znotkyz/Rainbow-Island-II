using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLifeFiveScript : MonoBehaviour
{
    private Rigidbody2D rb;

    private Animator animator;

    private LevelMoveScript levelMoveScript;

    private Vector3 respawnPoint;

    [SerializeField] private AudioSource deathSoundEffect;

    //public static bool isGameOver;

    //public GameObject gameOverScreen;

    public bool isDead;

    public PlayerManagerFiveScript playerManagerFive;

    //[SerializeField] private AudioSource CollectSoundEffect;
    private void Awake()
    {
        //isGameOver = false;
    }

    // Start is called before the first frame update
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        respawnPoint = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        /*if (isGameOver)
        {
            gameOverScreen.SetActive(true);
        }*/
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            HealthManagerScript.health--;
            if (HealthManagerScript.health <= 2)
            {
                Die();

            }
            if (HealthManagerScript.health <= 1)
            {
                Die();

            }
            if (HealthManagerScript.health < 0)
            {
                Die();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "VampireBullet")
        {
            HealthManagerScript.health--;
            if (HealthManagerScript.health <= 2)
            {
                Die();

            }
            if (HealthManagerScript.health <= 1)
            {
                Die();

            }
            if (HealthManagerScript.health < 0)
            {
                Die();
            }
        }

        if (other.tag == "Enemy")
        {
            HealthManagerScript.health--;
            if (HealthManagerScript.health <= 2)
            {
                Die();

            }
            if (HealthManagerScript.health <= 1)
            {
                Die();

            }
            if (HealthManagerScript.health < 0)
            {
                Die();
            }
        }
    }



    private void Die()
    {
        deathSoundEffect.Play();

        rb.gravityScale = 0;

        Destroy(gameObject.GetComponent<BoxCollider2D>());

        Collider2D collider2d = gameObject.GetComponent<Collider2D>();

        rb.bodyType = RigidbodyType2D.Static;


        //Collider collider = gameObject.GetComponent<Collider>();

        //MainPlayerMovingScript = 0;

        //rb.gravityScale = 0;

        //rb.bodyType = RigidbodyType2D.Static;

        animator.SetTrigger("isDead");

        //MainPlayerMovingScript.speed = 0;

        //Destroy(gameObject.GetComponent<BoxCollider2D>());

    }

    public void RestartLevel()
    {
        //BackgroundSoundEffect.Play();

        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        if (HealthManagerScript.health == 2)
        {
            playerManagerFive.roundFive();
            //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            HealthManagerScript.health = 2;
            LevelMoveScript.score = 0;
            LevelMoveScript.scoreText.text = "0";
        }
        if (HealthManagerScript.health == 1)
        {
            playerManagerFive.roundFive();
            //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            HealthManagerScript.health = 1;
            LevelMoveScript.score =0;
            LevelMoveScript.scoreText.text = "0";
        }
        if (HealthManagerScript.health == 0 && !isDead)
        {
            isDead = true;
            playerManagerFive.gameOver();
            HealthManagerScript.health = 3;
            LevelMoveScript.score = 0;
            LevelMoveScript.scoreText.text = "0";
            LevelMoveScript.hiScoreCount = 0;
            LevelMoveScript.instance.hiScoreText.text = "0";
            //gameOverScreen.SetActive(true);
            //gameObject.SetActive(false);
            //SceneManager.LoadScene("M1R1");
            /*HealthManagerScript.health =3;
            LevelMoveScript.score =0;
            LevelMoveScript.scoreText.text = "0";
            LevelMoveScript.hiScoreCount = 0;
            LevelMoveScript.instance.hiScoreText.text = "0";*/
            //LevelMoveScript. = 0;
        }
        //LevelMoveScript.score = 0;
        //LevelMoveScript.scoreText.text = "0";
        //MainPlayerMovingScript.speed = 
    }
}
