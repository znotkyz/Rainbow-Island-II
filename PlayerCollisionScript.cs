using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollisionScript : MonoBehaviour
{
    private Rigidbody2D rb;

    private Animator animator;

    private LevelMoveScript levelMoveScript;

    private Vector3 respawnPoint;

    [SerializeField] private AudioSource deathSoundEffect;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        respawnPoint = transform.position;


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "Enemy")
        {
            HealthManagerScript.health--;
            if (HealthManagerScript.health <=2)
            {
                Die();
                //GameOverDelay();

            }
            if (HealthManagerScript.health <=1)
            {
                Die();
                //GameOverDelay();
            }
            if (HealthManagerScript.health <0)
            {
                Die();
                //GameOverDelay();
            }

            //GameOverDelay();

            //PlayerManagerScirpt.isGameOver = true;

            //gameObject.SetActive(false);
        }
    }
    private void Die()
    {
        deathSoundEffect.Play();

        rb.gravityScale = 0;

        Destroy(gameObject.GetComponent<BoxCollider2D>());

        Collider2D collider2d = gameObject.GetComponent<Collider2D>();

        rb.bodyType = RigidbodyType2D.Static;

        animator.SetTrigger("isDead");

        //GameOverDelay();

        //Collider collider = gameObject.GetComponent<Collider>();

        //MainPlayerMovingScript = 0;

        //rb.gravityScale = 0;

        //rb.bodyType = RigidbodyType2D.Static;

        //animator.SetTrigger("isDead");

        //MainPlayerMovingScript.speed = 0;

        //Destroy(gameObject.GetComponent<BoxCollider2D>());

    }

    /*private IEnumerator GameOverDelay()
    {
        yield return new WaitForSeconds(3);

        PlayerManagerScirpt.isGameOver = true;
        gameObject.SetActive(false);
    }*/
}
