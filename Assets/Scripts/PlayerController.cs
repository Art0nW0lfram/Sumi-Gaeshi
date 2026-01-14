using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Setări Mișcare")]
    public float moveSpeed = 9f;
    public float jumpForce = 18f;

    [Header("Abilități Speciale")]
    public bool hasDoubleJump = false;
    private bool canDoubleJump = false;

    [Header("Setări Combat (Hitbox)")]
    public Transform attackPoint;
    public Vector2 attackSize = new Vector2(2f, 1f);
    public LayerMask enemyLayers;
    public float attackCooldown = 0.3f;

    [Header("Visual Effects")]
    public GameObject hitEffectPrefab;

    [Header("AUDIO PLAYER")]
    public AudioSource audioSource;
    public AudioClip swordSwingSound;
    public AudioClip jumpSound;
    public AudioClip runSound; 
    public AudioClip parrySound; 

    [Header("Setări Combo")]
    public float comboResetTime = 1.0f;

    [Header("Setări Senzație")]
    public float coyoteTime = 0.2f;
    public float jumpBufferTime = 0.2f;

    [Header("Detectare Sol")]
    public Transform groundCheck;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;

    private Vector2 moveInput;
    private bool isGrounded;
    private bool isFacingRight = true;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    private float attackTimer = 0f;
    private int comboCounter = 0;
    private float lastAttackTime = 0f;

    public bool isParrying = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (PlayerPrefs.GetInt("HasDoubleJump", 0) == 1) hasDoubleJump = true;
    }

    void Start()
    {
        if (PlayerPrefs.HasKey("SaveX"))
        {
            float x = PlayerPrefs.GetFloat("SaveX");
            float y = PlayerPrefs.GetFloat("SaveY");
            transform.position = new Vector2(x, y + 0.2f);

            if (rb != null) rb.linearVelocity = Vector2.zero;
            Debug.Log("🐱 LOAD: Te-am teleportat la ultima salvare!");
        }
        else
        {
            Debug.Log("🆕 NEW GAME: Nu există salvare, începi de la start.");
        }
    }

    void Update()
    {
        if (attackTimer > 0) attackTimer -= Time.deltaTime;

        if (Time.time - lastAttackTime > comboResetTime)
        {
            comboCounter = 0;
        }

        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        if (isGrounded && !wasGrounded)
        {
            canDoubleJump = true;
        }

        if (isGrounded) coyoteTimeCounter = coyoteTime;
        else coyoteTimeCounter -= Time.deltaTime;

        if (jumpBufferCounter > 0) jumpBufferCounter -= Time.deltaTime;

        bool isPressingDown = false;
        if (Keyboard.current != null)
            isPressingDown = Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed;

        if (jumpBufferCounter > 0 && coyoteTimeCounter > 0 && !isPressingDown)
        {
            PerformJump();
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasReleasedThisFrame && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }

        UpdateAnimations();

        HandleRunSound();

        if (attackTimer <= 0)
        {
            if (moveInput.x > 0 && !isFacingRight) Flip();
            else if (moveInput.x < 0 && isFacingRight) Flip();
        }
    }

    void HandleRunSound()
    {
        if (isGrounded && Mathf.Abs(moveInput.x) > 0.1f && !isParrying)
        {
            if (audioSource != null && !audioSource.isPlaying)
            {
                audioSource.clip = runSound;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                if (audioSource.clip == runSound)
                {
                    audioSource.Stop();
                    audioSource.clip = null; 
                }
            }
        }
    }

    void FixedUpdate()
    {
        if (!isParrying)
        {
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
        }
    }

    void UpdateAnimations()
    {
        anim.SetFloat("Speed", Mathf.Abs(moveInput.x));
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetFloat("VerticalVelocity", rb.linearVelocity.y);
    }

    public void UnlockDoubleJump()
    {
        hasDoubleJump = true;
        canDoubleJump = true;
        PlayerPrefs.SetInt("HasDoubleJump", 1);
        PlayerPrefs.Save();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (Keyboard.current != null && (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed))
        {
            return;
        }

        if (value.isPressed)
        {
            if (coyoteTimeCounter > 0)
            {
                jumpBufferCounter = jumpBufferTime;
            }
            else if (hasDoubleJump && canDoubleJump)
            {
                PerformJump();
                canDoubleJump = false;
            }
            else
            {
                jumpBufferCounter = jumpBufferTime;
            }
        }
    }

    void PerformJump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        if (audioSource != null && jumpSound != null)
        {
            audioSource.PlayOneShot(jumpSound, 0.3f);
        }

        jumpBufferCounter = 0;
        coyoteTimeCounter = 0;
    }

    public void OnAttack(InputValue value)
    {
        if (value.isPressed && attackTimer <= 0 && !isParrying)
        {
            Attack();
        }
    }

    public void OnParry(InputValue value)
    {
        if (value.isPressed && !isParrying)
        {
            anim.SetTrigger("Parry");

            if (audioSource != null && parrySound != null)
            {
                audioSource.PlayOneShot(parrySound);
            }

            StartCoroutine(ParryWindow());
        }
    }

    IEnumerator ParryWindow()
    {
        isParrying = true;
        if (spriteRenderer != null) spriteRenderer.color = new Color(0.1f, 0.1f, 0.3f, 1f);
        yield return new WaitForSeconds(0.4f);
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        isParrying = false;
    }

    void Attack()
    {
        attackTimer = attackCooldown;
        lastAttackTime = Time.time;
        comboCounter++;

        if (audioSource != null && swordSwingSound != null)
        {
            audioSource.PlayOneShot(swordSwingSound, 0.5f);
        }

        if (comboCounter % 2 == 1) anim.SetTrigger("Attack1");
        else anim.SetTrigger("Attack2");
    }

    public void DealDamage()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(attackPoint.position, attackSize, 0f, enemyLayers);

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            Enemy enemyScript = enemyCollider.GetComponent<Enemy>();

            if (enemyScript != null)
            {
                if (!enemyScript.isInvincible)
                {
                    if (hitEffectPrefab != null)
                    {
                        Instantiate(hitEffectPrefab, enemyCollider.transform.position, Quaternion.identity);
                    }
                }
                enemyScript.TakeDamage(34);
            }

            MatangoBoss bossScript = enemyCollider.GetComponent<MatangoBoss>();

            if (bossScript != null)
            {
                bossScript.TakeDamage(15);
            }
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPoint.position, attackSize);
    }
}