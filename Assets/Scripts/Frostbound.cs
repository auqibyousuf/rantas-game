using System.Collections.Generic;
using UnityEngine;

// A Frostbound raider: a person under a frost mask. Breaking the mask frees them.
// Body colour: grey = calm, yellow = about to strike, blue = stunned, green = freed.
[RequireComponent(typeof(CharacterController))]
public class Frostbound : MonoBehaviour
{
    public static readonly List<Frostbound> All = new List<Frostbound>();

    public PlayerCombat player;
    public GameObject mask;
    public int maskStrength = 8;
    public float speed = 3f;
    public float noticeRange = 6f;
    public float strikeRange = 2.2f;
    public float windUpTime = 0.6f;
    public float recoverTime = 0.9f;
    public float stunTime = 2f;

    // Kashmiri lines: to be checked with a native speaker.
    static readonly string[] FreedLines =
    {
        "Freed raider: Ba kati chus?  (Where am I?)",
        "Freed raider: Shukriya...  (Thank you...)",
        "Freed raider: Mye chhu tur.  (I am cold.)"
    };

    enum State { Idle, Chase, WindUp, Recover, Stunned, Held }

    CharacterController body;
    Renderer look;
    State state;
    float timer;
    int strength;
    Vector3 startPosition;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        look = GetComponent<Renderer>();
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
    public bool CanTakedown => state == State.Stunned || strength <= 2;

    public void Hold() => SetState(State.Held, 0f);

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

        body.SimpleMove(walk);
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

    public void TakeHit(int damage)
    {
        // A stunned raider takes double damage: the reward for a parry.
        strength -= state == State.Stunned ? damage * 2 : damage;
        if (strength <= 0) Free();
        else if (state == State.Idle) SetState(State.Chase, 0f);
    }

    public void Free()
    {
        // The broken mask flies off and drops.
        mask.transform.SetParent(null, true);
        mask.AddComponent<BoxCollider>();
        var shard = mask.AddComponent<Rigidbody>();
        shard.AddForce(Vector3.up * 4f - transform.forward * 3f, ForceMode.VelocityChange);
        Object.Destroy(mask, 3f);
        player.Say(FreedLines[Random.Range(0, FreedLines.Length)]);

        look.material.color = Color.green;
        body.enabled = false;
        enabled = false;
    }

    public void ResetFight()
    {
        body.enabled = false;
        transform.position = startPosition;
        body.enabled = true;
        strength = maskStrength;
        SetState(State.Idle, 0f);
    }

    void SetState(State next, float time)
    {
        state = next;
        timer = time;
        look.material.color =
            next == State.WindUp ? Color.yellow :
            next == State.Stunned ? Color.cyan : Color.gray;
    }
}
