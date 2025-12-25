using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostScript : MonoBehaviour
{
    public int scoreValue = 100;

    //private float dirX;

    private Rigidbody2D rb;

    //private bool facingRight = true;

    private Vector3 localScale;

    public Animator animator;

    [SerializeField]
    Transform[] waypoints;

    [SerializeField]
    float moveSpeed = 2f;

    int waypointIndex = 0;

    void Start()
    {
        localScale = transform.localScale;

        rb = GetComponent<Rigidbody2D>();

        //dirX = -1f;

        transform.position = waypoints[waypointIndex].transform.position;
    }

    void Update()
    {
        Move();
    }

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
        if (collision.GetComponent<GhostWallScript>())
        {
            flip();
            //dirX *= -1f;
        }

        /*if (collision.tag == "RainbowCollider")
        {

        }*/
    }

    private void flip()
    {
        Vector3 localScale = transform.localScale;

        localScale.x *= -1;

        transform.localScale = localScale;
    }

    public void Die()
    {
        animator.SetTrigger("isDead");
        LevelMoveScript.instance.AddScore(scoreValue);
        moveSpeed = 0f;
        Object.Destroy(gameObject, 1.0f);
    }
}
