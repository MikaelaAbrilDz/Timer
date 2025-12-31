using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float movementSpeed;
    [SerializeField] float jumpForce;
    [SerializeField] [Range(0, 1)] float stopDamping;
    [SerializeField] float initialImpulse;
    [SerializeField] [Range(0, 1)] float minMovement;
    [SerializeField] float maxMovement;

    LayerMask groundLayer = 1 << 3;

    Rigidbody2D rb;
    Animator anim;
    float movementInput;
    bool isGrounded;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        CheckGround();
        CheckMovementForAnim();
    }
    void FixedUpdate()
    {
        Move();
        StopWhenMovementBelowMin();
        CapWhenMovementOverMax();
    }

    private void StopWhenMovementBelowMin()
    {
        if (Mathf.Abs(rb.linearVelocityX) < minMovement) rb.linearVelocityX = 0f;
    }
    private void CapWhenMovementOverMax()
    {
        if (Mathf.Abs(rb.linearVelocityX) > maxMovement) rb.linearVelocityX = (rb.linearVelocityX / Mathf.Abs(rb.linearVelocityX)) * maxMovement;
    }
    private void Move()
    {
        rb.AddForce(new Vector2(movementInput * movementSpeed, 0));
    }
    private void CheckGround()
    {
        if (Physics2D.Raycast(transform.position, Vector2.down, 0.05f, groundLayer))
        {
            isGrounded = true;
        }
        else if (isGrounded)
        {
            StartCoroutine(ReCheckGround());
        }

        anim.SetBool("isOnAir", !isGrounded);
    }
    IEnumerator ReCheckGround()
    {
        yield return new WaitForSeconds(0.1f);
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, 0.05f, groundLayer);
    }
    private void CheckMovementForAnim()
    {
        anim.SetBool("isMoving", Mathf.Abs(movementInput) > 0);

        if (movementInput < 0) transform.localScale = new Vector3(-1, 1, 1);
        if (movementInput > 0) transform.localScale = new Vector3(1, 1, 1);
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<float>();

        if (context.started)
        {
            rb.linearVelocityX = movementInput * Mathf.Abs(movementInput) * initialImpulse;
        }
        if (context.canceled)
        {
            rb.linearVelocityX *= stopDamping;
        }
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rb.linearVelocityY = 0;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            anim.SetTrigger("jumped");
        }
    }
}
