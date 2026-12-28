using System.Collections.Generic;
using UnityEngine;

// A Frostbound raider: a person under a frost mask. Breaking the mask frees them.
// Pheran colour: slate = calm, yellow = about to strike, blue = stunned, mustard = freed.
[RequireComponent(typeof(CharacterController))]
public class Frostbound : MonoBehaviour
{
    public static readonly List<Frostbound> All = new List<Frostbound>();

    public PlayerCombat player;
    public GameObject mask;
    public Renderer cloth;        // the pheran; its colour shows the state
    public int maskStrength = 8;
    public float speed = 3f;
    public float noticeRange = 6f;
    public float strikeRange = 2.2f;
    public float windUpTime = 0.6f;
    public float recoverTime = 0.9f;
    public float stunTime = 2f;

    enum State { Idle, Chase, WindUp, Recover, Stunned, Held }

    CharacterController body;
    Renderer look;
    Color calm;
    State state;
    float timer;
    int strength;
    Vector3 startPosition;
    float liftLeft;
    GameObject ice;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        look = cloth != null ? cloth : GetComponent<Renderer>();
        calm = look.material.color;
        startPosition = transform.position;
        strength = maskStrength;
        SetState(State.Idle, 0f);
    }

    // Freed raiders leave this list, so nothing can target them.
    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    public static Frostbound Nearest(Vector3 from, float range)
    {
        Frostbound best = null;
        foreach (var enemy in All)
        {
            float d = Vector3.Distance(from, enemy.transform.position);
            if (d < range) { range = d; best = enemy; }
        }
        return best;
    }

    // Open to a takedown when parried or when the mask is nearly broken.
    // Animation for the raider's state; null means plain standing or walking.
    public string Pose =>
        !enabled ? "Freed" :
        state == State.WindUp || state == State.Recover ? "Slash" :
        state == State.Stunned || state == State.Held ? "Hit" : null;

    public bool CanTakedown => state == State.Stunned || strength <= 2;

    public void Hold()
    {
        liftLeft = 0f;
        SetState(State.Held, 0f);
    }

    void Update()
    {
        Vector3 to = player.transform.position - transform.position;
        to.y = 0f;
        Vector3 walk = Vector3.zero;
        timer -= Time.deltaTime;

        switch (state)
        {
            case State.Idle:
                if (to.magnitude <= noticeRange) SetState(State.Chase, 0f);
                break;
            case State.Chase:
                Face(to);
                if (to.magnitude <= strikeRange * 0.8f) SetState(State.WindUp, windUpTime);
                else walk = to.normalized * speed;
                break;
            case State.WindUp:
                if (timer <= 0f) Strike(to);
                break;
            case State.Held:
                break;
            default:
                if (timer <= 0f) SetState(State.Chase, 0f);
                break;
        }

        if (liftLeft > 0f)
        {
            // Water holds them in the air, then lets them drop.
            if (liftLeft > 1.3f) body.Move(Vector3.up * 6f * Time.deltaTime);
            liftLeft -= Time.deltaTime;
        }
        else body.SimpleMove(walk);
    }

    void Strike(Vector3 to)
    {
        SetState(State.Recover, recoverTime);
        bool close = Mathf.Abs(player.transform.position.y - transform.position.y) < 1.5f;
        if (close && to.magnitude <= strikeRange && Vector3.Angle(transform.forward, to) <= 60f)
            player.ReceiveStrike(this);
    }

    void Face(Vector3 to)
    {
        if (to != Vector3.zero) transform.forward = to.normalized;
    }

    public void Stun() => SetState(State.Stunned, stunTime);
    public void Stun(float time) => SetState(State.Stunned, time);

    public void Lift(float time)
    {
        Stun(time);
        liftLeft = time;
    }

    public void Freeze(float time)
    {
        Stun(time);
        if (ice != null) return;
        ice = KashmirFx.Icicles(transform);
    }

    public void Burn(int damage)
    {
        if (state == State.Held) return;
        strength -= damage;
        if (strength <= 0) Free();
        else if (state == State.Idle) SetState(State.Chase, 0f);
    }

    public void TakeHit(int damage)
    {
        // A stunned raider takes double damage: the reward for a parry.
        strength -= state == State.Stunned ? damage * 2 : damage;
        if (strength <= 0) Free();
        else if (state == State.Idle) SetState(State.Chase, 0f);
    }

    public void Free()
    {
        if (!enabled) return;   // already freed
        liftLeft = 0f;
        Melt();
        var progress = player.GetComponent<Progress>();
        if (progress != null) progress.Freed(name);
        // The broken mask flies off and drops.
        mask.transform.SetParent(null, true);
        mask.AddComponent<BoxCollider>();
        var shard = mask.AddComponent<Rigidbody>();
        shard.AddForce(Vector3.up * 4f - transform.forward * 3f, ForceMode.VelocityChange);
        Object.Destroy(mask, 3f);
        player.Speak("freed_" + Random.Range(1, 4));

        look.material.color = new Color(0.80f, 0.55f, 0.15f);   // warm again
        // Drop back to the ground if freed in mid-air.
        transform.position = new Vector3(transform.position.x, startPosition.y, transform.position.z);
        body.enabled = false;
        enabled = false;
    }

    // Already freed in the saved game: no mask, no fight.
    public void StayFreed()
    {
        mask.SetActive(false);
        look.material.color = new Color(0.80f, 0.55f, 0.15f);
        body.enabled = false;
        enabled = false;
    }

    public void ResetFight()
    {
        liftLeft = 0f;
        body.enabled = false;
        transform.position = startPosition;
        body.enabled = true;
        strength = maskStrength;
        SetState(State.Idle, 0f);
    }

    void SetState(State next, float time)
    {
        state = next;
        if (next != State.Stunned) Melt();
        timer = time;
        look.material.color =
            next == State.WindUp ? Color.yellow :
            next == State.Stunned ? Color.cyan : calm;
    }

    void Melt()
    {
        if (ice != null) Destroy(ice);
    }
}
