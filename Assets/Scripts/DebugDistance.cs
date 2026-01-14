using UnityEngine;

public class DebugDistance : MonoBehaviour
{
    public Transform player;
    public Transform attackPoint;

    void Update()
    {
        if (player == null) return;

        float distCenter = Vector2.Distance(transform.position, player.position);

        float distSword = Vector2.Distance(attackPoint.position, player.position);

        float distY = Mathf.Abs(transform.position.y - player.position.y);

        Debug.DrawLine(transform.position, player.position, Color.white);
        Debug.DrawLine(attackPoint.position, player.position, Color.red);

        if (distCenter < 3.0f)
        {
        }
    }
}