using System.Collections.Generic;
using UnityEngine;

// Paunse, upgrades and the saved game.
[RequireComponent(typeof(PlayerCombat), typeof(PlayerMagic))]
public class Progress : MonoBehaviour
{
    public const string SaveKey = "rantas_save";
    public const int MaxLevel = 3;

    [System.Serializable]
    class Data
    {
        public int paunse, healthLevel, magicLevel;
        public bool doorOpen;
        public Vector3 checkpoint;
        public List<string> freed = new List<string>();
    }

    public PlateDoor door;

    Data data = new Data();
    PlayerCombat combat;
    PlayerMagic magic;
    PlayerController controller;

    public int Paunse => data.paunse;

    void Awake()
    {
        combat = GetComponent<PlayerCombat>();
        magic = GetComponent<PlayerMagic>();
        controller = GetComponent<PlayerController>();
    }

    void Start()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return;
        data = JsonUtility.FromJson<Data>(PlayerPrefs.GetString(SaveKey));
        Apply();
        controller.SetCheckpoint(data.checkpoint);
        controller.Respawn();
        if (door != null && data.doorOpen) door.Opened = true;
        foreach (var raider in Frostbound.All.ToArray())
            if (data.freed.Contains(raider.name)) raider.StayFreed();
    }

    void Apply()
    {
        combat.SetHealthLevel(data.healthLevel);
        magic.SetLevel(data.magicLevel);
    }

    public void Freed(string raider)
    {
        data.freed.Add(raider);
        data.paunse += 15;
    }

    // Pays a one-time reward. False if it was already taken in this game.
    public bool Claim(string what, int amount)
    {
        if (data.freed.Contains(what)) return false;
        data.freed.Add(what);
        data.paunse += amount;
        return true;
    }

    public void Save(Vector3 checkpoint)
    {
        data.checkpoint = checkpoint;
        controller.SetCheckpoint(checkpoint);
        Write();
    }

    void Write()
    {
        if (door != null) data.doorOpen = door.Opened;
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    public int Level(bool health) => health ? data.healthLevel : data.magicLevel;
    public static int Price(int level) => 20 + level * 15;

    public void Buy(bool health)
    {
        int level = Level(health);
        if (level >= MaxLevel) { combat.Say("Already at the highest level."); return; }
        if (data.paunse < Price(level)) { combat.Say("Not enough Paunse. Free more raiders."); return; }

        data.paunse -= Price(level);
        if (health) data.healthLevel++;
        else data.magicLevel++;
        Apply();
        combat.Say(health ? "Health upgraded." : "Noor upgraded: cheaper casts, longer Awakening.");
        if (PlayerPrefs.HasKey(SaveKey)) Write();
    }

    void OnGUI()
    {
        GUI.Box(new Rect(10, 94, 420, 26),
            "Paunse: " + data.paunse + "    Health Lv " + data.healthLevel + "    Noor Lv " + data.magicLevel);
    }
}
