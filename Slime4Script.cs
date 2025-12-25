using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime4Script : MonoBehaviour
{
    //public GameObject Slime4leftCheck;

    //public GameObject Slime4leftCheck1;

    //public GameObject Slime4leftCheck2;

    //public GameObject Slime4rightCheck;

    //public GameObject Slime4rightCheck1;

    //public GameObject Slime4rightCheck2;

    //private Rigidbody2D rb;

    //private Animator animator;

    //private Transform currentPoint;

    //public float speed;

    //public float rayDist;

    //public Transform groundDetect;

    private float dirX;

    private float moveSpeed;

    private Rigidbody2D rb;

    private bool facingRight = false;

    private Vector3 localScale;

    public int scoreValue = 100;

    // Start is called before the first frame update
    void Start()
    {
        localScale = transform.localScale;

        rb = GetComponent<Rigidbody2D>();

        dirX = -1f;

        moveSpeed = 5f;

        //animator = GetComponent<Animator>();

        //currentPoint = Slime4rightCheck.transform;

        //animator.SetBool("isRunning", true);
    }

    /*private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<WallScript>())
        {
            dirX *= -1f;
        }
    }*/

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("wall"))
        {
            dirX *= -1f;
        }

        if (collision.gameObject.CompareTag("RainbowCollider"))
        {
            Die();
            LevelMoveScript.instance.AddScore(scoreValue);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.velocity = new Vector2 (dirX * moveSpeed, rb.velocity.y);

        //transform.Translate(Vector2.right * speed * Time.deltaTime);
        //RaycastHit2D groundCheck = Physics2D.Raycast(groundDetect.position, Vector2.down, rayDist);

        /*Vector2 point = currentPoint.position - transform.position;

        if (currentPoint == Slime4rightCheck.transform)
        {
            rb.velocity = new Vector2(speed, 0);
        }
        else
        {
            rb.velocity = new Vector2(-speed, 0);
        }

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == Slime4rightCheck.transform)
        {
            currentPoint = Slime4leftCheck.transform;
        }

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == Slime4leftCheck.transform)
        {
            currentPoint = Slime4rightCheck1.transform;
        }

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == Slime4rightCheck1.transform)
        {
            currentPoint = Slime4leftCheck1.transform;
        }

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == Slime4leftCheck1.transform)
        {
            currentPoint = Slime4rightCheck2.transform;
        }

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == Slime4rightCheck2.transform)
        {
            currentPoint = Slime4leftCheck2.transform;
        }*/
    }

    void LateUpdate()
    {
        CheckWhereToFace();
    }

    private void CheckWhereToFace()
    {
        if (dirX > 0)
            facingRight = true;
        else if (dirX < 0)
            facingRight = false;

        if (((facingRight) && (localScale.x < 0)) || ((!facingRight) && (localScale.x > 0)))
            localScale.x *= -1;

        transform.localScale = localScale;
    }

    private void Die()
    {
        Destroy(gameObject);

        moveSpeed = 0;

        //rb.bodyType = RigidbodyType2D.Static;

        //animator.SetTrigger("isDead");

        //Collider collider = gameObject.GetComponent<Collider>();

        //Destroy(gameObject.GetComponent<BoxCollider2D>());

        //Object.Destroy(this.gameObject);

    }

    /*private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("wall"))
        {
            
        }
    }*/

    /*private void flip()
     {
         Vector3 localScale = transform.localScale;

         localScale.x *= -1;

         transform.localScale = localScale;
     }*/
}
