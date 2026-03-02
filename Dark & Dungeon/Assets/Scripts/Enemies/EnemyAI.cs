using UnityEngine;
using Pathfinding;

public class EnemyAI : MonoBehaviour
{
    public bool enableDebug = false;

    // Animator bools
    protected bool isWalking = false;
    protected bool isAttacking = false;
    protected bool isInSight = false;
    protected bool isHurt = false;

    public float speed = 1f; // Movement speed
    private float nextPointDist = .5f; // Distance between points in Pathfinding

    public float checkRadius; // Sight range
    public float attackRadius; // Attack range
    
    protected int curPoint = 0; // Point counter in Pathfinding

    protected float distanceToTarget;

    protected Transform target;
    protected Path path;
    protected Seeker seeker;
    protected Rigidbody2D rb;
    protected Animator animator;
    protected Vector2 force;
    protected RaycastHit2D[] raycastHit;

    // Audio variables for steps sound
    private AudioSource footAudio;
    public AudioClip footSound;

    protected virtual void Start()
    {
        target = GameObject.FindWithTag("Player").GetComponent<Transform>();
        seeker = GetComponent<Seeker>();
        seeker.drawGizmos = enableDebug;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        // Setting up audio source
        footAudio = gameObject.AddComponent<AudioSource>();
        footAudio.loop = true;
        footAudio.spatialBlend = 1.0f;

        InvokeRepeating("UpdatePath", 0f, .1f);
    }
    protected void Update()
    {
        DirXCheck();
    }
    protected virtual void FixedUpdate()
    {
        SightCheck();

        if (path == null || (curPoint >= path.vectorPath.Count && path != null))
        {
            isWalking = false;
            if (distanceToTarget <= attackRadius)
            {
                ResetTriggers();

                isAttacking = true;
                rb.velocity = Vector2.zero;

                int random = Random.Range(0, 2);
                if (random <= 0)
                {
                    animator.SetTrigger("Attack1");
                }
                else if (random <= 1)
                {
                    animator.SetTrigger("Attack2");
                }

            }
            AnimatorBoolsChange();
            return;
        }

        DistanceCheck();

        PathCheck();

        AnimatorBoolsChange();
        PosChange();
    }

    protected virtual void ResetTriggers()
    {
        animator.ResetTrigger("Attack1");
        animator.ResetTrigger("Attack2");
    }

    private void UpdatePath()
    {
        UpdDistanceToTarget();
        if (isInSight && distanceToTarget <= checkRadius)
        {
            seeker.StartPath(rb.position, target.position, OnPathComplete);
        }
    }
    protected void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            curPoint = 0;
        }
    }
    protected void SightCheck()
    {
        Vector2 dirToTarget = target.transform.position - transform.position;

        raycastHit = Physics2D.RaycastAll(transform.position, dirToTarget);
        if (raycastHit[0].collider != null)
        {
            for (int i = 0; i < raycastHit.Length; i++)
            {
                UpdDistanceToTarget();
                if (distanceToTarget > checkRadius)
                {
                    isInSight = false;
                    break;
                }

                if (raycastHit[i].collider.CompareTag("Wall") || raycastHit[i].collider.CompareTag("Collision"))
                {
                    isInSight = false;
                    break;
                }
                else if (raycastHit[i].collider.CompareTag("Player") && distanceToTarget <= checkRadius)
                {
                    isInSight = true;
                    break;
                }
            }
        }

        if (!enableDebug) {
            return;
        }

        if (isInSight)
        {
            Debug.DrawRay(transform.position, dirToTarget, Color.cyan);
        }
        else
        {
            Debug.DrawRay(transform.position, dirToTarget, Color.red);
        }
    }
    protected void UpdDistanceToTarget()
    {
        distanceToTarget = Vector2.Distance(rb.position, target.position);
    }
    protected virtual void DirXCheck()
    {
        // Stop footstep sound if not walking
        if(!isWalking) {
            footAudio.Stop();
        }
        if (isAttacking || !isWalking) {
            return;
        }

        if (transform.position.x < target.position.x)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (transform.position.x > target.position.x)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }
    protected virtual void DistanceCheck()
    {
        UpdDistanceToTarget();
        if (isHurt)
        {
            isAttacking = false;
            isWalking = false;
            return;
        }

        if (distanceToTarget <= attackRadius)
        {
            isAttacking = true;
            isWalking = false;
        }
        else if ((distanceToTarget <= checkRadius && distanceToTarget > attackRadius) || (curPoint < path.vectorPath.Count))
        {
            isWalking = true;
        }
        else
        {
            isAttacking = false;
            isWalking = false;
        }
    }
    protected virtual void PathCheck()
    {
        Vector2 direction = ((Vector2)path.vectorPath[curPoint] - rb.position).normalized;
        force = direction * speed * Time.deltaTime;

        float distanceToNextPoint = Vector2.Distance(rb.position, path.vectorPath[curPoint]);

        if (distanceToNextPoint < nextPointDist)
        {
            curPoint++;
        }
    }
    protected virtual void PosChange()
    {
        if (isWalking && !isAttacking && !isHurt)
        {
            rb.AddForce(force);
            // Plays sound of footsteps if not already playing
            if (!footAudio.isPlaying)
                footAudio.PlayOneShot(footSound);
        }
    }
    public void AnimatorBoolsChange()
    {
        animator.SetBool("isAttacking", isAttacking);
        animator.SetBool("isWalking", isWalking);
    }
    public bool IsAttacking
    {
        get { return isAttacking; }
    }

    public void StartAttack()
    {
        isAttacking = true;
    }
    public void CancelAttack()
    {
        isAttacking = false;
    }

    public void SetWalking(bool newValue)
    {
        isWalking = newValue;
    }
    public bool GetWalking()
    {
        return isWalking;
    }
    public void SetHurt(int newValue) 
    {
        if (newValue == 1)
        {
            isHurt = true;
        }
        else
        {
            isHurt = false;
        }
    }
    public bool GetHurt()
    {
        return isHurt;
    }
}
