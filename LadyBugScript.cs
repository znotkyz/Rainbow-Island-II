using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LadyBugScript : MonoBehaviour
{
    public float speed;

    private GameObject player;

    private Animator animator;

    public int scoreValue = 100;

    public bool chase = false;

    // Start is called before the first frame update
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
            return;
        /*if (chase == true)
            Chase();*/
        Chase();
        Flip();
    }

    private void Chase()
    {
        //animator.SetBool("isFlying", true);
        //chase = true;
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
    }

    private void Flip()
    {
        if (transform.position.x > player.transform.position.x)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("RainbowCollider"))
        {
            Die();
            speed = 0;
            LevelMoveScript.instance.AddScore(scoreValue);
        }
    }

    private void Die()
    {
        animator.SetTrigger("isDead");

        //rb.bodyType = RigidbodyType2D.Static;

        //animator.SetTrigger("isDead");

        //Collider collider = gameObject.GetComponent<Collider>();

        Destroy(gameObject.GetComponent<BoxCollider2D>());

        //Object.Destroy(this.gameObject);

    }
}
