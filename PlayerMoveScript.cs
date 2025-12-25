using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; 

public class PlayerMoveScript : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;

    private PlayerControls input = null;

    private Rigidbody2D rb = null;

    private Vector2 moveVector = Vector2.zero;

    private Animator animator = null;

    private void Awake()
    {
        input = new PlayerControls();

        rb = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        input.Enable();

        input.Land.Move.performed += MovePerformed;

        input.Land.Move.canceled += MoveCancelled;
    }

    private void OnDisable()
    {
        input.Disable();

        input.Land.Move.performed -= MovePerformed;

        input.Land.Move.canceled -= MoveCancelled;

    }

    private void FixedUpdate()
    {
        rb.velocity = moveVector * moveSpeed;
    }

    private void MovePerformed(InputAction.CallbackContext callbackContext)
    {
        moveVector = callbackContext.ReadValue<Vector2>();

        if (moveVector.x > 0)
        {
            transform.localScale = Vector3.one;
        }
        else
        {
            transform.localScale = new Vector3(-1.2f, 1.2f, 1.2f);
        }

        animator.SetBool("isRunning", true);
    }

    private void MoveCancelled(InputAction.CallbackContext callbackContext)
    {
        moveVector = Vector2.zero;

        animator.SetBool("isRunning", false);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
