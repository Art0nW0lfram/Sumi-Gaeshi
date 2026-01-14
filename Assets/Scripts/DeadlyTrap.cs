using UnityEngine;

public class DeadlyTrap : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                Debug.Log("Jucătorul a căzut în țepi!");

                playerHealth.TakeDamage(9999, this.gameObject);
            }
        }
    }
}