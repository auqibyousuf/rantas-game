using UnityEngine;
using UnityEngine.InputSystem;

// Slash (3-hit combo), parry and health. Dodge lives in PlayerController
// and cancels both.
[RequireComponent(typeof(PlayerController))]
public class PlayerCombat : MonoBehaviour
{
    public int maxHealth = 5;
    public float slashTime = 0.25f;
    public float hitMoment = 0.08f;
    public float reach = 2.4f;
    public float parryWindow = 0.25f;
    public float parryCooldown = 0.45f;
    public Transform blades;

    PlayerController controller;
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
        health = maxHealth;
    }

    void Update()
    {
        var k = Keyboard.current;
        var m = Mouse.current;
        if (k == null) return;

        bool slash = k.jKey.wasPressedThisFrame || (m != null && m.leftButton.wasPressedThisFrame);
        bool parry = k.kKey.wasPressedThisFrame || (m != null && m.rightButton.wasPressedThisFrame);

        parryLeft -= Time.deltaTime;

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
            slashClock += Time.deltaTime;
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

        var target = Frostbound.Nearest(transform.position, 3.5f);
        if (target != null)
        {
            Vector3 to = target.transform.position - transform.position;
            to.y = 0f;
            if (to != Vector3.zero) transform.forward = to.normalized;
        }
    }

    void Hit()
    {
        hitDone = true;
        foreach (var enemy in Frostbound.All.ToArray())
        {
            Vector3 to = enemy.transform.position - transform.position;
            if (Mathf.Abs(to.y) > 1.5f) continue;
            to.y = 0f;
            if (to.magnitude <= reach && Vector3.Angle(transform.forward, to) <= 75f)
                enemy.TakeHit(combo == 3 ? 2 : 1);
        }
    }

    // Called by an enemy when its strike reaches the player.
    public void ReceiveStrike(Frostbound attacker)
    {
        if (controller.IsDodging) return;
        if (parryLeft > 0f)
        {
            attacker.Stun();
            nextParry = 0f;
            return;
        }
        combo = 0;
        health--;
        if (health <= 0)
        {
            health = maxHealth;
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
        GUI.Box(new Rect(10, 10, 420, 48),
            "Health: " + health + " / " + maxHealth +
            "\nSlash: J / left click   Parry: K / right click   Dodge: F or L");
    }
}
