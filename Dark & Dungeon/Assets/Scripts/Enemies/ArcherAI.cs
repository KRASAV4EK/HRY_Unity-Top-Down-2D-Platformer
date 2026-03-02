using Pathfinding;
using UnityEngine;

public class ArcherAI : EnemyAI
{
    private float verticalDist = 0.1f; // Max vertical distance to target
    protected override void Start()
    {
        target = GameObject.FindWithTag("Player").GetComponent<Transform>();
        seeker = GetComponent<Seeker>();
        seeker.drawGizmos = enableDebug;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    protected override void FixedUpdate()
    {
        SightCheck();
        DistanceCheck();

        AnimatorBoolsChange();
        PosChange();
    }

    protected override void DistanceCheck()
    {
        UpdDistanceToTarget();
        if (isHurt)
        {
            isAttacking = false;
            isWalking = false;
            return;
        }

        if (isInSight)
        {
            if (Mathf.Abs(rb.position.y - target.position.y) <= verticalDist) // Archer has reached shootable position
            {
                // Horizontal distance check
                if (distanceToTarget <= attackRadius)
                {
                    isAttacking = true;
                    isWalking = false;
                    rb.velocity = Vector2.zero;

                    animator.SetTrigger("Attack");
                }
                else
                {
                    isAttacking = false;
                    isWalking = false;
                }
            } else
            {
                isWalking = true;
            }
        }
        else
        {
            isWalking = false;
            isAttacking = false;
        }
    }

    protected override void ResetTriggers()
    {
        animator.ResetTrigger("Attack");
    }

    protected override void PosChange()
    {
        PathCheck();
        if (isWalking && isInSight && !isAttacking && !isHurt && Mathf.Abs(rb.position.y - target.position.y) > verticalDist)
        {
            rb.AddForce(force);
        }
    }

    protected override void PathCheck()
    {
        Vector2 direction = ((Vector2)target.position - rb.position).normalized;
        direction.x = 0;
        force = direction * speed * Time.deltaTime;
    }

    protected override void DirXCheck()
    {
        if (transform.position.x < target.position.x)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (transform.position.x > target.position.x)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }
}
