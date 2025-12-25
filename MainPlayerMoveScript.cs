using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainPlayerMoveScript : MonoBehaviour
{
    private Rigidbody2D rb;

    private PolygonCollider2D polygoncollider;

    private SpriteRenderer sprite;

    private Animator animator;

    private float dirX = 0f;

    [SerializeField] private LayerMask jumpableGround;

    [SerializeField] private float moveSpeed = 7f;

    [SerializeField] private float jumpForce = 14f;

    private enum MovementState { idle, running, jumping, falling}

    //private MovementState state = MovementState.idle;

    bool isFacingRight = true;

    private LevelMoveScript levelMoveScript;

    // Start is called before the first frame update
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        polygoncollider = GetComponent<PolygonCollider2D>();

       //sprite = GetComponent<SpriteRenderer>();

        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    private void Update()
    {
        dirX = Input.GetAxisRaw("Horizontal");
        
        rb.velocity = new Vector2 (dirX * moveSpeed, rb.velocity.y);

        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        UpdateAnimationState();

        if (isFacingRight && dirX < 0 || !isFacingRight && dirX > 0)
            Flip();
    }

    private void UpdateAnimationState()
    {
        MovementState state;

        if (dirX > 0f)
        {
            state = MovementState.running;
            //animator.SetBool("running", true);
            //sprite.flipX = false;
        }
        else if (dirX < 0f)
        {
            state = MovementState.running;
        }
        else
        {
            state = MovementState.idle;
        }

        if (rb.velocity.y > .1f)
        {
            state = MovementState.jumping;
        }
        else if (rb.velocity.y < -.1f)
        {
            state = MovementState.falling;
        }

        animator.SetInteger("state", (int)state);
    }

    void Flip()
    {

        isFacingRight = !isFacingRight;

        transform.localScale = new Vector2(transform.localScale.x * -1f, transform.localScale.y);
    }

    private bool IsGrounded()
    {
        return Physics2D.BoxCast(polygoncollider.bounds.center, polygoncollider.bounds.size, 0f, Vector2.down, .1f, jumpableGround);
    }
}
