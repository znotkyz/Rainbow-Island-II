using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Tilemaps;
using UnityEngine;

public class WizardBulletScript : MonoBehaviour
{
    //private WizardTestScript wizardtest;

    public float speed;

    //Rigidbody2D bulletRB;


    //public Rigidbody2D bullet;

    // Start is called before the first frame update
    void Start()
    {
        //bulletRB = GetComponent<Rigidbody2D>();

        //transform.Translate(Vector2.right * speed * Time.deltaTime);

        //Vector2 moveDir = (transform.position - transform.position).normalized * speed;

        //bulletRB.velocity = new Vector2(moveDir.x, moveDir.y);

        //wizardtest = GameObject.FindObjectOfType<WizardTestScript>();

        //Vector2 moveDir = (transform.position).normalized * speed;
    }

    // Update is called once per frame
    void Update()
    {
        //Rigidbody2D projectile = Instantiate(bullet, transform.position, transform.rotation, null);
        //projectile.GetComponent<Rigidbody2D>().velocity = transform.parent.right * 20;

        transform.Translate(Vector2.right* speed * Time.deltaTime);
    }
}
