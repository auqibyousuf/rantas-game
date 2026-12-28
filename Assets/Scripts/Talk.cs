using UnityEngine;
using UnityEngine.InputSystem;

// Put on a person you can talk to. T starts the talk and moves to the next line.
public class Talk : MonoBehaviour
{
    public PlayerCombat player;
    public string[] lines;
    public float range = 3f;

    int next;

    bool Near => Vector3.Distance(player.transform.position, transform.position) < range;

    void Update()
    {
        if (!Near)
        {
            next = 0;
            return;
        }
        var k = Keyboard.current;
        if (k == null || !k.tKey.wasPressedThisFrame) return;

        if (next < lines.Length) player.Speak(lines[next++]);
        else next = 0;
    }

    void OnGUI()
    {
        if (Near && next < lines.Length)
            GUI.Box(new Rect(Screen.width / 2 - 90, Screen.height - 122, 180, 26), next == 0 ? "T: Talk" : "T: Next");
    }
}
