using UnityEngine;

public class MusicTrigger : MonoBehaviour
{
    [Header("Cine cântă acum?")]
    public AudioSource musicPlayer; 

    [Header("Ce melodie băgăm?")]
    public AudioClip bossMusic;

    private bool hasTriggered = false; 

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            if (musicPlayer != null && bossMusic != null)
            {
                hasTriggered = true; 

                musicPlayer.Stop();

                musicPlayer.clip = bossMusic;

                musicPlayer.Play();

            }
        }
    }
}