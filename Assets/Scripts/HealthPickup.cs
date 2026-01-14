using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Identificator Unic (FOARTE IMPORTANT!)")]
    public string pickupID = "Ink_1";

    [Header("Sunet (Optional)")]
    public AudioClip pickupSound;

    void Start()
    {
        if (PlayerPrefs.GetInt(pickupID, 0) == 1)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.UpgradeHealth();

                PlayerPrefs.SetInt(pickupID, 1);
                PlayerPrefs.Save();

                Destroy(gameObject);
            }
        }
    }
}