using UnityEngine;
using UnityEngine.InputSystem;

// Slash (3-hit combo), parry and health. Dodge lives in PlayerController
// and cancels both.
[RequireComponent(typeof(PlayerController))]
public class PlayerCombat : MonoBehaviour
{
    public int maxHealth = 5;
    public float regenDelay = 5f;      // seconds without being hit
    public float regenEvery = 2f;      // then one health this often
    public float slashTime = 0.25f;
    public float hitMoment = 0.08f;
    public float reach = 2.4f;
    public float parryWindow = 0.25f;
    public float parryCooldown = 0.45f;
    public Renderer cloth;             // the pheran, which glows with magic
    public Transform blades;           // the weapon in hand
    public Transform[] weapons;        // 0 oar blades, 1 ember sickles, 2 ice bow
    public int Weapon { get; private set; }
    static readonly string[] WeaponNames = { "Oar blades", "Ember sickles", "Ice bow" };
    public float takedownTime = 1.2f;
    public float takedownReach = 2.8f;

    static readonly string[] TakedownLines = { "take_shikara", "take_ghat", "take_chinar" };

    Frostbound held;
    float takedownClock;
    int takedownMove;
    string subtitle;
    float subtitleUntil;
    AudioSource voice;
    float nextRegen;

    public void SetHealthLevel(int level)
    {
        maxHealth = 5 + level;
        health = maxHealth;
    }

    public void HealFully() => health = maxHealth;

    public bool InTakedown => held != null;
    public int ComboStep => combo;
    public bool Parrying => parryLeft > 0f;

    PlayerController controller;
    PlayerMagic magic;
    int health;
    int combo;            // 0 = not slashing, 1-3 = current slash
    float slashClock;
    bool hitDone;
    bool queued;
    float parryLeft;
    float nextParry;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        magic = GetComponent<PlayerMagic>();
        health = maxHealth;
        voice = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        var k = Keyboard.current;
        var m = Mouse.current;
        if (health < maxHealth && Time.time >= nextRegen)
        {
            health++;
            nextRegen = Time.time + regenEvery;
        }
        if (k == null) return;
        if (magic != null && magic.Busy) return;

        bool slash = k.jKey.wasPressedThisFrame || (m != null && m.leftButton.wasPressedThisFrame);
        bool parry = k.kKey.wasPressedThisFrame || (m != null && m.rightButton.wasPressedThisFrame);

        parryLeft -= Time.deltaTime;

        // Switching keeps the combo going.
        if (held == null)
        {
            if (k.digit1Key.wasPressedThisFrame) Equip(0);
            if (k.digit2Key.wasPressedThisFrame) Equip(1);
            if (k.digit3Key.wasPressedThisFrame) Equip(2);
        }

        if (held != null)
        {
            Takedown();
            return;
        }
        if (k.eKey.wasPressedThisFrame && !controller.IsDodging && !controller.IsHooking)
        {
            var target = TakedownTarget();
            if (target != null)
            {
                StartTakedown(target);
                return;
            }
        }

        if (controller.IsDodging)
        {
            combo = 0;
            parryLeft = 0f;
        }
        else if (parry && Time.time >= nextParry)
        {
            combo = 0;
            parryLeft = parryWindow;
            nextParry = Time.time + parryCooldown;
        }
        else if (slash)
        {
            if (combo == 0) StartSlash(1);
            else queued = true;
        }

        if (combo > 0)
        {
            // Awakened slashes are faster.
            slashClock += Time.deltaTime * (magic != null && magic.Awakened ? 1.4f : 1f);
            if (!hitDone && slashClock >= hitMoment) Hit();
            if (slashClock >= slashTime)
            {
                if (queued && combo < 3) StartSlash(combo + 1);
                else combo = 0;
            }
        }

