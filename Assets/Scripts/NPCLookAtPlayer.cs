using UnityEngine;

public class NPCLookAtPlayer : MonoBehaviour
{
    public Transform player;       
    private SpriteRenderer sprite; 

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (player == null) return;

        if (player.position.x > transform.position.x)
        {
            sprite.flipX = false;
        }
        else
        {
            sprite.flipX = true;
        }
    }
}