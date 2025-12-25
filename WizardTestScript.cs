using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WizardTestScript : MonoBehaviour
{
    public int scoreValue = 100;

    //public GameObject leftCheck;

    //public GameObject rightCheck;

    private Rigidbody2D rb;

    public Animator animator;

    //private Transform currentPoint;

    //public float speed;

    //public float wizardBulletSpeed;

    public GameObject[] itemDrops;

    public GameObject bullet;

    public GameObject bulletParent;



    public float fireRate = 1f;
    private float nextFireTime;
    //public GameObject bulletParent;



    //private float shotCooldown;

    //public float startShotCooldown;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //animator = GetComponent<Animator>();

        //currentPoint = rightCheck.transform;

        //animator.SetBool("isRunning", true);

        //shotCooldown = startShotCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        if (nextFireTime < Time.time)
        {
            Instantiate(bullet, bulletParent.transform.position, Quaternion.identity);

            nextFireTime = Time.time + fireRate;
        }

        /*if (shotCooldown <= 0)
        {
            Instantiate(bullet, transform.position, transform.rotation);

            shotCooldown = startShotCooldown;
        }
        else
        {
            shotCooldown -= Time.deltaTime;
        }*/
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("RainbowCollider"))
        {
            Die();
            Object.Destroy(gameObject, 1f);
            LevelMoveScript.instance.AddScore(scoreValue);
        }
    }

    private void Die()
    {
        rb.bodyType = RigidbodyType2D.Static;

        animator.SetTrigger("isDead");

        Collider collider = gameObject.GetComponent<Collider>();

        Destroy(gameObject.GetComponent<BoxCollider2D>());

        ItemDrop();

        //Object.Destroy(this.gameObject);

    }

    public void flip()
    {
        Vector3 localScale = transform.localScale;

        localScale.x *= -1;

        transform.localScale = localScale;
    }

    /*private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(leftCheck.transform.position, 0.5f);

        Gizmos.DrawWireSphere(rightCheck.transform.position, 0.5f);

        Gizmos.DrawLine(leftCheck.transform.position, rightCheck.transform.position);

    }*/

    private void ItemDrop()
    {
        for (int i = 0; i < itemDrops.Length; i++)
        {
            Instantiate(itemDrops[i], transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        }
    }
}
