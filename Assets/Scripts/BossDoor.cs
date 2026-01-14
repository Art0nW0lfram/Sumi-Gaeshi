using UnityEngine;

public class BossDoor : MonoBehaviour
{
    [Header("Setări")]
    public float moveSpeed = 5f;
    public float closeDistance = 4f;

    private Vector3 openPos;
    private Vector3 closedPos;
    private bool isClosed = false;

    void Start()
    {
        openPos = transform.position;
        closedPos = openPos + Vector3.down * closeDistance;
    }

    void Update()
    {
        Vector3 target = isClosed ? closedPos : openPos;
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
    }

    public void Close()
    {
        isClosed = true;
    }

    public void Open()
    {
        isClosed = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * closeDistance);
    }
}