using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CocoonScript : MonoBehaviour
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
            //Destroy(gameObject);
            //speed = 0;
            Die();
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
