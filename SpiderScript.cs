using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
public class SpiderScript : MonoBehaviour
{
    private Animator animator;

    //private Rigidbody2D rb;

    public int scoreValue = 100;

    // Start is called before the first frame update
    void Start()
    {
        //rb = GetComponent<Rigidbody2D>();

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
            Object.Destroy(gameObject, 0.4f);
            //speed = 0;
            //LevelMoveScript.instance.AddScore(scoreValue);
        }
    }

    private void Die()
    {
        //rb.bodyType = RigidbodyType2D.Static;

        animator.SetTrigger("isDead");
        //rb.bodyType = RigidbodyType2D.Static;

        //animator.SetTrigger("isDead");

        //Collider collider = gameObject.GetComponent<Collider>();

        //Destroy(gameObject.GetComponent<BoxCollider2D>());

        //Object.Destroy(this.gameObject);

    }
}
