using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHelth = 100;
    public int currentHealth;

    // Attack box ranges
    public float RangeW = 0.8f;
    public float RangeH = 0.8f;

    public int enemyDamage = 20;

    public float attackRate = 0.1f; // Time cooldown for attack
    private float nextAttackTime = 0f;

    public int blockPercent = 30;

    private GameObject player;
    public Transform attackPoint;
    private EnemyAI enemyAI;
    private Animator animator;
    private LayerMask enemyLayers;
    private Shoot shootFunc; // Only for Archer

    public bool isDead = false;

    // Audio
    private AudioSource skeletonHitAudio;
    public AudioClip skeletonHitSound;

    private void Start(){
        player = GameObject.FindGameObjectWithTag("Player");
        enemyLayers = LayerMask.NameToLayer("Entities");
        animator = GetComponent<Animator>();
        currentHealth = maxHelth;
        enemyAI = GetComponent<EnemyAI>();
        if (GetComponent<Shoot>() != null)
        {
            shootFunc = GetComponent<Shoot>();
        }
        // Setting up audio source for skeleton hit sound
        skeletonHitAudio = gameObject.AddComponent<AudioSource>();
        skeletonHitAudio.spatialBlend = 1.0f;
    }

    private void Update(){
        if(!isDead && enemyAI.IsAttacking && Time.time >= nextAttackTime){
            nextAttackTime = Time.time + attackRate;
        }
    }

    public void Attack(){

        Collider2D[] hitPlayer = Physics2D.OverlapBoxAll(attackPoint.position, new Vector2(RangeW*2, RangeH*2), enemyLayers);

        foreach(Collider2D hitCollider in hitPlayer){
            PlayerController enemyComponent = hitCollider.GetComponent<PlayerController>();
            if (enemyComponent != null) {
                enemyComponent.TakeDamage(enemyDamage);
                return;
            }
        }
    }
    public void AttackArcher()
    {
        shootFunc.Spawn();
    }

    public void TakeDamage(int damage){
        enemyAI.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        enemyAI.SetWalking(false);
        enemyAI.AnimatorBoolsChange();
        // Plays sound of skeleton hitting
        skeletonHitAudio.PlayOneShot(skeletonHitSound);

        if (IsBoss())
        {
            // Block check
            int random = Random.Range(1, 101);
            if (random <= blockPercent && BlockPosition())
            {
                animator.SetTrigger("Block");
            } else {
                currentHealth -= damage;
                animator.SetTrigger("Hurt");
            }
        } else
        {
            currentHealth -= damage;
            animator.SetTrigger("Hurt");
        }

        enemyAI.SetWalking(false);
        enemyAI.CancelAttack();
        enemyAI.AnimatorBoolsChange();

        if (currentHealth <= 0) Die();
    }
    private void Die(){
        if (enemyAI != null) {
            enemyAI.CancelInvoke("UpdatePath");
            enemyAI.enabled = false;
        }
        Debug.Log("Enemy died");

        animator.SetBool("isDead", true);
        isDead = true;

        PlayerController pController = player.GetComponent<PlayerController>();
        pController.lvlUpdate();

        Collider2D[] allColliders = GetComponents<Collider2D>();
        foreach (Collider2D collider in allColliders){
            if (collider != null) collider.enabled = false;
        }
        this.enabled = false;
    }

    private bool BlockPosition()
    {
        return (CurDirIsRight() && TargetIsOnRight()) || (!CurDirIsRight() && !TargetIsOnRight());
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireCube(attackPoint.position, new Vector3(RangeW * 2, RangeH * 2, 0f));
    }
    private bool CurDirIsRight()
    {
        return transform.localScale.x > 0;
    }

    private bool TargetIsOnRight()
    {
        return player.transform.position.x > transform.position.x;
    }
    private bool IsBoss()
    {
        return this.CompareTag("Boss");
    }
}
