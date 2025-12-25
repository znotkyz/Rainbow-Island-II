using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatBulletScript : MonoBehaviour
{
    public float speed;

    //private SpriteRenderer sprite;

    Rigidbody2D bulletRB;

    // Start is called before the first frame update
    void Start()
    {
        //sprite = GetComponent<SpriteRenderer>();

        bulletRB = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "BatBulletDestroy")
        {
            Destroy(this.gameObject);
        }
    }

    /*private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("RainbowCollider"))
        {
            sprite.enabled = false;
            Destroy(gameObject.GetComponent<BoxCollider2D>());
            //Destroy(gameObject);
        }
    }*/
}
