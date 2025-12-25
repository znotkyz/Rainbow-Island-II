using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class MainPlayerMovementScript : MonoBehaviour
{
    Rigidbody2D rb;

    Animator animator;

    float dirX, moveSpeed = 5f;

    //int healthPoints = 3;

    bool isDead;

    bool facingRight = true;

    Vector3 localScale;

    //Vector2 startpos;

    //SpriteRenderer spriteRenderer;

    //private LevelMoveScript levelMoveScript;

    private void Awake()
    {
        //spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        localScale = transform.localScale;

        //startpos = transform.position;

        //levelMoveScript = FindObjectOfType<LevelMoveScript>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetButtonDown("Jump") && !isDead && rb.velocity.y == 0)
            rb.AddForce(Vector2.up * 600f);

        SetAnimationState();

        if (!isDead)
            dirX = Input.GetAxisRaw("Horizontal") * moveSpeed;
    }

    void LateUpdate()
    {
        CheckWhereToFace();
    }

    void SetAnimationState()
    {
        if (dirX == 0)
        {
            animator.SetBool("isRunning", false);
        }

        if (rb.velocity.y == 0)
        {
            animator.SetBool("isJumping", false) ;
            animator.SetBool("isFalling", false);
        }

        if (Mathf.Abs(dirX) == 5 && rb.velocity.y == 0)
            animator.SetBool("isRunning", true);

        if (rb.velocity.y > 0)
            animator.SetBool("isJumping", true);

        if (rb.velocity.y < 0)
        {
            animator.SetBool("isJumping", false);
            animator.SetBool("isFalling", true);
        }
    }

    void CheckWhereToFace()
    {
        if (dirX > 0)
            facingRight = true;
        else if (dirX < 0)
            facingRight = false;

        if (((facingRight) && (localScale.x < 0)) || ((!facingRight) && (localScale.x > 0)))
            localScale.x *= -1;

        transform.localScale = localScale;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.Equals("Enemy"))
        {
            dirX = 0;
            isDead = true;
            animator.SetTrigger("isDead");
            //Die();
        }
    }
    /*void Die()
    {
        StartCoroutine(Respawn(0.5f));
    }*/

    /*IEnumerator Respawn(float duration)
    {
        // spriteRenderer.enabled = false;
        yield return new WaitForSeconds(duration);
        transform.position = startpos;
        LevelMoveScript.score = 0;
        LevelMoveScript.scoreText.text = "0";
        //spriteRenderer.enabled = true;
    }*/
}
