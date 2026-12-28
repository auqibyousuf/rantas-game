using UnityEngine;
using UnityEngine.InputSystem;

// Magic cast through the oar blades. Both are unlocked here for testing;
// in the story they are earned from guardians.
//  Q  Vyeth Wave    - water flies forward. Limit: 3 flask charges, refill at a spring.
//  R  Chinar Weight - float like a leaf, slam like a boulder. Limit: 8 s rest.
[RequireComponent(typeof(PlayerController), typeof(PlayerCombat))]
public class PlayerMagic : MonoBehaviour
{
    public Transform spring;
    public int flaskSize = 3;
    public float waveRange = 8f;
    public float slamRadius = 4.5f;
    public float slamRest = 8f;

    public bool Busy => slamClock >= 0f;

    static readonly Color Water = new Color(0.2f, 0.6f, 1f);
    static readonly Color Chinar = new Color(0.85f, 0.3f, 0.08f);

    PlayerController controller;
    PlayerCombat combat;
    int charges;
    float nextSlam;
    float slamClock = -1f;
    Transform wave;
    Vector3 waveStart;
    Transform ring;
    float ringClock;
    float glowLeft;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        combat = GetComponent<PlayerCombat>();
        charges = flaskSize;
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;

        if (spring != null && Flat(spring.position - transform.position) < 1.5f) charges = flaskSize;

        bool free = !Busy && !combat.InTakedown && !controller.IsDodging;
        if (free && k.qKey.wasPressedThisFrame) CastWave();
        else if (free && k.rKey.wasPressedThisFrame && Time.time >= nextSlam) StartSlam();

        if (Busy) Slam();
        MoveWave();
        GrowRing();

        if (glowLeft > 0f)
        {
            glowLeft -= Time.deltaTime;
            if (glowLeft <= 0f) Glow(new Color(0.75f, 0.83f, 0.88f));
        }
    }

    void CastWave()
    {
        if (charges <= 0)
        {
            combat.Say("The flask is empty. Find a spring.");
            return;
        }
        charges--;
        Vector3 forward = transform.forward;
        var target = Frostbound.Nearest(transform.position, waveRange);
        if (target != null)
        {
            Vector3 to = target.transform.position - transform.position;
            to.y = 0f;
            if (to != Vector3.zero) forward = transform.forward = to.normalized;
        }

        combat.Say("Vyeth Wave:  Poen, wath!  (Water, rise!)");
        Glow(Water);
        glowLeft = 0.5f;

        if (wave != null) Destroy(wave.gameObject);
        wave = Effect(PrimitiveType.Cube, Water, new Vector3(2.5f, 0.7f, 0.4f));
        waveStart = transform.position;
        wave.position = waveStart + forward;
        wave.forward = forward;

        foreach (var enemy in Frostbound.All.ToArray())
        {
            Vector3 to = enemy.transform.position - transform.position;
            if (Mathf.Abs(to.y) > 1.5f) continue;
            to.y = 0f;
            if (to.magnitude <= waveRange && Vector3.Angle(forward, to) <= 25f) Strike(enemy, 2);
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

        if (ring != null) Destroy(ring.gameObject);
        ring = Effect(PrimitiveType.Cylinder, Chinar, new Vector3(1f, 0.05f, 1f));
        ring.position = transform.position + Vector3.down * 0.9f;
        ringClock = 0f;

        foreach (var enemy in Frostbound.All.ToArray())
        {
            Vector3 to = enemy.transform.position - transform.position;
            if (Mathf.Abs(to.y) <= 2f && Flat(to) <= slamRadius) Strike(enemy, 2);
        }
    }

    // Damage, then stun whoever is still masked so a takedown can follow.
    static void Strike(Frostbound enemy, int damage)
    {
        enemy.TakeHit(damage);
        if (enemy.enabled) enemy.Stun();
    }

    void MoveWave()
    {
        if (wave == null) return;
        wave.position += wave.forward * 24f * Time.deltaTime;
        if (Vector3.Distance(waveStart, wave.position) >= waveRange) Destroy(wave.gameObject);
    }

    void GrowRing()
    {
        if (ring == null) return;
        ringClock += Time.deltaTime;
        float size = Mathf.Lerp(1f, slamRadius * 2f, ringClock / 0.3f);
        ring.localScale = new Vector3(size, 0.05f, size);
        if (ringClock >= 0.3f) Destroy(ring.gameObject);
    }

    static float Flat(Vector3 v)
    {
        v.y = 0f;
        return v.magnitude;
    }

    static Transform Effect(PrimitiveType shape, Color color, Vector3 size)
    {
        var effect = GameObject.CreatePrimitive(shape);
        var solid = effect.GetComponent<Collider>();
        solid.enabled = false;
        Destroy(solid);
        effect.GetComponent<Renderer>().material.color = color;
        effect.transform.localScale = size;
        return effect.transform;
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
            "Q: Vyeth Wave " + charges + "/" + flaskSize +
            "    R: Chinar Weight " + (rest > 0f ? Mathf.CeilToInt(rest) + " s" : "ready"));
    }
}
