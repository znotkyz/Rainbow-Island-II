using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GhostBossScript : MonoBehaviour
{
    public GameObject GoalInObject;

    public GameObject LoadNextLevelObject;

    public int scoreValue = 100;

    //private float dirX;

    private Rigidbody2D rb;

    //private bool facingRight = true;

    private Vector3 localScale;

    [SerializeField]
    Transform[] waypoints;

    [SerializeField]
    float moveSpeed = 2f;

    int waypointIndex = 0;


    public Animator animator;

    public GhostBossHealthBarScript HealthBar;

    public float Hitpoints;

    public float MaxHitpoints = 5;

    void Start()
    {
        Hitpoints = MaxHitpoints;
        HealthBar.SetHealth(Hitpoints, MaxHitpoints);

        GoalInObject.SetActive(false);
        LoadNextLevelObject.SetActive(false);

        //localScale = transform.localScale;

        rb = GetComponent<Rigidbody2D>();

        //dirX = -1f;

        transform.position = waypoints[waypointIndex].transform.position;
    }

    void Update()
    {
        Move();
    }

    public void TakeHit(float damage)
    {
        Hitpoints -= damage;

        HealthBar.SetHealth(Hitpoints, MaxHitpoints);

        if (Hitpoints <= 0)
        {
            animator.SetTrigger("isDead");
            GoalInObject.SetActive(true);
            LoadNextLevelObject.SetActive(true);
            Destroy(gameObject.GetComponent<BoxCollider2D>());
            moveSpeed = 0f;
            Object.Destroy(gameObject, 1.0f);
            LevelMoveScript.instance.AddScore(scoreValue);
            //Invoke("MyFunction", 2);
            //NextScene();
        }
    }

    /*private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("RainbowCollider"))
        {
            //animator.SetBool("isJump", true);
            //Chase();
            TakeHit(1);
        }

        /*var enemy = collision.collider.GetComponent<SpiderBossScript>();

        if (enemy)
        {
            enemy.TakeHit(1);
        }
    }*/

    void Move()
    {
        transform.position = Vector2.MoveTowards(transform.position,
                                                waypoints[waypointIndex].transform.position,
                                                moveSpeed * Time.deltaTime);

        if (transform.position == waypoints[waypointIndex].transform.position)
        {
            waypointIndex += 1;
        }

        if (waypointIndex == waypoints.Length)
            waypointIndex = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        /*if (collision.tag == "RainbowCollider")
        {
            TakeHit(1);
        }*/

        if (collision.GetComponent<GhostWallScript>())
        {
            flip();
        }

        /*if (collision.tag == "GhostWall")
        {
            flip();
        }*/
    }

    private void flip()
    {
        Vector3 localScale = transform.localScale;

        localScale.x *= -1f;

        transform.localScale = localScale;
    }
}
