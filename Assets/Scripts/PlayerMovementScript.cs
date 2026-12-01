using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementScript : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private float move;
    private bool allowJumping = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        move = 0f;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.aKey.isPressed)
            move = -1f;

        if (Keyboard.current.dKey.isPressed)
            move = 1f;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            Jump();

        if (playerCollider != null && playerCollider.IsTouchingLayers())
            allowJumping = true;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            move * speed,
            rb.linearVelocity.y
        );
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }
}
