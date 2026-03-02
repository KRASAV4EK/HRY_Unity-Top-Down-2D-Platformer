using UnityEngine;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour{
    public float speed;
    public float speedBuff;
    private float moveX, moveY;

    public bool isNewGame;
    public bool isTutorial;

    public int lvl = 1; // Current player level
    public int currentExp = 0;
    public int maxExp = 200;

    // Health
    public int maxHelth = 100;
    public int currentHealth = 100;
    public int hpFlask = 0;

    // Magic
    public int maxMagic = 100;
    public int currentMagic = 50;
    public int mpFlask = 0;

    // Stamina
    public int maxStamina = 100;
    public int currentStamina = 0;
    public int cooldownMagic = 100;
    public int currentDelayMagic = 0;
    
    // Player sprite scales
    private float scaleX = 1.5f;
    private float scaleY = 1.5f;

    // Damage
    public int fastAttackDamage;
    public int slowAttackDamage;
    public int fireDamage; // Fireball

    // Attack timeout
    public float attackRate = 2f; // Delay between attacks
    private float nextAttackTime;

    private float godTimeout = .5f;
    private float godTime;

    private float rollDelay = 1f; // Delay between rolls
    private float nextRollTime;

    private bool godMode = false;
    private bool isHitting = false;
    private bool isRolling = false;
    public bool isDead;
    public bool keyFound = false;

    private Animator animator;

    // HUD
    public HealthBar healthBar;
    public MagicBar magicBar;
    public StaminaBar staminaBar;
    public CooldownBar cooldownBar;

    public Transform attackPoint;

    // Attackbox ranges
    private readonly float RangeW = 0.35f;
    private readonly float RangeH = 0.3f;

    private LayerMask enemyLayers;
    private Vector2 dir;
    private Rigidbody2D rb;
    private Shoot shootFunc;

    // Audio sources for each sound from player
    private AudioSource footAudio;
    private AudioSource rollAudio;
    private AudioSource fastAttackAudio;
    private AudioSource heavyAttackAudio;
    private AudioSource fireballAudio;
    private AudioSource flaskDrinkAudio;
    private AudioSource takeDamageAudio;
    // Audio clips for each sound from player
    public AudioClip rollSound;
    public AudioClip footSound;
    public AudioClip fastAttackSound;
    public AudioClip heavyAttackSound;
    public AudioClip fireballSound;
    public AudioClip flaskDrinkSound;
    public AudioClip takeDamageSound;

    private void Start(){
        StartPlayerMode();

        enemyLayers = LayerMask.NameToLayer("Entities");
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        HpMpBarUpdate();

        staminaBar.SetMaxStamina(maxStamina);

        currentDelayMagic = cooldownMagic;
        cooldownBar.SetMaxCooldown(cooldownMagic);

        shootFunc = GetComponent<Shoot>();
        fireDamage = shootFunc.ShowDamage();
        AudioSetup();
    }

    // Adding audiosources for each sound to player and setting them up
    void AudioSetup() {
        footAudio = gameObject.AddComponent<AudioSource>();
        footAudio.loop = true;
        footAudio.spatialBlend = 1.0f;
        rollAudio = gameObject.AddComponent<AudioSource>();
        rollAudio.spatialBlend = 1.0f;
        fastAttackAudio = gameObject.AddComponent<AudioSource>();
        fastAttackAudio.spatialBlend = 1.0f;
        heavyAttackAudio = gameObject.AddComponent<AudioSource>();
        heavyAttackAudio.spatialBlend = 1.0f;
        fireballAudio = gameObject.AddComponent<AudioSource>();
        fireballAudio.spatialBlend = 1.0f;
        flaskDrinkAudio = gameObject.AddComponent<AudioSource>();
        flaskDrinkAudio.spatialBlend = 1.0f;
        takeDamageAudio = gameObject.AddComponent<AudioSource>();
        takeDamageAudio.spatialBlend = 1.0f;
    }

    private void HpMpBarUpdate(){
        healthBar.SetMaxHealth(maxHelth);
        healthBar.SetHealth(currentHealth);

        magicBar.SetMaxMagic(maxMagic);
        magicBar.SetMagic(currentMagic);
    }

    private void Update()
    {
        if (godMode)
        {
            godTime -= Time.deltaTime;
            if (godTime <= 0) { godMode = false; }
        }
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Idle") || animator.GetCurrentAnimatorStateInfo(0).IsName("Run"))
        {
            MoveInput();
        }
    }

    private void FixedUpdate(){
        Recovery();
    }

    private void Recovery(){
        if(currentDelayMagic < cooldownMagic){
            currentDelayMagic += 2;
            cooldownBar.SetCooldown(currentDelayMagic);
        }
        if(currentStamina < maxStamina){
            currentStamina ++;
            staminaBar.SetStamina(currentStamina);
        }
    }

    private void MoveInput()
    {
        // Do not update position if some action is doing
        if (isHitting || RollUpdate() || FireBallUpdate() || AttackUpdate())
        {
            return;
        }

        MovementUpdate();
        ScaleUpdate();
        HpUpdate();
        ManaUpdate();

        dir.Set(moveX, moveY);
        dir.Normalize();
        animator.SetBool("isMoving", dir.magnitude > 0);
        rb.velocity = dir * speed;
    }

    private void Attack(int damage)
    {
        if (attackPoint == null) return;
        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(attackPoint.position, new Vector2(RangeW * 2, RangeH * 2), enemyLayers);

        foreach (Collider2D hitCollider in hitEnemies)
        {
            Enemy enemyComponent = hitCollider.GetComponent<Enemy>();
            if (enemyComponent != null)
            {
                enemyComponent.TakeDamage(damage);
                return;
            }
        }
    }
    public void TakeDamage(int damage){
        if(!isRolling && !isHitting && !godMode){
            isHitting = true;

            godMode = true;
            godTime = godTimeout;

            // Stop all player attack sounds and play "take damage" sound
            fastAttackAudio.Stop();
            heavyAttackAudio.Stop();
            takeDamageAudio.PlayOneShot(takeDamageSound);

            rb.velocity = Vector2.zero;
            currentHealth -= damage;
            healthBar.SetHealth(currentHealth);
            animator.SetTrigger("Hurt");
            if (currentHealth <= 0) Die();
        }
    }
    private void Die(){
        Debug.Log("Player died");

        animator.SetBool("isDead", true);
        
        Collider2D[] allColliders = GetComponents<Collider2D>();
        foreach (Collider2D collider in allColliders){
            if (collider != null) collider.enabled = false;
        }
        isDead = true;
        this.enabled = false;
    }

    private bool CurDirIsRight()
    {
        return transform.localScale.x > 0;
    }
    private bool AttackUpdate()
    {
        if (Time.time >= nextAttackTime)
        {
            if (Input.GetMouseButtonDown(0))
            {
                rb.velocity = new Vector3(0, 0, 0);
                // Plays fast attack sound
                fastAttackAudio.PlayOneShot(fastAttackSound);
                animator.Play("FastAttack");
                nextAttackTime = Time.time + 1f / attackRate;
                 return true;
            }
            else if (Input.GetMouseButtonDown(1))
            {
                rb.velocity = new Vector3(0, 0, 0);
                // Plays heavy attack sound
                heavyAttackAudio.PlayOneShot(heavyAttackSound);
                animator.Play("SlowAttack");
                nextAttackTime = Time.time + 1f / attackRate;
                 return true;
            }
        }
        return false;
    }
    private bool RollUpdate()
    {
        if (currentStamina == 100 && Time.time >= nextRollTime)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                animator.Play("Roll");
                /* Stoping footsteps playing before
                playing rolling sound*/
                if (footAudio.isPlaying) {
                    footAudio.Stop();
                }
                rollAudio.PlayOneShot(rollSound);

                rb.velocity = new Vector2(1, 0) * speed * speedBuff;

                if (!CurDirIsRight())
                {
                    rb.velocity = -rb.velocity;
                }
                currentStamina -= 100;
                staminaBar.SetStamina(currentStamina);
                nextRollTime = Time.time + rollDelay;
                return true;
            }
        }
        return false;
    }
    private bool FireBallUpdate()
    {
        if (currentMagic >= 20 && currentDelayMagic == 100)
        {
            if (Input.GetKey(KeyCode.F))
            {
                shootFunc.Spawn();
                // Plays sound of casting fireball
                fireballAudio.PlayOneShot(fireballSound);
                currentMagic -= 20;
                magicBar.SetMagic(currentMagic);
                currentDelayMagic = 0;
                cooldownBar.SetCooldown(currentDelayMagic);
                return true;
            }
        }
        return false;
    }
    private void MovementUpdate()
    {
        moveX = moveY = 0;

        if (Input.GetKey(KeyCode.W))
        {
            moveY += 1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            moveY += -1f;
        }
        if (Input.GetKey(KeyCode.A))
        {
            moveX += -1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            moveX += 1f;
        }
        /* Plays footstep sound when player running and
        sound of it not already playing*/
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Run")) {
            if(!footAudio.isPlaying) {
                footAudio.PlayOneShot(footSound);
            }
        } else {
            footAudio.Stop();
        }
    }
    private void ScaleUpdate()
    {
        if (moveX > 0)
        {
            transform.localScale = new Vector3(scaleX, scaleY, 1);
        } else if (moveX < 0)
        {
            transform.localScale = new Vector3(-scaleX, scaleY, 1);
        }
    }

    void OnDrawGizmosSelected(){
        if(attackPoint == null) return;
        Gizmos.DrawWireCube(attackPoint.position, new Vector2(RangeW * 2, RangeH * 2));
    }
    void FastAttackEvent()
    {
        Attack(fastAttackDamage);
    }
    void SlowAttackEvent()
    {
        Attack(slowAttackDamage);
    }
    void RollEvent(int newValue)
    {
        if (newValue == 1)
        {
            isRolling = true;
        }
        else
        {
            isRolling = false;
        }
    }
    void HitEvent(int newValue)
    {
        if (newValue == 1)
        {
            isHitting = true;
        }
        else
        {
            isHitting = false;
        }
    }

    // Updates health points by using flask
    void HpUpdate() {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (hpFlask != 0) {
                hpFlask--;
                // Plays drinking sound
                flaskDrinkAudio.PlayOneShot(flaskDrinkSound);
                // Updates health value and UI
                if (currentHealth <= (maxHelth - 50)) {
                    currentHealth += 50;
                } else {
                    currentHealth = maxHelth;
                }
                healthBar.SetHealth(currentHealth);
            }
        }
    }

    // Updates mana points by using flask
    void ManaUpdate() {
        if (Input.GetKeyDown(KeyCode.X))
        {
            if (mpFlask != 0) {
                mpFlask--;
                // Plays drinking sound
                flaskDrinkAudio.PlayOneShot(flaskDrinkSound);
                // Updates mana value and UI
                if (currentMagic <= (maxMagic - 50)) {
                    currentMagic += 50;
                } else {
                    currentMagic = maxMagic;
                }
                magicBar.SetMagic(currentMagic);
            }
        }
    }

    public void lvlUpdate(){
        currentExp += 50;
        if(currentExp >= maxExp){
            currentExp = 0;
            lvl++;
            maxHelth += 10;
            currentHealth = maxHelth;
            maxMagic += 5;
            currentMagic = maxMagic;
            fastAttackDamage += 5;
            slowAttackDamage += 5;
            shootFunc.DamageUp();
            fireDamage = shootFunc.ShowDamage();
            HpMpBarUpdate();
        }
    }

    public void StartPlayerMode(){
        isNewGame = ManagerHelper.isNew;
        if(isNewGame) isTutorial = true;
        else{
            isTutorial = false;
            LoadPlayer();
        }
        
    }

    public void SavePlayer(){
        SaveSystem.SavePlayer(this);
    }

    public void LoadPlayer(){
        PlayerData data = SaveSystem.LoadPlayer();

        lvl = data.lvl;

        maxHelth = data.maxHelth;
        currentHealth = data.currentHealth;
        maxMagic = data.maxMagic;
        currentMagic = data.currentMagic;

        maxStamina = data.maxStamina;
        cooldownMagic = data.cooldownMagic;

        fastAttackDamage = data.fastAttackDamage;
        slowAttackDamage = data.slowAttackDamage;

        hpFlask = data.hpFlask;
        mpFlask = data.mpFlask;
    }

    public bool GetRolling()
    {
        return isRolling;
    }
}