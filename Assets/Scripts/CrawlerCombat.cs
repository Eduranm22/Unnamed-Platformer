
using UnityEngine;

public class CrawlerCombat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] private EnemyAI enemyAI;

    [Header("Combat")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float verticalAttackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackDuration = 0.75f;

    [Header("Hitbox")]
    [SerializeField] private GameObject attackHitbox;

    private bool isAttacking;
    private bool hitPlayer;

    private float nextAttackTime;
    private float attackEndTime;
    private Collider2D hitboxCollider;
    private ContactFilter2D hitFilter;
    private Collider2D[] hitResults = new Collider2D[5];
    private int lastPlayerAttackID = -1;

    void Start()
    {
        attackHitbox.SetActive(false);

        hitboxCollider = attackHitbox.GetComponent<Collider2D>();

        hitFilter = new ContactFilter2D();
        hitFilter.useTriggers = true;
        hitFilter.SetLayerMask(Physics2D.DefaultRaycastLayers);
    }

    void Update()
    {
        if (player == null)
            return;

        CheckForPlayerHit();

        if (isAttacking)
        {
            if (Time.time >= attackEndTime)
            {
                isAttacking = false;
                enemyAI.canMove = true;
                DisableHitbox();
            }

            return;
        }

        float distance = Mathf.Abs(player.position.x - transform.position.x);
        float verticalDistance = Mathf.Abs(player.position.y - transform.position.y);

        if (distance <= attackRange && verticalDistance <= verticalAttackRange && Time.time >= nextAttackTime)
        {
            StartAttack();
        }
    }

    void StartAttack()
    {
        isAttacking = true;
        hitPlayer = false;

        nextAttackTime = Time.time + attackCooldown;
        attackEndTime = Time.time + attackDuration;

        enemyAI.canMove = false;

        rb.velocity = new Vector2(0f, rb.velocity.y);

        animator.SetTrigger("Attack");
    }

    public void EnableHitbox()
    {
        attackHitbox.SetActive(true);
    }

    public void DisableHitbox()
    {
        attackHitbox.SetActive(false);
    }

    void CheckForPlayerHit()
    {
        if (!isAttacking || hitPlayer || !attackHitbox.activeSelf)
            return;

        int count = hitboxCollider.OverlapCollider(hitFilter, hitResults);

        for (int i = 0; i < count; i++)
        {
            if (hitResults[i].CompareTag("Player"))
            {
                PlayerMovement playerMovement = hitResults[i].GetComponent<PlayerMovement>();

                if (playerMovement != null && playerMovement.isInvulnerable)
                    continue;

                hitPlayer = true;
                Debug.Log("dado por enemigo");
                break;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("PlayerAttack"))
            return;

        PlayerCombat playerCombat = other.GetComponentInParent<PlayerCombat>();

        if (playerCombat == null)
            return;

        if (playerCombat.attackID == lastPlayerAttackID)
            return;

        lastPlayerAttackID = playerCombat.attackID;

        Debug.Log("dado por jugador");
    }
}
