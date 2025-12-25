using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VampireScript : MonoBehaviour
{
    public int scoreValue = 100;

    private Rigidbody2D rb;

    public Animator animator;

    public float lineOfSite;

    //public float shootingRange;

    public float fireRate = 1f;

    private float nextFireTime;

    public GameObject bullet;

    public GameObject bulletParent;

    private Transform player;

    public GameObject[] itemDrops;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        float distanceFromPLayer = Vector2.Distance(player.position, transform.position);

        if (distanceFromPLayer <= lineOfSite && nextFireTime < Time.time)
        {
            Instantiate(bullet, bulletParent.transform.position, Quaternion.identity);

            nextFireTime = Time.time + fireRate;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("RainbowCollider"))
        {
            Die();
            Object.Destroy(gameObject, 0.8f);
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

    private void ItemDrop()
    {
        for (int i = 0; i < itemDrops.Length; i++)
        {
            Instantiate(itemDrops[i], transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(transform.position, lineOfSite);
    }
}
