using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackScript : MonoBehaviour
{
    private float timeBtwAttack;

    public float startTimeBtwAttack;

    public Animator animator;

    //public Transform attackPos;

    //public LayerMask whatIsEnemies;

    //public float attackRange;

    //public int damage;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timeBtwAttack <= 0)
        {
            // then you can attack
            
            if (Input.GetKey(KeyCode.Z))
            {
                animator.SetTrigger("isAttack");
                //animator.SetTrigger("isRainbow");

                /*Collider2D[] enemiesToDamage = Physics2D.OverlapCircleAll(attackPos.position, attackRange, whatIsEnemies);
                for (int i = 0; i < enemiesToDamage.Length; i++)
                {
                    enemiesToDamage[i].GetComponent<SlimeSkyScript>().TakeDamage(damage);
                }*/
            }

            timeBtwAttack = startTimeBtwAttack;
        }
        else
        {
            timeBtwAttack -= Time.deltaTime;
        }
    }
}
