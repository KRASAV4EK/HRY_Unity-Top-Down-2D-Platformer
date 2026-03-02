using UnityEngine;

public class BossAI : EnemyAI
{
    protected override void FixedUpdate()
    {
        SightCheck();
        DistanceCheck();

        if (path == null || (curPoint >= path.vectorPath.Count && path != null))
        {
            isWalking = false;
            if (distanceToTarget <= attackRadius)
            {
                ResetBossTriggers();

                isAttacking = true;
                rb.velocity = Vector2.zero;

                int random = Random.Range(0, 4);
                if (random <= 0)
                {
                    animator.SetTrigger("Attack1");
                }
                else if (random <= 1)
                {
                    animator.SetTrigger("Attack2");
                }
                else if (random <= 2)
                {
                    animator.SetTrigger("Attack3");
                }
                else if (random <= 3)
                {
                    animator.SetTrigger("Attack4");
                }
            }

            AnimatorBoolsChange();
            return;
        }

        PathCheck();

        AnimatorBoolsChange();
        PosChange();
    }

    private void ResetBossTriggers() // Being called when some attack is done
    {
        animator.ResetTrigger("Attack1");
        animator.ResetTrigger("Attack2");
        animator.ResetTrigger("Attack3");
        animator.ResetTrigger("Attack4");
    }
}
