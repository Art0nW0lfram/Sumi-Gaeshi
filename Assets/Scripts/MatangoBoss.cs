using UnityEngine;
using System.Collections;

public class MatangoBoss : MonoBehaviour
{
    public enum BossState { Sleeping, Charging, Waiting, Combat, Stunned, Dead }

    [Header("Status")]
    public BossState currentState = BossState.Sleeping;
    public bool isFacingRight = true;

    [Header("AUDIO BOSS")]
    public AudioSource audioSource;
    public AudioClip attackSound;  
    public AudioClip runSound;      
    public AudioClip hurtSound;     
    public AudioClip deathSound;  

    [Header("Setări Deplasare")]
    public float runSpeed = 8f;
    public float waitTimeAtWall = 2.0f;
    public float waitTimeAtCenter = 6.0f;

    [Header("Referințe Navigație")]
    public Transform leftWall;
    public Transform rightWall;
    public Transform centerPoint;

    [Header("Setări Atac (Triggers)")]
    public Collider2D meleeTriggerZone;
    public Collider2D sporeTriggerZone;
    public LayerMask playerLayer;
    public float attackDuration = 1.0f;
    public float attackCooldown = 1.5f;

    [Header("Setări Proiectile")]
    public GameObject projectilePrefab;
    public Transform[] spawnPoints;
    public int projectilesPerAttack = 3;

    [Header("Combat & Viata")]
    public int maxHealth = 300;
    public int currentHealth;
    public int damageDealt = 1;
    public bool isInvulnerable = true;

    [Header("LOOT / DROP")]
    public GameObject abilityDropPrefab;

    [Header("Muzica Final (Dupa ce moare)")]
    public AudioClip ambientMusic;

    [Header("Vizual")]
    public SpriteRenderer spriteRen;
    public Color normalColor = Color.white;
    public Color inkColor = new Color(0.1f, 0.1f, 0.3f, 1f);
    public Color sporeColor = new Color(0.2f, 0.6f, 0.2f, 1f);

    private Rigidbody2D rb;
    private Animator anim;
    private Transform playerTransform;
    private Coroutine currentHurtRoutine;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRen = GetComponent<SpriteRenderer>();

        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        currentHealth = maxHealth;
        isInvulnerable = true;
        rb.gravityScale = 4;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTransform = p.transform;

