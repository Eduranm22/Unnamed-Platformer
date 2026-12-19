
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float stoppingDistance = 1f;
    [SerializeField] private float retreatDistance = 1.5f;
    [SerializeField] private float chaseAgainDistance = 2.5f;
    [SerializeField] private float verticalDetectionRange = 2f;

    private bool isRetreating;
    private bool isChasing;
    private float moveDirection;

    public bool canMove = true;

    [Header("Attack Hitbox")]
    [SerializeField] private Transform attackHitbox;

    private float originalHitboxX;
    [SerializeField] private Collider2D playerCollider;
    [SerializeField] private Collider2D enemyCollider;

    void Start()
    {
        originalHitboxX = Mathf.Abs(attackHitbox.localPosition.x);
        Physics2D.IgnoreCollision(playerCollider, enemyCollider, true);
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Mathf.Abs(player.position.x - transform.position.x);
        float verticalDistance = Mathf.Abs(player.position.y - transform.position.y);

        if (verticalDistance > verticalDetectionRange)
        {
            moveDirection = 0f;
            isChasing = false;
            isRetreating = false;

            animator.SetBool("IsRunning", false);
            return;
        }

        if (distance > detectionRange)
        {
            moveDirection = 0f;
            isChasing = false;
            isRetreating = false;
        }
        else
        {
            if (distance < retreatDistance)
                isRetreating = true;
            else if (distance > chaseAgainDistance)
                isRetreating = false;

            if (isRetreating)
            {
                moveDirection = player.position.x > transform.position.x ? -1f : 1f;
                isChasing = true;
            }
            else if (distance > stoppingDistance)
            {
                moveDirection = player.position.x > transform.position.x ? 1f : -1f;
                isChasing = true;
            }
            else
            {
                moveDirection = 0f;
                isChasing = false;
            }
        }

        if (canMove && moveDirection != 0)
            spriteRenderer.flipX = moveDirection < 0;

        UpdateHitboxDirection();

        animator.SetBool("IsRunning", isChasing);
    }

    void FixedUpdate()
    {
        if (!canMove)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }

        rb.velocity = new Vector2(moveDirection * moveSpeed, rb.velocity.y);
    }

    void UpdateHitboxDirection()
    {
        Vector3 position = attackHitbox.localPosition;

        position.x = spriteRenderer.flipX ? -originalHitboxX : originalHitboxX;

        attackHitbox.localPosition = position;
    }
}
