using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Setări Viață")]
    public int maxHealth = 100;
    private int currentHealth;
    private bool isDead = false;
    private bool isStunned = false;

    [Header("AUDIO INAMIC")]
    public AudioSource audioSource;
    public AudioClip attackSound; 
    public AudioClip runSound;     
    public AudioClip hurtSound; 
    public AudioClip deathSound;


    [Header("Sistem Parry & Armură")]
    public bool isInvincible = true;
    public float vulnerabilityDuration = 3f;
    public GameObject stunEffect;

    [Header("Zone (Colliders)")]
    public BoxCollider2D aggroBoxCollider;
    public BoxCollider2D detectBoxCollider;

    [Header("Referințe")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public LayerMask playerLayer;

    [Header("Setări AI & Statistici")]
    public float speed = 3f;
    public float attackCooldown = 1.5f;
    public float lostPlayerDuration = 2.0f;
    public int currencyDrop = 10;
    public int damage = 20;

    private Transform player;
    private Animator anim;
    private float nextAttackTime = 0f;
    private Rigidbody2D rb;
    private Collider2D physicsCollider;
    private SpriteRenderer sr;

    private Vector2 startPosition;
    private float waitTimer = 0f;
    private bool isWaiting = false;

    void Start()
    {
        startPosition = transform.position;

        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        physicsCollider = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();

        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        ResetLife();
    }

    void ResetLife()
    {
        currentHealth = maxHealth;
        isDead = false;
        isStunned = false;
        isInvincible = true;

        if (stunEffect != null) stunEffect.SetActive(false);

        physicsCollider.enabled = true;
        if (aggroBoxCollider != null) aggroBoxCollider.enabled = true;
        if (detectBoxCollider != null) detectBoxCollider.enabled = true;

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.mass = 100000f;
        }
    }

    void Update()
    {
        if (isDead) return;

        if (isStunned || player == null || aggroBoxCollider == null || detectBoxCollider == null)
        {
            StopMoving();
            return;
        }

        Collider2D playerCollider = player.GetComponent<Collider2D>();

        if (aggroBoxCollider.IsTouching(playerCollider))
        {
            ResetWaitTimer();
            StopMoving();
            LookAtTarget(player.position);

            if (Time.time >= nextAttackTime)
            {
                anim.SetTrigger("Attack");

                if (audioSource != null && attackSound != null)
                {
                    audioSource.PlayOneShot(attackSound);
                }

                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else if (detectBoxCollider.IsTouching(playerCollider))
        {
            ResetWaitTimer();
            LookAtTarget(player.position);

            RaycastHit2D groundInfo = Physics2D.Raycast(groundCheck.position, Vector2.down, 1f, groundLayer);

            if (groundInfo.collider == false) StopMoving();
            else MoveTowards(player.position.x);
        }
        else
        {
            if (!isWaiting)
            {
                StopMoving();
                waitTimer = Time.time + lostPlayerDuration;
                isWaiting = true;
            }

            if (Time.time < waitTimer) StopMoving();
            else ReturnToStart();
        }
    }

    public void ResetEnemy()
    {
        gameObject.SetActive(true);
        transform.position = startPosition;

        if (sr != null) sr.color = Color.white;

        ResetLife();

        if (anim != null)
        {
            anim.Rebind();
            anim.Update(0f);
            anim.SetBool("IsRunning", false);
            anim.SetBool("IsStunned", false);
        }
    }

    public void TakeDamage(int dmg)
    {
        if (isDead) return;

        if (isInvincible)
        {
            return;
        }

        if (isStunned) dmg *= 2;

        currentHealth -= dmg;
        anim.SetTrigger("Hurt");

        if (audioSource != null && hurtSound != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }

        if (rb != null && player != null)
        {
            Vector2 direction = (transform.position - player.position).normalized;
            rb.AddForce(new Vector2(direction.x * 2, 0), ForceMode2D.Impulse);
        }

        if (currentHealth <= 0) Die();
    }

    public void BreakDefense()
    {
        if (isInvincible && !isDead)
        {
            StartCoroutine(VulnerabilityWindow());
        }
    }

    IEnumerator VulnerabilityWindow()
    {
        isInvincible = false;
        isStunned = true;
        anim.SetBool("IsStunned", true);
        if (stunEffect != null) stunEffect.SetActive(true);

        if (sr != null) sr.color = new Color(0.1f, 0.1f, 0.3f, 1f);

        yield return new WaitForSeconds(vulnerabilityDuration);

        if (!isDead)
        {
            isInvincible = true;
            isStunned = false;
            if (sr != null) sr.color = Color.white;
            anim.SetBool("IsStunned", false);
            if (stunEffect != null) stunEffect.SetActive(false);
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        isStunned = false;
        anim.SetBool("IsStunned", false);
        anim.SetTrigger("Death");

        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        }

        physicsCollider.enabled = false;
        if (aggroBoxCollider != null) aggroBoxCollider.enabled = false;
        if (detectBoxCollider != null) detectBoxCollider.enabled = false;

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

        if (GameManager.instance != null)
        {
            GameManager.instance.AddCurrency(currencyDrop);
            GameManager.instance.AddKill();
        }

        if (stunEffect != null) stunEffect.SetActive(false);

        StartCoroutine(HideBody());
    }

    IEnumerator HideBody()
    {
        yield return new WaitForSeconds(2f);
        gameObject.SetActive(false);
    }

    void ReturnToStart()
    {
        float distToHome = Mathf.Abs(transform.position.x - startPosition.x);
        if (distToHome > 0.5f)
        {
            LookAtTarget(startPosition);
            RaycastHit2D groundInfo = Physics2D.Raycast(groundCheck.position, Vector2.down, 1f, groundLayer);
            if (groundInfo.collider == false) StopMoving();
            else MoveTowards(startPosition.x);
        }
        else StopMoving();
    }

    void ResetWaitTimer() { isWaiting = false; }

    void MoveTowards(float targetX)
    {
        anim.SetBool("IsRunning", true);

        if (audioSource != null && runSound != null)
        {
            if (!audioSource.isPlaying || audioSource.clip != runSound)
            {
                audioSource.clip = runSound;
                audioSource.loop = true;
                audioSource.Play();
            }
        }

        float direction = (targetX > transform.position.x) ? 1 : -1;
        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
    }

    void StopMoving()
    {
        anim.SetBool("IsRunning", false);

        if (audioSource != null && audioSource.isPlaying && audioSource.clip == runSound)
        {
            audioSource.Stop();
            audioSource.clip = null;
        }

        if (rb != null) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    void LookAtTarget(Vector3 target)
    {
        if (target.x > transform.position.x) transform.localScale = new Vector3(-1, 1, 1);
        else transform.localScale = new Vector3(1, 1, 1);
    }

    public void DamagePlayer()
    {
        if (aggroBoxCollider == null) return;
        Collider2D hitPlayer = Physics2D.OverlapBox(aggroBoxCollider.bounds.center, aggroBoxCollider.bounds.size, 0f, playerLayer);
        if (hitPlayer != null)
        {
            var ph = hitPlayer.GetComponent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(damage, this.gameObject);
        }
    }

    public void Stun() { if (!isDead && !isStunned) StartCoroutine(StunRoutine()); }
    IEnumerator StunRoutine() { isStunned = true; StopMoving(); yield return new WaitForSeconds(2f); isStunned = false; }

    void OnDrawGizmosSelected()
    {
        if (detectBoxCollider != null)
        {
            Gizmos.color = new Color(1, 1, 0, 0.3f);
            Gizmos.DrawCube(detectBoxCollider.bounds.center, detectBoxCollider.bounds.size);
        }
    }
}