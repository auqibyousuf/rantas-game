using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float jumpHeight = 1.6f;
    public float gravity = -25f;
    public float dodgeSpeed = 16f;
    public float dodgeTime = 0.22f;
    public float dodgeCooldown = 0.5f;

    public bool IsGrounded => body.isGrounded;
    public bool IsDodging => dodgeLeft > 0f;

    // Set during a takedown, when PlayerCombat moves the player itself.
    public bool Locked { get; set; }
    public float SpeedBoost { get; set; } = 1f;

    CharacterController body;
    float fallSpeed;
    float dodgeLeft;
    float nextDodge;
    Vector3 dodgeDirection;
    Vector3 startPosition;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        startPosition = transform.position;
    }

    void Update()
    {
        if (transform.position.y < -10f) Respawn();

        var k = Keyboard.current;
        if (k == null) return;

        if (Locked)
        {
            fallSpeed = 0f;
            dodgeLeft = 0f;
            return;
        }

        float x = (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0);
        float z = (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0);
        Vector3 move = Vector3.ClampMagnitude(new Vector3(x, 0, z), 1f);
        // W moves the way the camera looks.
        if (Camera.main != null)
            move = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y, 0f) * move;
        float speed = (k.leftShiftKey.isPressed ? runSpeed : walkSpeed) * SpeedBoost;

        if (body.isGrounded)
        {
            fallSpeed = -2f;
            if (k.spaceKey.wasPressedThisFrame)
                fallSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        fallSpeed += gravity * Time.deltaTime;

        if ((k.fKey.wasPressedThisFrame || k.lKey.wasPressedThisFrame) && Time.time >= nextDodge)
        {
            dodgeDirection = move != Vector3.zero ? move.normalized : transform.forward;
            dodgeLeft = dodgeTime;
            nextDodge = Time.time + dodgeCooldown;
        }

        Vector3 flat = move * speed;
        if (IsDodging)
        {
            dodgeLeft -= Time.deltaTime;
            flat = dodgeDirection * dodgeSpeed;
            transform.forward = dodgeDirection;
        }
        else if (move != Vector3.zero) transform.forward = move;

        body.Move((flat + Vector3.up * fallSpeed) * Time.deltaTime);
    }

    public void Nudge(Vector3 step) => body.Move(step);

    public void SetCheckpoint(Vector3 position) => startPosition = position;

    public void Respawn()
    {
        // A CharacterController must be off while we teleport it.
        body.enabled = false;
        transform.position = startPosition;
        body.enabled = true;
        fallSpeed = 0f;
        dodgeLeft = 0f;
    }
}
