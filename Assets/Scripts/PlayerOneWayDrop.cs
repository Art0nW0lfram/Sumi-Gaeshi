using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class PlayerOneWayDrop : MonoBehaviour
{
    private GameObject currentOneWayPlatform;
    private Collider2D playerCollider;

    private bool isDropping = false;

    void Start()
    {
        playerCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (Keyboard.current == null || isDropping) return;

        bool isPressingDown = Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed;
        bool isPressingJump = Keyboard.current.spaceKey.wasPressedThisFrame;

        if (isPressingDown && isPressingJump)
        {
            if (currentOneWayPlatform != null)
            {
                StartCoroutine(DisableCollisionFast());
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDropping) return;

        if (collision.gameObject.layer == LayerMask.NameToLayer("Platform"))
        {
            currentOneWayPlatform = collision.gameObject;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject == currentOneWayPlatform && !isDropping)
        {
            currentOneWayPlatform = null;
        }
    }

    private IEnumerator DisableCollisionFast()
    {
        isDropping = true; 

        Collider2D platformCollider = currentOneWayPlatform.GetComponent<CompositeCollider2D>();
        if (platformCollider == null) platformCollider = currentOneWayPlatform.GetComponent<Collider2D>();

        if (platformCollider != null)
        {
            Physics2D.IgnoreCollision(playerCollider, platformCollider, true);

            yield return new WaitForSeconds(0.4f);

            Physics2D.IgnoreCollision(playerCollider, platformCollider, false);
        }

        currentOneWayPlatform = null;
        isDropping = false;
    }
}