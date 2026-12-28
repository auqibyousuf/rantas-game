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
    public float hookRange = 20f;
    public float hookSpeed = 20f;
    public float wallRunSpeed = 9f;
    public float wallRunTime = 1.1f;

    public bool IsHooking => hookTarget != null;
    public bool IsWallRunning { get; private set; }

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
    HookPoint hookTarget;
    Vector3 hookFrom;
    float hookClock;
    float wallClock;
    int wallSide;           // the same side cannot be used twice before landing
    Vector3 wallNormal;
    float pushLeft;         // moving away after jumping off a wall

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

        if (IsHooking)
        {
            Pull();
            return;
        }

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
        if (k.gKey.wasPressedThisFrame && StartHook()) return;
        float speed = (k.leftShiftKey.isPressed ? runSpeed : walkSpeed) * SpeedBoost;

        if (body.isGrounded)
        {
            wallSide = 0;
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

        WallRun(k, move, ref flat);
        if (pushLeft > 0f)
        {
            pushLeft -= Time.deltaTime;
            flat += wallNormal * 6f;
        }
        body.Move((flat + Vector3.up * fallSpeed) * Time.deltaTime);
    }

    bool StartHook()
    {
        if (Camera.main == null) return false;
        var target = HookPoint.Best(transform.position, Camera.main.transform, hookRange);
        if (target == null) return false;

        hookTarget = target;
        hookFrom = transform.position;
        hookClock = 0f;
        IsWallRunning = false;
        dodgeLeft = 0f;
        body.enabled = false;       // swing over ledges instead of catching on them
        Vector3 to = target.transform.position - hookFrom;
        to.y = 0f;
        if (to != Vector3.zero) transform.forward = to.normalized;
        return true;
    }

    void Pull()
    {
        hookClock += Time.deltaTime;
        Vector3 end = hookTarget.transform.position;
        float duration = Mathf.Max(0.25f, Vector3.Distance(hookFrom, end) / hookSpeed);
        float t = Mathf.Clamp01(hookClock / duration);
        // A rising arc, so the hero comes down onto the ledge.
        transform.position = Vector3.Lerp(hookFrom, end, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 1.2f;
        if (t < 1f) return;

        hookTarget = null;
        body.enabled = true;
        fallSpeed = 3f;
        wallSide = 0;
    }

    // Jump beside a wall while holding forward to run along it. Space jumps off.
    void WallRun(Keyboard k, Vector3 move, ref Vector3 flat)
    {
        if (!IsWallRunning)
        {
            if (body.isGrounded || move == Vector3.zero || !k.wKey.isPressed || IsDodging) return;
            int side = FindWall(out var normal);
            if (side == 0 || side == wallSide) return;
            IsWallRunning = true;
            wallSide = side;
            wallNormal = normal;
            wallClock = 0f;
            fallSpeed = 1.5f;
        }

        wallClock += Time.deltaTime;
        bool stillThere = Physics.Raycast(transform.position, -wallNormal, 1.3f, ~0, QueryTriggerInteraction.Ignore);
        if (k.spaceKey.wasPressedThisFrame && wallClock > 0.1f)
        {
            fallSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
            pushLeft = 0.25f;
            EndWallRun();
            return;
        }
        if (!stillThere || wallClock > wallRunTime || body.isGrounded || !k.wKey.isPressed)
        {
            EndWallRun();
            return;
        }

        fallSpeed = Mathf.Lerp(1.5f, -3f, wallClock / wallRunTime);    // slowly sinking
        Vector3 along = Vector3.ProjectOnPlane(transform.forward, wallNormal);
        along.y = 0f;
        along.Normalize();
        transform.forward = along;
        flat = along * wallRunSpeed - wallNormal;                      // press into the wall
    }

    void EndWallRun() => IsWallRunning = false;

    // -1 wall on the left, 1 on the right, 0 none.
    int FindWall(out Vector3 normal)
    {
        foreach (int side in new[] { 1, -1 })
            if (Physics.Raycast(transform.position, transform.right * side, out var hit, 1.2f, ~0, QueryTriggerInteraction.Ignore)
                && Mathf.Abs(hit.normal.y) < 0.2f && !(hit.collider is CharacterController))
            {
                normal = hit.normal;
                return side;
            }
        normal = Vector3.zero;
        return 0;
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
        hookTarget = null;
        IsWallRunning = false;
        pushLeft = 0f;
    }

    // Marks the ring that G would use.
    void OnGUI()
    {
        var view = Camera.main;
        if (view == null || IsHooking) return;
        var target = HookPoint.Best(transform.position, view.transform, hookRange);
        if (target == null) return;
        Vector3 at = view.WorldToScreenPoint(target.transform.position);
        if (at.z > 0f) GUI.Box(new Rect(at.x - 30f, Screen.height - at.y - 12f, 60f, 24f), "G: Hook");
    }
}
