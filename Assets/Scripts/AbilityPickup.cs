using UnityEngine;

public class AbilityPickup : MonoBehaviour
{
    [Header("Setări")]
    public string abilityName = "DoubleJump";

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null)
            {
                player.UnlockDoubleJump();
            }

            if (FanUI.instance != null)
            {
                FanUI.instance.ShowFan();
            }
            else
            {
                Debug.LogError("FanUI nu a fost găsit! Asigură-te că Fan_Icon e în Canvas și are scriptul FanUI.");
            }

            Destroy(gameObject);
        }
    }
}