        WakeUp();
    }

    public void WakeUp()
    {
        if (currentState == BossState.Sleeping) StartCoroutine(FightPattern());
    }

    void Update() { }

    public void TakeDamage(int damage)
    {
        if (currentState == BossState.Dead) return;
        if (isInvulnerable) return;

        currentHealth -= damage;

        if (audioSource != null && hurtSound != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }

        if (currentHurtRoutine != null) StopCoroutine(currentHurtRoutine);
        currentHurtRoutine = StartCoroutine(PlayHurtAnimation());

        if (currentHealth <= 0) Die();
    }

    IEnumerator PlayHurtAnimation()
    {
        if (anim) anim.Play("Hurt", -1, 0f);
        yield return new WaitForSeconds(0.35f);

        if (currentState == BossState.Stunned)
        {
            if (anim) anim.Play("Idle");
            spriteRen.color = inkColor;
        }
        currentHurtRoutine = null;
    }

    public void TakeParry()
    {
        if (currentState != BossState.Stunned && currentState != BossState.Dead && currentState != BossState.Sleeping)
        {
            StopAllCoroutines();

            if (audioSource != null) audioSource.Stop();

            StartCoroutine(StunSequence());
        }
    }

    IEnumerator StunSequence()
    {
        currentState = BossState.Stunned;
        isInvulnerable = false;
        spriteRen.color = inkColor;

        if (currentHurtRoutine != null) StopCoroutine(currentHurtRoutine);

        if (anim) anim.Play("Hurt", -1, 0f);
        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(0.5f);
        if (anim) anim.Play("Idle");
        yield return new WaitForSeconds(3.5f);

        isInvulnerable = true;
        spriteRen.color = normalColor;
        StartCoroutine(FightPattern());
    }

    IEnumerator FightPattern()
    {
        if (currentState == BossState.Dead) yield break;

        Transform finalWall = isFacingRight ? rightWall : leftWall;

        yield return StartCoroutine(RunToTarget(centerPoint.position));

        if (currentState == BossState.Dead) yield break;
        currentState = BossState.Combat;
        rb.linearVelocity = Vector2.zero;

        float leaveTime = Time.time + waitTimeAtCenter;

        while (Time.time < leaveTime)
        {
            if (currentState == BossState.Dead) yield break;
            if (currentState == BossState.Stunned) { yield return null; continue; }

            if (playerTransform != null)
            {
                float dir = playerTransform.position.x - transform.position.x;
                if (dir > 0 && !isFacingRight) Flip();
                if (dir < 0 && isFacingRight) Flip();
            }

            bool attacked = false;

            if (meleeTriggerZone.IsTouchingLayers(playerLayer))
            {
                if (anim) anim.Play("Attack_Melee");

                if (audioSource != null && attackSound != null) audioSource.PlayOneShot(attackSound);

                attacked = true;
                yield return new WaitForSeconds(attackDuration);
            }
            else if (sporeTriggerZone.IsTouchingLayers(playerLayer))
            {
                if (anim) anim.Play("Attack_Spore");

                if (audioSource != null && attackSound != null) audioSource.PlayOneShot(attackSound);

                spriteRen.color = sporeColor;
                attacked = true;
                yield return new WaitForSeconds(attackDuration);
                if (currentState != BossState.Stunned && currentState != BossState.Dead) spriteRen.color = normalColor;
            }
            else
            {
                if (anim) anim.Play("Idle");
                yield return null;
            }

            if (attacked)
            {
                if (anim) anim.Play("Idle");
                yield return new WaitForSeconds(attackCooldown);
            }
        }

        if (currentState != BossState.Stunned && currentState != BossState.Dead)
        {
            spriteRen.color = normalColor;
            yield return StartCoroutine(RunToTarget(finalWall.position));
            rb.linearVelocity = Vector2.zero;
            if (anim) anim.Play("Idle");
            yield return new WaitForSeconds(waitTimeAtWall);
            Flip();
            StartCoroutine(FightPattern());
        }
    }

    public void MeleeHitEvent()
    {
        if (currentState != BossState.Combat) return;
        if (meleeTriggerZone.IsTouchingLayers(playerLayer))
        {
            Collider2D playerCol = Physics2D.OverlapBox(meleeTriggerZone.bounds.center, meleeTriggerZone.bounds.size, 0f, playerLayer);
            if (playerCol != null)
            {
                PlayerHealth hp = playerCol.GetComponent<PlayerHealth>();
                if (hp == null) hp = playerCol.GetComponentInParent<PlayerHealth>();
                Rigidbody2D playerRb = playerCol.GetComponent<Rigidbody2D>();
                if (playerRb == null) playerRb = playerCol.GetComponentInParent<Rigidbody2D>();

                if (hp != null)
                {
                    if (playerRb != null)
                    {
                        Vector2 knockbackDir = (playerCol.transform.position - transform.position).normalized;
                        playerRb.AddForce(knockbackDir * 10f, ForceMode2D.Impulse);
                    }
                    hp.TakeDamage(damageDealt, this.gameObject);
                }
            }
        }
    }

    public void SpawnSporiEvent()
    {
        if (currentState == BossState.Dead) return;
        if (projectilePrefab == null || spawnPoints.Length == 0) return;
        for (int i = 0; i < projectilesPerAttack; i++)
        {
            int randomIndex = Random.Range(0, spawnPoints.Length);
            Vector3 spawnPos = spawnPoints[randomIndex].position;
            spawnPos.y -= 1.0f;
            Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        }
    }

    void Die()
    {
        if (currentState == BossState.Dead) return;
        currentState = BossState.Dead;

        StopAllCoroutines();

        if (audioSource != null) audioSource.Stop();

        if (anim) anim.Play("Death", -1, 0f);

        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        if (meleeTriggerZone) meleeTriggerZone.enabled = false;
        if (sporeTriggerZone) sporeTriggerZone.enabled = false;
        GetComponent<Collider2D>().enabled = false;

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

        GameObject musicObj = GameObject.Find("Background_Music");
        if (musicObj != null)
        {
            AudioSource musicSource = musicObj.GetComponent<AudioSource>();
            if (musicSource != null && ambientMusic != null)
            {
                musicSource.Stop();
                musicSource.clip = ambientMusic;
                musicSource.Play();
            }
        }

        Debug.Log(">>> BOSS DEAD - DROPPING LOOT <<<");
        if (abilityDropPrefab != null) Instantiate(abilityDropPrefab, transform.position + Vector3.up, Quaternion.identity);
        if (GameManager.instance != null) GameManager.instance.BossDefeated();

        Destroy(gameObject, 2f);
    }

    IEnumerator RunToTarget(Vector3 destination)
    {
        currentState = BossState.Charging;
        isInvulnerable = true;
        spriteRen.color = normalColor;
        if (anim) anim.Play("Run");

        if (audioSource != null && runSound != null)
        {
            audioSource.clip = runSound;
            audioSource.loop = true;
            audioSource.Play();
        }

        float safetyTimer = 0f;

        while (Mathf.Abs(transform.position.x - destination.x) > 1.0f)
        {
            if (currentState == BossState.Dead) break;

            float direction = transform.position.x < destination.x ? 1 : -1;
            if (direction > 0 && !isFacingRight) Flip();
            if (direction < 0 && isFacingRight) Flip();
            rb.linearVelocity = new Vector2(direction * runSpeed, rb.linearVelocity.y);

            safetyTimer += Time.deltaTime;
            if (safetyTimer > 3.0f) break;

            yield return null;
        }

        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.loop = false;
        }

        rb.linearVelocity = Vector2.zero;
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (currentState == BossState.Dead) return;
        if (other.gameObject.CompareTag("Player") && isInvulnerable)
        {
            PlayerHealth playerHP = other.gameObject.GetComponent<PlayerHealth>();
            if (playerHP != null) playerHP.TakeDamage(damageDealt, this.gameObject);
        }
    }
}