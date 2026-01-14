using UnityEngine;

public class SimpleTeleport : MonoBehaviour
{
    [Header("Unde te trimite?")]
    public Transform destination;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Teleporting...");
            other.transform.position = destination.position;
        }
    }
}