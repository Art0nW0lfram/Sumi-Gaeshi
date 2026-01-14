using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [Header("Setări Viață")]
    public int maxHealth = 3;
    public int currentHealth;
    public bool isDead = false;

    [Header("AUDIO")]
    public AudioSource audioSource; 
    public AudioClip hurtSound;
    public AudioClip deathSound;

    [Header("UI Reference")]
    public HealthUI healthUI;

    public UnityEvent<int, int> OnHealthChanged;

    private Animator anim;
    private PlayerController movementScript;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    void Start()
    {
        maxHealth = PlayerPrefs.GetInt("MaxHealth", 3);
        currentHealth = maxHealth;
        isDead = false;

        anim = GetComponent<Animator>();
        movementScript = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (PlayerPrefs.HasKey("HasSave"))
        {
            float x = PlayerPrefs.GetFloat("SaveX");
            float y = PlayerPrefs.GetFloat("SaveY");
            transform.position = new Vector2(x, y + 0.2f);
        }

        if (OnHealthChanged != null) OnHealthChanged.Invoke(currentHealth, maxHealth);
        if (healthUI != null) healthUI.InitBar();
    }

    public void TakeDamage(int damage, GameObject attacker)
    {
        if (isDead) return;

        if (movementScript != null && movementScript.isParrying)
        {
            if (attacker != null)
            {
                Enemy enemyScript = attacker.GetComponent<Enemy>();
                if (enemyScript != null) enemyScript.BreakDefense();

                MatangoBoss bossScript = attacker.GetComponent<MatangoBoss>();
                if (bossScript != null) bossScript.TakeParry();
            }
            return;
        }

        currentHealth -= damage;

        if (audioSource != null && hurtSound != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }

        if (OnHealthChanged != null) OnHealthChanged.Invoke(currentHealth, maxHealth);
        if (healthUI != null) healthUI.UpdateBar();

        anim.SetTrigger("Hurt");

        if (currentHealth <= 0)
        {
            if (damage > 10) Die(0.2f); 
            else Die(2f);
        }
    }

    public void UpgradeHealth()
    {
        if (maxHealth < 5)
        {
            maxHealth++;
            PlayerPrefs.SetInt("MaxHealth", maxHealth);
            PlayerPrefs.Save();
            currentHealth = maxHealth;
            if (healthUI != null) healthUI.InitBar();
        }
    }

    void Die(float timeToWait)
    {
        if (isDead) return;
        isDead = true;

        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        }

        anim.SetTrigger("Death");

        if (movementScript != null) movementScript.enabled = false;

        if (rb.bodyType != RigidbodyType2D.Static)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
        }
        Invoke("RestartLevel", timeToWait);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    [ContextMenu("Reset Save Data")]
    public void ResetSave()
    {
        PlayerPrefs.DeleteKey("MaxHealth");
        PlayerPrefs.DeleteKey("SaveX");
        PlayerPrefs.DeleteKey("SaveY");
        PlayerPrefs.DeleteKey("HasSave");
        Debug.Log("Memoria stearsa complet!");
    }
}