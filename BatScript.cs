using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatScript : MonoBehaviour
{
    public int scoreValue = 100;

    public GameObject leftCheck;

    public GameObject rightCheck;

    private Rigidbody2D rb;

    public Animator animator;

    private Transform currentPoint;

    public float speed;

    public float fireRate = 1f;

    private float nextFireTime;

    public GameObject bullet;

    public GameObject bulletParent;

    public GameObject[] itemDrops;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //animator = GetComponent<Animator>();

        currentPoint = rightCheck.transform;

        animator.SetBool("isRunning", true);
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 point = currentPoint.position - transform.position;

        if (currentPoint == rightCheck.transform)
        {
            rb.velocity = new Vector2(speed, 0);
        }
        else
        {
            rb.velocity = new Vector2(-speed, 0);
        }

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == rightCheck.transform)
        {
            flip();
            currentPoint = leftCheck.transform;
        }

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == leftCheck.transform)
        {
            flip();
            currentPoint = rightCheck.transform;
        }

        if (nextFireTime < Time.time)
        {
            Instantiate(bullet, bulletParent.transform.position, Quaternion.identity);

            nextFireTime = Time.time + fireRate;
        }
    }

    private void OnDrawGizmosSelected()
    {
        //Gizmos.color = Color.green;

        //Gizmos.DrawWireSphere(transform.position, lineOfSite);
    }

    private void flip()
    {
        Vector3 localScale = transform.localScale;

        localScale.x *= -1;

        transform.localScale = localScale;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(leftCheck.transform.position, 0.5f);

        Gizmos.DrawWireSphere(rightCheck.transform.position, 0.5f);

        Gizmos.DrawLine(leftCheck.transform.position, rightCheck.transform.position);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("RainbowCollider"))
        {
            Die();
            Object.Destroy(gameObject, 1.2f);
            //Destroy(bullet);
            LevelMoveScript.instance.AddScore(scoreValue);
        }
    }

    private void Die()
    {
        rb.bodyType = RigidbodyType2D.Static;

        animator.SetTrigger("isDead");

        //Destroy(this.gameObject);

        //Collider2D collider = gameObject.GetComponent<Collider2D>();

        Destroy(gameObject.GetComponent<BoxCollider2D>());

        ItemDrop();

        //Object.Destroy(this.gameObject);

    }

    private void ItemDrop()
    {
        for (int i = 0; i < itemDrops.Length; i++)
        {
            Instantiate(itemDrops[i], transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        }
    }
}
