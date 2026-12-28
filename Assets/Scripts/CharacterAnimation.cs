using UnityEngine;

// Plays the right animation for what a character is doing. Downloaded models use
// their clips; code-built figures swing their joints. States: Idle, Run, Jump, Slash, Parry, Dodge, Hit, Freed.
public class CharacterAnimation : MonoBehaviour
{
    Animator animator;
    PlayerController controller;
    PlayerCombat combat;
    Frostbound raider;
    Vector3 last;
    string playing;
    Transform figure, legL, legR, armL, armR;
    float stride;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        controller = GetComponent<PlayerController>();
        combat = GetComponent<PlayerCombat>();
        raider = GetComponent<Frostbound>();
        last = transform.position;

        figure = transform.Find("Figure");
        if (figure == null) return;
        legL = figure.Find("LegL");
        legR = figure.Find("LegR");
        armL = figure.Find("ArmL");
        armR = figure.Find("ArmR");
    }

    void Update()
    {
        if (animator == null && figure == null) return;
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
            else if (controller.IsWallRunning) state = key = "Run";
            else if (!controller.IsGrounded) state = key = "Jump";
        }

        if (animator == null)
        {
            Swing(state);
            return;
        }
        if (key == playing) return;
        playing = key;
        if (!animator.HasState(0, Animator.StringToHash(state))) state = "Idle";
        animator.CrossFadeInFixedTime(state, 0.08f, 0, 0f);
    }

    // Joint angles for the code-built figures. Negative pitch swings forward.
    void Swing(string state)
    {
        float leftLeg = 0f, rightLeg = 0f, leftArm = 0f, rightArm = 0f, lean = 0f;
        float breathe = Mathf.Sin(Time.time * 2f) * 3f;

        switch (state)
        {
            case "Run":
                stride += Time.deltaTime * 11f;
                leftLeg = Mathf.Sin(stride) * 38f;
                rightLeg = -leftLeg;
                leftArm = -leftLeg;
                rightArm = leftLeg;
                lean = 8f;
                break;
            case "Slash": leftArm = -55f; rightArm = -100f; lean = 12f; break;
            case "Parry": leftArm = rightArm = -85f; lean = -5f; break;
            case "Jump": leftLeg = -35f; rightLeg = 20f; leftArm = rightArm = -40f; break;
            case "Dodge": leftLeg = -30f; rightLeg = 30f; leftArm = rightArm = 45f; lean = 32f; break;
            case "Hit": leftArm = rightArm = 25f; lean = -14f; break;
            case "Freed": lean = 14f; leftArm = rightArm = breathe; break;
            default: leftArm = rightArm = breathe; break;
        }

        Turn(legL, leftLeg);
        Turn(legR, rightLeg);
        Turn(armL, leftArm);
        Turn(armR, rightArm);
        Turn(figure, lean);
    }

    static void Turn(Transform joint, float pitch)
    {
        if (joint == null) return;
        joint.localRotation = Quaternion.Slerp(joint.localRotation, Quaternion.Euler(pitch, 0f, 0f), 18f * Time.deltaTime);
    }
}
