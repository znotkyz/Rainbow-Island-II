using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyObjectScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("RainbowCollider"))
        {
            //Die();
            //LevelMoveScript.instance.AddScore(scoreValue);
            Object.Destroy(this.gameObject);
            //speed = 0;
            //LevelMoveScript.instance.AddScore(scoreValue);
        }
    }

    private void Die()
    {
        //rb.bodyType = RigidbodyType2D.Static;

        //animator.SetTrigger("isDead");
        //rb.bodyType = RigidbodyType2D.Static;

        //animator.SetTrigger("isDead");

        //Collider collider = gameObject.GetComponent<Collider>();

        //Destroy(gameObject.GetComponent<BoxCollider2D>());

        //Object.Destroy(this.gameObject);

    }
}
