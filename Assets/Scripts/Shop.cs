using UnityEngine;
using UnityEngine.InputSystem;

// A person who sells one kind of upgrade. Press B beside them.
public class Shop : MonoBehaviour
{
    public Progress progress;
    public bool sellsHealth;   // the hakeem sells health; Master Kak trains Noor
    public float range = 3f;

    bool Near => Vector3.Distance(progress.transform.position, transform.position) < range;

    void Update()
    {
        var k = Keyboard.current;
        if (k != null && Near && k.bKey.wasPressedThisFrame) progress.Buy(sellsHealth);
    }

    void OnGUI()
    {
        if (!Near) return;
        int level = progress.Level(sellsHealth);
        string what = sellsHealth ? "Hakeem: more health" : "Kak: stronger Noor";
        string price = level >= Progress.MaxLevel ? "(full)" : "(" + Progress.Price(level) + " Paunse)";
        GUI.Box(new Rect(Screen.width / 2 - 150, Screen.height - 154, 300, 26), "B: " + what + " " + price);
    }
}
