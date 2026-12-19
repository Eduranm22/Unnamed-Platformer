
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    // Animation
    [SerializeField] private Transform Visuals;
    private Animator animator;

    // Combo
    private int comboStep = 0;
    private float lastAttackTime;
    [SerializeField] private float comboResetTime = 0.8f;
    private bool isAttacking;
    private bool attackQueued;
    [SerializeField] private GameObject attackHitbox;
    private float originalHitboxX;
    private PlayerMovement playerMovement;
    public int attackID { get; private set; }

    void Start()
    {
        animator = Visuals.GetComponent<Animator>();

        originalHitboxX = Mathf.Abs(attackHitbox.transform.localPosition.x);

        attackHitbox.SetActive(false);
        playerMovement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        CheckAttackInterruption();
        UpdateHitboxDirection();

        if (Input.GetMouseButtonDown(0))
        {
            if (isAttacking)
            {
                if (comboStep < 3)
                    attackQueued = true;
            }
            else
            {
                StartAttack();
            }
        }

        if (isAttacking)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.IsName("Attack" + comboStep) &&
                stateInfo.normalizedTime >= 1f)
            {
                if (attackQueued && comboStep < 3)
                {
                    attackQueued = false;
                    StartAttack();
                }
                else
                {
                    isAttacking = false;
                    attackQueued = false;
                    lastAttackTime = Time.time;
                    ReturnToMovementAnimation();
                }
            }
        }

        if (!isAttacking && comboStep > 0 &&
            Time.time - lastAttackTime > comboResetTime)
        {
            comboStep = 0;
        }
    }

    void StartAttack()
    {
        comboStep++;

        if (comboStep > 3)
            comboStep = 1;

        attackID++;

        isAttacking = true;
        animator.Play("Attack" + comboStep, 0, 0f);
    }

    void CheckAttackInterruption()
    {
        if (!isAttacking)
            return;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        bool inAttackAnimation = stateInfo.IsName("Attack1") || stateInfo.IsName("Attack2") || stateInfo.IsName("Attack3");

        if (animator.IsInTransition(0))
        {
            AnimatorStateInfo nextState = animator.GetNextAnimatorStateInfo(0);

            if (nextState.IsName("Attack1") || nextState.IsName("Attack2") || nextState.IsName("Attack3"))
            {
                inAttackAnimation = true;
            }
        }

        if (!inAttackAnimation)
        {
            isAttacking = false;
            attackQueued = false;
            comboStep = 0;
        }
    }

    void ReturnToMovementAnimation()
    {
        if (animator.GetBool("IsWallSliding"))
        {
            animator.Play("WallSlide", 0, 0f);
        }
        else if (!animator.GetBool("IsGrounded"))
        {
            if (animator.GetFloat("VerticalSpeed") > 0)
                animator.Play("Jump", 0, 0f);
            else
                animator.Play("Fall", 0, 0f);
        }
        else if (animator.GetBool("IsRunning"))
        {
            animator.Play("Run", 0, 0f);
        }
        else
        {
            animator.Play("Idle", 0, 0f);
        }
    }

    public void EnableHitbox()
    {
        attackHitbox.SetActive(true);
    }

    public void DisableHitbox()
    {
        attackHitbox.SetActive(false);
    }

    void UpdateHitboxDirection()
    {
        Vector3 position = attackHitbox.transform.localPosition;

        position.x = playerMovement.facingDirection == -1 ? -originalHitboxX : originalHitboxX;

        attackHitbox.transform.localPosition = position;
    }
}
