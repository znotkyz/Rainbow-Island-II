using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainPlayerMovingScript : MonoBehaviour
{
    //public MainPlayerMovingScript instance;

    [SerializeField] private float speed;

    [SerializeField] private float jumpPower;


    [SerializeField] private LayerMask groundLayer;

    //[SerializeField] private LayerMask rainbowgroundLayer;

    private Rigidbody2D rb;

    private Animator animator;

    private BoxCollider2D boxCollider;

    public GameObject RainbowCollider;

    public ProjectileBehaviourScript ProjectilePrefab;

    public Transform LaunchOffset;

    private float horizontalInput;

    [SerializeField] private AudioSource jumpSoundEffect;

    //private bool grounded;

    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        boxCollider = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");

        rb.velocity = new Vector2(Input.GetAxis("Horizontal") * speed, rb.velocity.y);

        // Flip player when moving left - right
        if (horizontalInput > 0.01f)
            transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-1.2f, 1.2f, 1.2f);

        /*if (Input.GetKey(KeyCode.Space))
        {
            isGrounded();
            isRainbowGrounded();
            Jump();
        }*/

        if (Input.GetKey(KeyCode.Space) && isGrounded())
        {
            jumpSoundEffect.Play();

            Jump();
        }
        //Jump();

        /*if (Input.GetKey(KeyCode.Space) && isRainbowGrounded())
            Jump();*/

        /*if (Input.GetKey(KeyCode.Q))
        {
            Instantiate(ProjectilePrefab, LaunchOffset.position, transform.rotation);
        }*/

        /*if (isGrounded())
        {
            if (Input.GetKey(KeyCode.LeftControl))
            {
                animator.SetBool("isAttacking", true);
            }
        }*/

        /*if (Input.GetKey(KeyCode.B))
        {
            if (RainbowCollider.activeInHierarchy == false)
                {
                    RainbowCollider.SetActive(true);
                }
        }*/

        /*if (horizontalInput != 0)
        {
            animator.SetBool("isAttacking", false);
        }*/

        // Set animation parameters
        animator.SetBool("run", horizontalInput != 0);

        animator.SetBool("grounded", isGrounded());

        //animator.SetBool("grounded", isRainbowGrounded());
    }

    private void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpPower);

        animator.SetTrigger("jump");

        //animator.SetBool("isAttacking", false);
       

        //animator.SetTrigger("jump");

        //grounded = false;
    }

    public void startRunning()
    {
        if (RainbowCollider.activeInHierarchy == false)
        {
            RainbowCollider.SetActive(true);
        }
    }

    public void endAttack()
    {
        animator.SetBool("isAttacking", false); 
       
        /*else
        {
            RainbowCollider.SetActive(true);
        }*/
    }

    /*private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "ground")
            grounded = true;
    }*/

    private bool isGrounded()
    {
        RaycastHit2D raycaseHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);

        return raycaseHit.collider != null;
    }

    /*private bool isRainbowGrounded()
    {
        RaycastHit2D raycaseHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, rainbowgroundLayer);

        return raycaseHit.collider != null;
    }*/

    public bool canAttack()
    {
        return horizontalInput == 0 && isGrounded();
    }


    /*public bool canAttack1()
    {
        return horizontalInput == 0 && isRainbowGrounded();
    }*/


}
