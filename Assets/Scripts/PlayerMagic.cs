using UnityEngine;
using UnityEngine.InputSystem;

// The hero's magic. Its form follows the weapon in hand:
//  oar blades     = Dal water: lotus blooms and lifts raiders.
//  ember sickles  = kangri fire: fire pots burn the ground.
//  ice bow        = Chillai Kalan: snowfall and icicles.
//  Awakening circles the hero with chinar leaves.
//  Tap Q   - Noor cast. Costs part of the bar.
//  Hold Q  - Noor Awakening. Needs a full bar; lasts 8 s and ends in a great blast.
//  R       - Chinar Weight: float like a leaf, slam like a boulder. 8 s rest.
// All unlocked here for testing; in the story they are earned.
[RequireComponent(typeof(PlayerController), typeof(PlayerCombat))]
public class PlayerMagic : MonoBehaviour
{
    public Transform spring;
    public float noorCost = 34f;
    public float holdTime = 0.5f;
    public float awakenTime = 8f;
    public float awakenSpeed = 1.35f;
    public float slamRadius = 4.5f;
    public float slamRest = 8f;

    public bool Busy => slamClock >= 0f;
    public bool Awakened => awakenLeft > 0f;

    static readonly Color Water = new Color(0.2f, 0.6f, 1f);
    static readonly Color Ember = new Color(1f, 0.45f, 0.05f);
    static readonly Color Frost = new Color(0.7f, 0.95f, 1f);
    static readonly Color Steel = new Color(0.75f, 0.83f, 0.88f);
    static readonly Color Chinar = new Color(0.85f, 0.3f, 0.08f);

    PlayerController controller;
    PlayerCombat combat;
    FollowCamera view;
    Renderer body;
    Color bodyColor;
    Light aura;
    Transform halo;

