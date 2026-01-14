using UnityEngine;
using UnityEngine.InputSystem;

public class SavePoint : MonoBehaviour
{
    private bool playerIsClose = false;
    private PlayerHealth playerScript;

    [Header("Audio")]
    public AudioSource audioSource; 
    public AudioClip meowSound;  

    void Start()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (playerIsClose && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SaveGame();
        }
    }

    void SaveGame()
    {
        Debug.Log("--- JOC SALVAT ---");

        if (audioSource != null && meowSound != null)
        {
            audioSource.PlayOneShot(meowSound);
        }

        if (playerScript != null)
        {
            playerScript.currentHealth = playerScript.maxHealth;
            playerScript.isDead = false;

            if (playerScript.healthUI != null) playerScript.healthUI.UpdateBar();
            if (playerScript.OnHealthChanged != null) playerScript.OnHealthChanged.Invoke(playerScript.currentHealth, playerScript.maxHealth);

            PlayerPrefs.SetFloat("SaveX", playerScript.transform.position.x);
            PlayerPrefs.SetFloat("SaveY", playerScript.transform.position.y);
            PlayerPrefs.SetInt("HasSave", 1);
            PlayerPrefs.Save();

            Debug.Log("Joc Salvat! Locație: " + playerScript.transform.position);
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.RespawnAllEnemies();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerIsClose = true;
            playerScript = collision.GetComponent<PlayerHealth>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerIsClose = false;
            playerScript = null;
        }
    }
}