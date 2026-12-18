using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // movimiento y salto
    [SerializeField] float speed = 5f;
    [SerializeField] float jumpForce=7f;
    private Rigidbody2D rb;
    private float horizontalInput;

    // piso
    [SerializeField] LayerMask groundLayer;
    public bool isGrounded = false;
    // sistema de pared
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float wallCheckDistance = 0.6f;
    private bool isTouchingWall;
    private int wallSide;
    [SerializeField] private float wallJumpForceX = 8f;
    [SerializeField] private float wallJumpForceY = 10f;
    private float wallJumpTimer;
    [SerializeField] private float wallJumpControl = 0.15f;
    [SerializeField] private float wallJumpDeceleration = 20f;

    private float wallJumpMomentum;

    // sistema de dash
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;

    private bool isDashing;
    private bool canDash = true;
    private float dashTimer;
    private int facingDirection = 1;
    [SerializeField] private float dashCooldown = 0.5f;
    private float nextDashTime;
    private int dashDirection;
    private bool isDashRecovering;

    // doble salto
    private bool hasDoubleJump = false;
    private bool canDoubleJump;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        Collider2D col = GetComponent<Collider2D>();
        isGrounded = Physics2D.OverlapCircle(transform.position - transform.up * ((col.bounds.extents.y / transform.localScale.y - col.offset.y) * transform.localScale.y), 0.05f, groundLayer);

        if (isGrounded)
        {
            canDoubleJump = true;
            wallJumpMomentum = 0f;

            if (horizontalInput == 0)
            {
                rb.velocity = new Vector2(0f, rb.velocity.y);
            }
        }

        if (!isDashing)
        {
            if (Mathf.Abs(wallJumpMomentum) > 0.1f)
            {
                if (horizontalInput != 0 && Mathf.Sign(horizontalInput) == Mathf.Sign(wallJumpMomentum))
                {
                    // mantener impulso con dirección igual a la del impulso de wall jump
                    rb.velocity = new Vector2(Mathf.Sign(wallJumpMomentum) * Mathf.Min(Mathf.Abs(wallJumpMomentum), speed), rb.velocity.y);
                }
                else
                {
                    // ir en contra del impulso del walljump o no moverse horizontalmente
                    wallJumpMomentum = Mathf.MoveTowards(wallJumpMomentum, 0f, wallJumpDeceleration * Time.deltaTime);

                    rb.velocity = new Vector2(wallJumpMomentum + horizontalInput * wallJumpControl, rb.velocity.y);
                }
            }
            else
            {
                float targetSpeed = horizontalInput * speed;

                rb.velocity = new Vector2(Mathf.MoveTowards(rb.velocity.x, targetSpeed, wallJumpDeceleration * Time.deltaTime), rb.velocity.y);
            }
        }

        if (horizontalInput > 0)
        {
            facingDirection = 1;
        }
        else if (horizontalInput < 0)
        {
            facingDirection = -1;
        }

        // detectar pared
        RaycastHit2D rightHit = Physics2D.Raycast(transform.position, Vector2.right,wallCheckDistance, wallLayer);

        RaycastHit2D leftHit = Physics2D.Raycast(transform.position, Vector2.left,wallCheckDistance, wallLayer);

        isTouchingWall = rightHit || leftHit;

        if (rightHit)
            wallSide = 1;
        else if (leftHit)
            wallSide = -1;

        // salto y walljump
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                canDoubleJump = true;
            }
            else if (isTouchingWall)
            {
                wallJumpMomentum = -wallSide * wallJumpForceX;

                rb.velocity = new Vector2(wallJumpMomentum, wallJumpForceY);
            }
            else if (hasDoubleJump && canDoubleJump)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                canDoubleJump = false;
            }
        }

        // dash
        if (isGrounded)
        {
            canDash = true;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash && !isDashing && Time.time >= nextDashTime)
        {
            isDashing = true;
            canDash = false;
            dashTimer = dashDuration;
            nextDashTime = Time.time + dashCooldown;

            dashDirection = facingDirection;
            rb.velocity = new Vector2(dashDirection * dashSpeed, 0f);
        }

        if (isDashing)
        {
            dashTimer -= Time.deltaTime;

            rb.velocity = new Vector2(dashDirection * dashSpeed, 0f);

            if (dashTimer <= 0)
            {
                isDashing = false;
                rb.velocity = new Vector2(horizontalInput * speed, rb.velocity.y);
            }
        }
    }
}
