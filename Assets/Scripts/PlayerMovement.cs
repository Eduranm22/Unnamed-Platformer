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

    //animacion
    [SerializeField] private Transform Visuals;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;
    private Vector2 originalColliderOffset;
    [SerializeField] private float wallSlideOffset = 0.15f;

    // piso
    [SerializeField] LayerMask groundLayer;
    public bool isGrounded = false;
    [SerializeField] private float groundCheckWidth = 0.35f;
    [SerializeField] private float groundCheckHeight = 0.05f;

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
    private bool hasDoubleJump = true;
    private bool canDoubleJump;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = Visuals.GetComponent<Animator>();
        spriteRenderer = Visuals.GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
        originalColliderOffset = boxCollider.offset;
    }

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        Collider2D col = GetComponent<Collider2D>();
        Vector2 groundCheckPosition = new Vector2(col.bounds.center.x, col.bounds.min.y - groundCheckHeight / 2);
        isGrounded = Physics2D.OverlapBox(groundCheckPosition, new Vector2(groundCheckWidth, groundCheckHeight), 0f, groundLayer);
        animator.SetBool("IsRunning", horizontalInput != 0);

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

        boxCollider.offset = new Vector2(
            originalColliderOffset.x * facingDirection,
            originalColliderOffset.y
        );
        spriteRenderer.flipX = facingDirection == -1;
        animator.SetBool("IsRunning", horizontalInput != 0);
        animator.SetFloat("VerticalSpeed", rb.velocity.y);
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("isDashing", isDashing);

        // detectar pared
        Vector2 wallCheckOrigin = new Vector2(
            transform.position.x,
            boxCollider.bounds.center.y
        );

        RaycastHit2D rightHit = Physics2D.Raycast(
            wallCheckOrigin, Vector2.right, wallCheckDistance, wallLayer
        );

        RaycastHit2D leftHit = Physics2D.Raycast(
            wallCheckOrigin, Vector2.left, wallCheckDistance, wallLayer
        );

        isTouchingWall = rightHit || leftHit;

        if (rightHit)
            wallSide = 1;
        else if (leftHit)
            wallSide = -1;

        bool isWallSliding = !isDashing && !isGrounded && isTouchingWall && rb.velocity.y < 0 && horizontalInput * wallSide > 0;

        if (isWallSliding)
        {
            Visuals.localPosition = new Vector3(wallSide == 1 ? wallSlideOffset : -wallSlideOffset,0f,0f);
        }
        else
        {
            Visuals.localPosition = Vector3.zero;
        }
        animator.SetBool("IsWallSliding", isWallSliding);

        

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
                animator.Play("Jump", 0, 0f);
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

    void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 280, 340), "PLAYER DEBUG");

        GUI.Label(new Rect(20, 40, 260, 20), "Grounded: " + isGrounded);
        GUI.Label(new Rect(20, 65, 260, 20), "Touching Wall: " + isTouchingWall);
        GUI.Label(new Rect(20, 90, 260, 20), "Dashing: " + isDashing);

        GUI.Label(new Rect(20, 125, 260, 20), "Horizontal Input: " + horizontalInput.ToString("F2"));
        GUI.Label(new Rect(20, 150, 260, 20), "Vertical Velocity: " + rb.velocity.y.ToString("F2"));
        GUI.Label(new Rect(20, 175, 260, 20), "Horizontal Velocity: " + rb.velocity.x.ToString("F2"));

        GUI.Label(new Rect(20, 210, 260, 20), "Wall Side: " + wallSide);
        GUI.Label(new Rect(20, 235, 260, 20), "Facing Direction: " + facingDirection);

        GUI.Label(new Rect(20, 270, 260, 20), "Can Double Jump: " + canDoubleJump);
        GUI.Label(new Rect(20, 295, 260, 20), "Can Dash: " + canDash);
        GUI.Label(new Rect(20, 320, 260, 20), "Wall Jump Momentum: " + wallJumpMomentum.ToString("F2"));
    }
}
