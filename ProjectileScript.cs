using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    //[SerializeField] private float speed;

    private float direction;

    private bool hit;

    private float lifetime;

    //private Animator animator;

    private PolygonCollider2D polygonCollider;

    private void Awake()
    {
        //animator = GetComponent<Animator>();

        polygonCollider = GetComponent<PolygonCollider2D>();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    private void Update()
    {
        //if (hit) return;

        lifetime += Time.deltaTime;
        if (lifetime > 6) gameObject.SetActive(false);

        //float movementSpeed = Time.deltaTime* direction;
    }

    public void SetDirection(float _direction)
    {
        lifetime = 0;

        direction = _direction;

        gameObject.SetActive(true);

        //hit = false;

        polygonCollider.enabled = true;

        float localScaleX = transform.localScale.x;
        if (Mathf.Sign(localScaleX) != _direction)
            localScaleX = -localScaleX;

        transform.localScale = new Vector3(localScaleX, transform.localScale.y, transform.localScale.z);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var enemy = collision.GetComponent<GhostBossScript>();
        if (enemy)
        {
            enemy.TakeHit(1);
        }

        var Ghostenemy = collision.GetComponent<GhostScript>();
        if (Ghostenemy)
        {
            Ghostenemy.Die();
            //Object.Destroy(gameObject, 1.0f);
        }

        var SpiderBossNewEnemy = collision.GetComponent<SpiderBossNewScript>();
        if (SpiderBossNewEnemy)
        {
            SpiderBossNewEnemy.TakeHit(1);
        }

        var SpiderNewEnemy = collision.GetComponent<SpiderNewScript>();
        if (SpiderNewEnemy)
        {
            SpiderNewEnemy.Die();
        }

        /*var enemy1 = collision.GetComponent<SpiderBossNewScript>();
        if (enemy1)
        {
            enemy1.TakeHit(1);
        }*/
    }
}
