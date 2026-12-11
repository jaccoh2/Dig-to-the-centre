using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class PlayerAbilities : MonoBehaviour
{
    public int jetpackLevel;
    public int lampLevel;
    public bool canTeleport;

    public Light2D lamp;
    public Light2D globalLight;
    public Transform surface;
    public float darkDepth = 30f;

    private Rigidbody2D rb;
    private Vector3 spawnPoint;
    private bool flying;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnPoint = transform.position;
    }

    void Update()
    {
        UpdateLight();

        if (Keyboard.current == null)
            return;

        flying = jetpackLevel > 0 && Keyboard.current.spaceKey.isPressed;

        if (canTeleport && Keyboard.current.tKey.wasPressedThisFrame)
            Teleport();
    }

    void FixedUpdate()
    {
        if (!flying)
            return;

        float flySpeed = 2f + jetpackLevel * 1.5f;

        if (rb.linearVelocity.y < flySpeed)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, flySpeed);
    }

    void Teleport()
    {
        transform.position = spawnPoint;
        rb.linearVelocity = Vector2.zero;
        HUD.ShowMessage("Teleported home");
    }

    void UpdateLight()
    {
        float depth = Mathf.Max(0f, surface.position.y - transform.position.y);
        globalLight.intensity = Mathf.Lerp(1f, 0.08f, depth / darkDepth);
        lamp.pointLightOuterRadius = 2.5f + lampLevel * 1.5f;
    }
}
