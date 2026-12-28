using UnityEditor;
using UnityEngine;

public static class RoomBuilder
{
    [MenuItem("Rantas/Build Test Room")]
    static void Build()
    {
        var old = GameObject.Find("TestRoom");
        if (old != null) Object.DestroyImmediate(old);
        var room = new GameObject("TestRoom");

        Box(room, "Floor", new Vector3(0, -0.5f, 5), new Vector3(20, 1, 30));
        Box(room, "WallLeft", new Vector3(-6.5f, 2, 10), new Vector3(9, 4, 1));
        Box(room, "WallRight", new Vector3(6.5f, 2, 10), new Vector3(9, 4, 1));
        var door = Box(room, "Door", new Vector3(0, 2, 10), new Vector3(4, 4, 0.8f));
        Box(room, "JumpStep", new Vector3(-4, 0.5f, 3), new Vector3(3, 1, 3));
        var plate = Box(room, "Plate", new Vector3(5, 0.05f, 5), new Vector3(2, 0.1f, 2));

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.SetParent(room.transform);
        player.transform.position = new Vector3(0, 1.1f, -3);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        player.AddComponent<CharacterController>();
        player.AddComponent<PlayerController>();
        var combat = player.AddComponent<PlayerCombat>();
        combat.blades = Blades(player.transform);

        var trigger = plate.AddComponent<PlateDoor>();
        trigger.player = player.transform;
        trigger.door = door.transform;

        var cam = Camera.main;
        if (cam == null)
        {
            cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
        }
        var follow = cam.GetComponent<FollowCamera>();
        if (follow == null) follow = cam.gameObject.AddComponent<FollowCamera>();
        follow.target = player.transform;

        Raider(room, combat, new Vector3(-3, 1.1f, 17));
        Raider(room, combat, new Vector3(3, 1.1f, 18));

        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
    }

    // Two curved oar blades (grey boxes for now), swung around one pivot.
    static Transform Blades(Transform player)
    {
        var pivot = new GameObject("Blades").transform;
        pivot.SetParent(player, false);
        foreach (float side in new[] { -0.6f, 0.6f })
            Part(pivot, "Blade", new Vector3(side, 0, 0.6f), new Vector3(0.1f, 0.15f, 1f));
        return pivot;
    }

    static void Raider(GameObject room, PlayerCombat player, Vector3 position)
    {
        var raider = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        raider.name = "Raider";
        raider.transform.SetParent(room.transform);
        raider.transform.position = position;
        raider.transform.forward = Vector3.back;
        Object.DestroyImmediate(raider.GetComponent<CapsuleCollider>());
        raider.AddComponent<CharacterController>();
        var enemy = raider.AddComponent<Frostbound>();
        enemy.player = player;
        enemy.mask = Part(raider.transform, "FrostMask", new Vector3(0, 0.55f, 0.45f), new Vector3(0.6f, 0.35f, 0.2f));
    }

    // A visual-only box attached to a character (no collider).
    static GameObject Part(Transform parent, string name, Vector3 position, Vector3 size)
    {
        var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        Object.DestroyImmediate(part.GetComponent<BoxCollider>());
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = size;
        return part;
    }

    static GameObject Box(GameObject parent, string name, Vector3 position, Vector3 size)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent.transform);
        box.transform.position = position;
        box.transform.localScale = size;
        return box;
    }
}
