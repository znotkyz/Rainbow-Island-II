using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackingScript : MonoBehaviour
{
    [SerializeField] private float attackCooldown;

    [SerializeField] private Transform rainbowPoint;

    [SerializeField] private GameObject[] rainbows;

    private Animator animator;

    private MainPlayerMovingScript mainPlayerMovement;

    private float cooldownTimer = Mathf.Infinity;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        mainPlayerMovement = GetComponent<MainPlayerMovingScript>();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKey(KeyCode.E) && cooldownTimer > attackCooldown && mainPlayerMovement.canAttack())
            Attack();


        cooldownTimer += Time.deltaTime;
    }

    private void Attack()
    {
        animator.SetTrigger("attack");

        cooldownTimer = 0;

        rainbows[FindRainbow()].transform.position = rainbowPoint.position;
        rainbows[FindRainbow()].GetComponent<ProjectileScript>().SetDirection(Mathf.Sign(transform.localScale.x));
    }

    private int FindRainbow()
    {
        for (int i = 0; i < rainbows.Length; i++)
        {
            if (!rainbows[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
}
