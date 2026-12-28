using UnityEngine;
using UnityEngine.InputSystem;

// The hero's magic.
//  Q  Noor          - one power for every weapon; its form follows the weapon.
//                     Limit: a shared meter, filled by hits, parries and springs.
//  R  Chinar Weight - float like a leaf, slam like a boulder. Limit: 8 s rest.
// Both are unlocked here for testing; in the story they are earned.
[RequireComponent(typeof(PlayerController), typeof(PlayerCombat))]
public class PlayerMagic : MonoBehaviour
{
    public Transform spring;
    public float noorCost = 34f;
    public float slamRadius = 4.5f;
    public float slamRest = 8f;

    public bool Busy => slamClock >= 0f;

    static readonly Color Water = new Color(0.2f, 0.6f, 1f);
    static readonly Color Ember = new Color(1f, 0.45f, 0.05f);
    static readonly Color Frost = new Color(0.7f, 0.95f, 1f);
    static readonly Color Steel = new Color(0.75f, 0.83f, 0.88f);
    static readonly Color Chinar = new Color(0.85f, 0.3f, 0.08f);

    PlayerController controller;
    PlayerCombat combat;
    float noor = 100f;
    float nextSlam;
    float slamClock = -1f;
    Transform ring;
    float ringClock;
    float ringRadius;
    float glowLeft;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        combat = GetComponent<PlayerCombat>();
    }

    public void Gain(float amount) => noor = Mathf.Min(100f, noor + amount);

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;

        if (spring != null && Flat(spring.position - transform.position) < 1.5f) noor = 100f;

        bool free = !Busy && !combat.InTakedown && !controller.IsDodging;
        if (free && k.qKey.wasPressedThisFrame) CastNoor();
        else if (free && k.rKey.wasPressedThisFrame && Time.time >= nextSlam) StartSlam();

        if (Busy) Slam();
        GrowRing();

        if (glowLeft > 0f)
        {
            glowLeft -= Time.deltaTime;
            if (glowLeft <= 0f) Glow(Steel);
        }
    }

    void CastNoor()
    {
        if (noor < noorCost)
        {
            combat.Say("Noor is low. Land hits, parry, or find a spring.");
            return;
        }
        noor -= noorCost;
        glowLeft = 0.5f;

        switch (combat.Weapon)
        {
            case 0: // Oar blades: a wide wave of water.
                combat.Say("Noor of Water:  Poen, wath!  (Water, rise!)");
                Glow(Water);
                Line(Water, new Vector3(2.5f, 0.7f, 0.4f), 8f, 25f, 2, 2f);
                break;
            case 1: // Ember sickles: a ring of fire around the hero.
                combat.Say("Noor of Fire:  Naar, wath!  (Fire, rise!)");
                Glow(Ember);
                Burst(Ember, 3.8f, 3, 1f);
                break;
            default: // Ice bow: a long frost lance with a long freeze.
                combat.Say("Noor of Snow:  Sheen, wath!  (Snow, rise!)");
                Glow(Frost);
                Line(Frost, new Vector3(0.25f, 0.25f, 2.5f), 14f, 10f, 1, 3.5f);
                break;
        }
    }

    void Line(Color color, Vector3 size, float range, float angle, int damage, float stun)
    {
        Vector3 forward = combat.Aim(range);
        Flyer.Launch(transform.position + forward, forward, color, size, 24f, range);
        foreach (var enemy in Frostbound.All.ToArray())
        {
            Vector3 to = enemy.transform.position - transform.position;
            if (Mathf.Abs(to.y) > 1.5f) continue;
            to.y = 0f;
            if (to.magnitude <= range && Vector3.Angle(forward, to) <= angle) Strike(enemy, damage, stun);
        }
    }

    void Burst(Color color, float radius, int damage, float stun)
    {
        if (ring != null) Destroy(ring.gameObject);
        ring = Flyer.Shape(PrimitiveType.Cylinder, color, new Vector3(1f, 0.05f, 1f)).transform;
        ring.position = transform.position + Vector3.down * 0.9f;
        ringClock = 0f;
        ringRadius = radius;

        foreach (var enemy in Frostbound.All.ToArray())
        {
            Vector3 to = enemy.transform.position - transform.position;
            if (Mathf.Abs(to.y) <= 2f && Flat(to) <= radius) Strike(enemy, damage, stun);
        }
    }

    void StartSlam()
    {
        slamClock = 0f;
        nextSlam = Time.time + slamRest;
        controller.Locked = true;
        combat.Say("Chinar Weight:  Bonyi panuk haar!  (Fall of the chinar leaf!)");
        Glow(Chinar);
    }

    void Slam()
    {
        slamClock += Time.deltaTime;
        float speed = slamClock < 0.3f ? 8f : slamClock < 0.6f ? 0f : -22f;
        controller.Nudge(Vector3.up * speed * Time.deltaTime);
        if (slamClock < 0.6f || (!controller.IsGrounded && slamClock < 2f)) return;

        slamClock = -1f;
        controller.Locked = false;
        glowLeft = 0.3f;

        Burst(Chinar, slamRadius, 2, 2f);
    }

    // Damage, then stun whoever is still masked so a takedown can follow.
    static void Strike(Frostbound enemy, int damage, float stun)
    {
        enemy.TakeHit(damage);
        if (enemy.enabled) enemy.Stun(stun);
    }

    void GrowRing()
    {
        if (ring == null) return;
        ringClock += Time.deltaTime;
        float size = Mathf.Lerp(1f, ringRadius * 2f, ringClock / 0.3f);
        ring.localScale = new Vector3(size, 0.05f, size);
        if (ringClock >= 0.3f) Destroy(ring.gameObject);
    }

    static float Flat(Vector3 v)
    {
        v.y = 0f;
        return v.magnitude;
    }

    void Glow(Color color)
    {
        if (combat.blades == null) return;
        foreach (var part in combat.blades.GetComponentsInChildren<Renderer>())
            if (part.name == "Edge") part.material.color = color;
    }

    void OnGUI()
    {
        float rest = Mathf.Max(0f, nextSlam - Time.time);
        GUI.Box(new Rect(10, 64, 420, 26),
            "Q: Noor " + Mathf.RoundToInt(noor) + "%" +
            "    R: Chinar Weight " + (rest > 0f ? Mathf.CeilToInt(rest) + " s" : "ready"));
    }
}
