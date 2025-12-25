using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrankensteinDeadScript : MonoBehaviour
{
    public int scoreValue = 100;

    private Rigidbody2D rb;

    private Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("RainbowCollider"))
        {
            Die();
            LevelMoveScript.instance.AddScore(scoreValue);
        }
    }

    private void Die()
    {
        rb.bodyType = RigidbodyType2D.Static;

        //rb.gravityScale = 0;

        animator.SetTrigger("isDead");

        Collider collider = gameObject.GetComponent<Collider>();

        //Destroy(gameObject.GetComponent<BoxCollider2D>());

        //Object.Destroy(this.gameObject);

    }
}
