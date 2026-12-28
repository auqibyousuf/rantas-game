using UnityEngine;

// Plays the right animation for what a character is doing.
// Animation states are named after their files: Idle, Run, Jump, Slash, Parry, Dodge, Hit, Freed.
public class CharacterAnimation : MonoBehaviour
{
    Animator animator;
    PlayerController controller;
    PlayerCombat combat;
    Frostbound raider;
    Vector3 last;
    string playing;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        controller = GetComponent<PlayerController>();
        combat = GetComponent<PlayerCombat>();
        raider = GetComponent<Frostbound>();
        last = transform.position;
    }

    void Update()
    {
        if (animator == null) return;
        Vector3 moved = transform.position - last;
        last = transform.position;
        moved.y = 0f;
        bool running = Time.deltaTime > 0f && moved.magnitude / Time.deltaTime > 0.5f;

        string state = running ? "Run" : "Idle";
        string key = state;
        if (raider != null)
        {
            string pose = raider.Pose;
            if (pose != null) state = key = pose;
        }
        else if (controller != null)
        {
            if (controller.IsDodging) state = key = "Dodge";
            else if (combat.ComboStep > 0) { state = "Slash"; key = "Slash" + combat.ComboStep; }
            else if (combat.Parrying) state = key = "Parry";
            else if (combat.InTakedown) state = key = "Slash";
            else if (!controller.IsGrounded) state = key = "Jump";
        }

        if (key == playing) return;
        playing = key;
        if (!animator.HasState(0, Animator.StringToHash(state))) state = "Idle";
        animator.CrossFadeInFixedTime(state, 0.08f, 0, 0f);
    }
}
