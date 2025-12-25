using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime1Script : MonoBehaviour
{
    public GameObject leftCheck;

    public GameObject rightCheck;

    private Rigidbody2D rb;

    private Animator animator;

    private Transform currentPoint;

    public float speed;

    // point A = leftCheck, point B = rightCheck

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        currentPoint = rightCheck.transform;

        animator.SetBool("isRunning", true);
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 point = currentPoint.position - transform.position;

        if (currentPoint == rightCheck.transform)
        {
            rb.velocity = new Vector2 (speed, 0);
        }
        else
        {
            rb.velocity = new Vector2 (-speed, 0);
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
}