    float noor = 100f;
    float qHeld = -1f;     // seconds Q has been down, -1 = not held
    float awakenLeft;
    float nextAwakenCast;
    float nextSlam;
    float slamClock = -1f;
    float glowLeft;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        combat = GetComponent<PlayerCombat>();
        body = combat.cloth != null ? combat.cloth : GetComponent<Renderer>();
        bodyColor = body.material.color;
        aura = gameObject.AddComponent<Light>();
        aura.type = LightType.Point;
        aura.range = 9f;
        aura.intensity = 4f;
        aura.enabled = false;
    }

    void Start()
    {
        if (Camera.main != null) view = Camera.main.GetComponent<FollowCamera>();
    }

    public void Gain(float amount)
    {
        if (!Awakened) noor = Mathf.Min(100f, noor + amount);
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;

        if (spring != null && Flat(spring.position - transform.position) < 1.5f) Gain(100f);

        bool free = !Busy && !combat.InTakedown && !controller.IsDodging;
        ReadQ(k, free);
        if (free && k.rKey.wasPressedThisFrame && Time.time >= nextSlam) StartSlam();
        if (Busy) Slam();

        if (Awakened)
        {
            aura.color = Element;
            if (halo != null) halo.Rotate(0f, 260f * Time.deltaTime, 0f, Space.World);
            Glow(Element);
            body.material.color = Color.Lerp(bodyColor, Element, 0.6f + 0.4f * Mathf.Sin(Time.time * 12f));
            awakenLeft = Mathf.Max(0.001f, awakenLeft - Time.deltaTime);
            // The last blast waits until the hero's hands are free.
            if (awakenLeft <= 0.001f && !Busy && !combat.InTakedown) FinishAwakening();
        }
        else if (glowLeft > 0f)
        {
            glowLeft -= Time.deltaTime;
            if (glowLeft <= 0f) Glow(Steel);
        }
    }

    void ReadQ(Keyboard k, bool free)
    {
        if (k.qKey.wasPressedThisFrame) qHeld = 0f;
        if (qHeld < 0f) return;
        qHeld += Time.deltaTime;

        if (free && !Awakened && noor >= 100f && qHeld >= holdTime)
        {
            qHeld = -1f;
            Awaken();
        }
        else if (!k.qKey.isPressed)
        {
            qHeld = -1f;
            if (free) Cast();
        }
    }

    Color Element => combat.Weapon == 0 ? Water : combat.Weapon == 1 ? Ember : Frost;

    void Awaken()
    {
        noor = 0f;
        awakenLeft = awakenTime;
        controller.SpeedBoost = awakenSpeed;
        aura.enabled = true;
        halo = KashmirFx.LeafHalo(transform);
        combat.Say("Noor Awakening:  Noor, wath!  (Light, rise!)");
        Burst(Color.white, 4f, 1, false);
        Shake(0.5f);
    }

    void FinishAwakening()
    {
        Color color = Element;
        EndAwakening();
        combat.Say("Toofan!  (The storm!)");
        Burst(color, 7f, 3, true);
        KashmirFx.Leaves(transform.position, 70, 8f);   // the chinar storm
        Shake(0.8f);
    }

    public void EndAwakening()
    {
        awakenLeft = 0f;
        qHeld = -1f;
        controller.SpeedBoost = 1f;
        aura.enabled = false;
        if (halo != null) Destroy(halo.gameObject);
        body.material.color = bodyColor;
        Glow(Steel);
    }

    // Every slash throws the element while Awakened.
    public void SlashMagic()
    {
        if (!Awakened) return;
        if (combat.Weapon == 1) Burst(Ember, 3.8f, 1, false);
        else if (combat.Weapon == 0) Line(Water, new Vector3(1.6f, 0.4f, 0.3f), 7f, 30f, 1, false);
        else Line(Frost, new Vector3(0.3f, 0.3f, 2f), 13f, 14f, 1, false);
    }

    void Cast()
    {
        if (Awakened)
        {
            if (Time.time < nextAwakenCast) return;
            nextAwakenCast = Time.time + 1.2f;   // free while Awakened, but not spammed
        }
        else if (noor < noorCost)
        {
            combat.Say("Noor is low. Land hits, parry, or find a spring.");
            return;
        }
        else
        {
            noor -= noorCost;
            glowLeft = 0.5f;
        }

        Glow(Element);
        Shake(0.25f);
        float power = Awakened ? 1.4f : 1f;
        switch (combat.Weapon)
        {
            case 0:
                combat.Say("Pamposh of the Dal:  Poen, wath!  (Water, rise!)");
                Line(Water, new Vector3(2.5f, 1.2f, 0.5f) * power, 8f * power, 30f, 2, true);
                break;
            case 1:
                combat.Say("Kangri Fire:  Naar, wath!  (Fire, rise!)");
                Burst(Ember, 3.8f * power, 3, true);
                break;
            default:
                combat.Say("Chillai Kalan:  Sheen, wath!  (Snow, rise!)");
                Line(Frost, new Vector3(0.5f, 0.5f, 3f) * power, 14f, 12f * power, 1, true);
                break;
        }
    }

    void Line(Color color, Vector3 size, float range, float angle, int damage, bool special)
    {
        Vector3 forward = combat.Aim(range);
        Flyer.Launch(transform.position + forward, forward, color, size, 24f, range);
        Vector3 ground = transform.position + Vector3.down * 0.95f;
        for (float along = 2f; along <= range; along += 3f)
        {
            if (combat.Weapon == 0) KashmirFx.Lotus(ground + forward * along, special ? 1f : 0.6f);
            else KashmirFx.Snowfall(ground + forward * along, special ? 14 : 5, 1.5f);
        }
        foreach (var enemy in Frostbound.All.ToArray())
        {
            Vector3 to = enemy.transform.position - transform.position;
            if (Mathf.Abs(to.y) > 2.5f) continue;
            to.y = 0f;
            if (to.magnitude <= range && Vector3.Angle(forward, to) <= angle) Strike(enemy, damage, special);
        }
    }

    void Burst(Color color, float radius, int damage, bool special)
    {
        Ring.Spread(transform.position + Vector3.down * 0.9f, color, radius);
        if (combat.Weapon == 1) KashmirFx.Leaves(transform.position, special ? 24 : 8, radius);
        if (special && combat.Weapon == 1) GroundFire.Light(transform.position + Vector3.down * 0.95f, radius);
        foreach (var enemy in Frostbound.All.ToArray())
        {
            Vector3 to = enemy.transform.position - transform.position;
            if (Mathf.Abs(to.y) <= 2.5f && Flat(to) <= radius) Strike(enemy, damage, special);
        }
    }

    // Damage, then the weapon's effect on whoever is still masked.
    void Strike(Frostbound enemy, int damage, bool special)
    {
        enemy.TakeHit(damage);
        if (!special || !enemy.enabled) return;
        if (combat.Weapon == 0)
        {
            KashmirFx.Lotus(enemy.transform.position + Vector3.down * 0.95f, 1.4f);
            enemy.Lift(1.6f);
        }
        else if (combat.Weapon == 1) enemy.Stun(1f);
        else enemy.Freeze(3.5f);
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
        Burst(Chinar, slamRadius, 2, false);
        KashmirFx.Leaves(transform.position, 40, slamRadius);
        foreach (var enemy in Frostbound.All)
            if (Flat(enemy.transform.position - transform.position) <= slamRadius) enemy.Stun(2f);
        Shake(0.6f);
    }

    void Shake(float amount)
    {
        if (view != null) view.Shake(amount);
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
        string bar = Awakened ? "AWAKENED " + Mathf.CeilToInt(awakenLeft) + " s"
            : "Noor " + Mathf.RoundToInt(noor) + "%" + (noor >= 100f ? "  (hold Q!)" : "");
        GUI.Box(new Rect(10, 64, 420, 26),
            "Q: " + bar + "    R: Chinar Weight " + (rest > 0f ? Mathf.CeilToInt(rest) + " s" : "ready"));
    }
}