        PoseBlades();
    }

    void StartSlash(int number)
    {
        combo = number;
        slashClock = 0f;
        hitDone = false;
        queued = false;
        parryLeft = 0f;

        Aim(Weapon == 2 ? 10f : 3.5f);
    }

    // Turns to the nearest raider in range and returns the facing direction.
    public Vector3 Aim(float range)
    {
        var target = Frostbound.Nearest(transform.position, range);
        if (target != null)
        {
            Vector3 to = target.transform.position - transform.position;
            to.y = 0f;
            if (to != Vector3.zero) transform.forward = to.normalized;
        }
        return transform.forward;
    }

    void Equip(int number)
    {
        if (weapons == null || number >= weapons.Length) return;
        Weapon = number;
        for (int i = 0; i < weapons.Length; i++) weapons[i].gameObject.SetActive(i == number);
        blades = weapons[number];
    }

    void Hit()
    {
        hitDone = true;
        int bonus = magic != null && magic.Awakened ? 1 : 0;
        // Sickles reach further on their chains; the bow shoots far but narrow.
        float range = Weapon == 1 ? reach + 1f : Weapon == 2 ? 10f : reach;
        float arc = Weapon == 2 ? 12f : 75f;
        if (Weapon == 2)
            Flyer.Launch(transform.position + transform.forward, transform.forward,
                         Color.white, new Vector3(0.08f, 0.08f, 0.8f), 40f, range);
        foreach (var enemy in Frostbound.All.ToArray())
        {
            Vector3 to = enemy.transform.position - transform.position;
            if (Mathf.Abs(to.y) > 1.5f) continue;
            to.y = 0f;
            if (to.magnitude <= range && Vector3.Angle(transform.forward, to) <= arc)
            {
                enemy.TakeHit((combo == 3 && Weapon != 2 ? 2 : 1) + bonus);
                if (magic != null) magic.Gain(8f);
            }
        }
        if (magic != null) magic.SlashMagic();
    }

    // An on-screen message with no voice.
    public void Say(string message)
    {
        subtitle = message;
        subtitleUntil = Time.time + 2.5f;
    }

    // A spoken line: English subtitle, plus the Kashmiri recording if there is one.
    public void Speak(string id)
    {
        var line = Dialogue.Lines[id];
        Say(line.Speaker + ":  " + line.English);
        var clip = Resources.Load<AudioClip>("Voice/" + id);
        if (clip == null) return;
        voice.Stop();
        voice.PlayOneShot(clip);
        subtitleUntil = Time.time + Mathf.Max(2.5f, clip.length + 0.5f);
    }

    Frostbound TakedownTarget()
    {
        Frostbound best = null;
        float range = takedownReach;
        foreach (var enemy in Frostbound.All)
        {
            float d = Vector3.Distance(transform.position, enemy.transform.position);
            if (enemy.CanTakedown && d < range) { range = d; best = enemy; }
        }
        return best;
    }

    void StartTakedown(Frostbound target)
    {
        held = target;
        held.Hold();
        controller.Locked = true;
        takedownClock = 0f;
        combo = 0;
        parryLeft = 0f;
        Speak(TakedownLines[takedownMove]);
    }

    void Takedown()
    {
        takedownClock += Time.deltaTime;
        float t = Mathf.Clamp01(takedownClock / takedownTime);

        Vector3 to = held.transform.position - transform.position;
        to.y = 0f;
        Vector3 forward = to.normalized;
        float spin = 0f, tilt = 0f;

        if (takedownMove == 0)        // Shikara Turn: circle round them, blades out
        {
            Vector3 side = Vector3.Cross(Vector3.up, forward);
            controller.Nudge(side * 6f * Time.deltaTime + forward * (to.magnitude - 1.3f) * 5f * Time.deltaTime);
            spin = t * 720f;
        }
        else if (takedownMove == 1)   // Ghat Push: draw back, then lunge
        {
            float step = t < 0.5f ? -2f : (to.magnitude > 1.1f ? 9f : 0f);
            controller.Nudge(forward * step * Time.deltaTime);
            spin = t < 0.5f ? -60f : 0f;
        }
        else                          // Chinar Fall: rise like a leaf, drop hard
        {
            float lift = t < 0.65f ? 3f : -5.6f;
            float step = to.magnitude > 1.1f ? 2f : 0f;
            controller.Nudge((Vector3.up * lift + forward * step) * Time.deltaTime);
            tilt = t < 0.65f ? -100f : 60f;
        }

        if (forward != Vector3.zero) transform.forward = forward;
        if (blades != null) blades.localRotation = Quaternion.Euler(tilt, spin, 0f);

        if (t >= 1f)
        {
            var freed = held;
            held = null;
            controller.Locked = false;
            takedownMove = (takedownMove + 1) % TakedownLines.Length;
            freed.Free();
            PoseBlades();
        }
    }

    // Called by an enemy when its strike reaches the player.
    public void ReceiveStrike(Frostbound attacker)
    {
        if (held != null || controller.IsDodging || (magic != null && magic.Busy)) return;
        if (parryLeft > 0f)
        {
            attacker.Stun();
            if (magic != null) magic.Gain(25f);
            nextParry = 0f;
            return;
        }
        combo = 0;
        health--;
        nextRegen = Time.time + regenDelay;
        if (health <= 0)
        {
            health = maxHealth;
            if (magic != null) magic.EndAwakening();
            controller.Respawn();
            foreach (var enemy in Frostbound.All) enemy.ResetFight();
        }
    }

    void PoseBlades()
    {
        if (blades == null) return;
        float angle = 0f;
        if (combo > 0)
        {
            float from = combo == 2 ? 100f : -100f;
            angle = Mathf.Lerp(from, -from, slashClock / slashTime);
        }
        blades.localRotation = Quaternion.Euler(parryLeft > 0f ? -70f : 0f, angle, 0f);
    }

    void OnGUI()
    {
        if (held == null && TakedownTarget() != null)
            GUI.Box(new Rect(Screen.width / 2 - 90, Screen.height - 90, 180, 26), "E: Takedown");
        if (Time.time < subtitleUntil)
            GUI.Box(new Rect(Screen.width / 2 - 260, Screen.height - 58, 520, 26), subtitle);

        GUI.Box(new Rect(10, 10, 420, 48),
            "Health: " + health + " / " + maxHealth +
            "   Weapon (1/2/3): " + WeaponNames[Weapon] +
            "\nSlash: J / left click   Parry: K / right click   Dodge: F or L");
    }
}
