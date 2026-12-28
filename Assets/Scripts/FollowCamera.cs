using UnityEngine;
using UnityEngine.InputSystem;

// Third-person camera: sits behind the hero and turns with the mouse.
// Click the game to capture the mouse; press Esc to free it.
public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5.5f;
    public float height = 1.2f;          // look at the shoulders, not the feet
    public float sensitivity = 0.12f;    // degrees per mouse pixel
    public float lowest = -10f;
    public float highest = 60f;

    float yaw;
    float pitch = 16f;
    float shake;

    public void Shake(float amount) => shake = Mathf.Max(shake, amount);

    void Start()
    {
        if (target != null) yaw = target.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (target == null) return;
        var mouse = Mouse.current;
        var keys = Keyboard.current;

        if (keys != null && keys.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 moved = mouse.delta.ReadValue();
            yaw += moved.x * sensitivity;
            pitch = Mathf.Clamp(pitch - moved.y * sensitivity, lowest, highest);
        }

        Vector3 pivot = target.position + Vector3.up * height;
        Quaternion look = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 back = look * Vector3.back;

        // Come closer if a wall or the ground is in the way. Characters are ignored.
        float reach = distance;
        foreach (var hit in Physics.SphereCastAll(pivot, 0.25f, back, distance, ~0, QueryTriggerInteraction.Ignore))
            if (hit.distance > 0f && !(hit.collider is CharacterController))
                reach = Mathf.Min(reach, hit.distance);

        transform.SetPositionAndRotation(pivot + back * reach, look);
        if (shake > 0f)
        {
            transform.position += Random.insideUnitSphere * shake * 0.3f;
            shake -= Time.deltaTime * 2f;
        }
    }
}
