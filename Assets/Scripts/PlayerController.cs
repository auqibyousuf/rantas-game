using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float jumpHeight = 1.6f;
    public float gravity = -25f;

    CharacterController body;
    float fallSpeed;

    void Awake() => body = GetComponent<CharacterController>();

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;

        float x = (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0);
        float z = (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0);
        Vector3 move = Vector3.ClampMagnitude(new Vector3(x, 0, z), 1f);
        float speed = k.leftShiftKey.isPressed ? runSpeed : walkSpeed;

        if (body.isGrounded)
        {
            fallSpeed = -2f;
            if (k.spaceKey.wasPressedThisFrame)
                fallSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        fallSpeed += gravity * Time.deltaTime;

        if (move != Vector3.zero) transform.forward = move;
        body.Move((move * speed + Vector3.up * fallSpeed) * Time.deltaTime);
    }
}
