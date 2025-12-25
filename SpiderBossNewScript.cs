using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpiderBossNewScript : MonoBehaviour
{
    public GameObject GoalInObject;

    public GameObject LoadNextLevelObject;

    public int scoreValue = 100;

    private Rigidbody2D rb;

    public Animator animator;

    [SerializeField]
    Transform[] waypoints;

    [SerializeField]
    float moveSpeed = 2f;

    int waypointIndex = 0;

    public SpiderBossHealthBarBehaviourScript HealthBar;

    public float Hitpoints;

    public float MaxHitpoints = 5;

    void Start()
    {
        GoalInObject.SetActive(false);
        LoadNextLevelObject.SetActive(false);

        Hitpoints = MaxHitpoints;
        HealthBar.SetHealth(Hitpoints, MaxHitpoints);

        rb = GetComponent<Rigidbody2D>();

        transform.position = waypoints[waypointIndex].transform.position;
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
            rb.gravityScale = 1f;
            moveSpeed = 0f;
            Object.Destroy(gameObject, 1.0f);
            LevelMoveScript.instance.AddScore(scoreValue);
            //Invoke("MyFunction", 2);
            //NextScene();
        }
    }

    void Update()
    {
        Move();
    }

    void Move()
    {
        transform.position = Vector3.MoveTowards(transform.position,
                                                waypoints[waypointIndex].transform.position,
                                                moveSpeed * Time.deltaTime);

        if (transform.position == waypoints[waypointIndex].transform.position)
        {
            waypointIndex += 1;
        }

        if (waypointIndex == waypoints.Length)
            waypointIndex = 0;
    }

    /*public void Die()
    {
        animator.SetTrigger("isDead");
        moveSpeed = 0f;
        Object.Destroy(gameObject, 0.4f);
    }*/
}
