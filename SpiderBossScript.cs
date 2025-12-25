using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SpiderBossScript : MonoBehaviour
{
    public float speed;

    public GameObject player;

    public float Hitpoints;

    public float MaxHitpoints = 5;

    public SpiderBossHealthBarBehaviourScript Healthbar;

    private Animator animator;

    public bool chase = false;

    //float DelayTime = 2f;

    void Start()
    {
        Hitpoints = MaxHitpoints;
        Healthbar.SetHealth(Hitpoints, MaxHitpoints);
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null)
            return;
        Chase();

        /*if (Hitpoints <= 0)
        {
            Invoke("MyFunction", 5);
        }*/
    }

    public void TakeHit (float damage)
    {
        Hitpoints -= damage;

        Healthbar.SetHealth(Hitpoints, MaxHitpoints);

        if (Hitpoints <= 0)
        {
            animator.SetTrigger("isDead");
            Destroy(gameObject.GetComponent<BoxCollider2D>());
            Object.Destroy(gameObject, 1.0f);
            //Invoke("MyFunction", 2);
            //NextScene();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("RainbowCollider"))
        {
            animator.SetBool("isJump", true);
            //Chase();
            TakeHit(1);
        }

        /*var enemy = collision.collider.GetComponent<SpiderBossScript>();

        if (enemy)
        {
            enemy.TakeHit(1);
        }*/
    }

    /*void MyFunction()
    {
        SceneManager.LoadScene("M2R5");
    }*/

    /*public IEnumerator NextScene()
    {
        yield return new WaitForSeconds(5);
        SceneManager.LoadScene("M2R5");
    }*/

    private void Chase()
    {
        //animator.SetBool("isFlying", true);
        //chase = true;
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
    }
}
