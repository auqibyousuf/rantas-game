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

        KashmirArt.Begin();
        var floor = Box(room, "Floor", new Vector3(0, -0.5f, 6.5f), new Vector3(22, 1, 33));
        KashmirArt.Paint(floor, new Color(0.30f, 0.27f, 0.24f));
        var wallLeft = Box(room, "WallLeft", new Vector3(-6.5f, 2, 10), new Vector3(9, 4, 1));
        var wallRight = Box(room, "WallRight", new Vector3(6.5f, 2, 10), new Vector3(9, 4, 1));
        var door = Box(room, "Door", new Vector3(0, 2, 10), new Vector3(4, 4, 0.8f));
        var step = Box(room, "JumpStep", new Vector3(-4, 0.5f, 3), new Vector3(3, 1, 3));
        KashmirArt.Paint(step, new Color(0.44f, 0.27f, 0.13f));
        var plate = Box(room, "Plate", new Vector3(5, 0.05f, 5), new Vector3(2, 0.1f, 2));

        KashmirArt.TimberWall(wallLeft);
        KashmirArt.TimberWall(wallRight);
        KashmirArt.Paint(door, new Color(0.27f, 0.15f, 0.07f));
        KashmirArt.CarveDoor(door.transform);
        KashmirArt.Paint(plate, new Color(0.72f, 0.40f, 0.22f));
        KashmirArt.Lane(room.transform);

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.SetParent(room.transform);
        player.transform.position = new Vector3(0, 1.1f, -3);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        player.AddComponent<CharacterController>();
        player.AddComponent<PlayerController>();
        player.AddComponent<CharacterAnimation>();
        var combat = player.AddComponent<PlayerCombat>();
        var pheran = KashmirArt.Hero(player.transform);
        var hero = Characters.Dress(player, "Hero");
        combat.cloth = hero != null ? hero : pheran;
        combat.weapons = new[] { Blades(player.transform), Sickles(player.transform), Bow(player.transform) };
        combat.blades = combat.weapons[0];
        combat.weapons[1].gameObject.SetActive(false);
        combat.weapons[2].gameObject.SetActive(false);

        // A spring to refill the water flask.
        var spring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        spring.name = "Spring";
        spring.transform.SetParent(room.transform);
        spring.transform.position = new Vector3(-6, 0.03f, -2);
        spring.transform.localScale = new Vector3(2, 0.03f, 2);
        Object.DestroyImmediate(spring.GetComponent<Collider>());
        var water = new Material(spring.GetComponent<Renderer>().sharedMaterial);
        water.color = new Color(0.2f, 0.6f, 1f);
        spring.GetComponent<Renderer>().sharedMaterial = water;
        player.AddComponent<PlayerMagic>().spring = spring.transform;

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

        CornerArt.Dress(room.transform, cam);

        PlayerPrefs.DeleteKey(Progress.SaveKey);   // a rebuilt room starts a new game
        var progress = player.AddComponent<Progress>();
        progress.door = trigger;
        KashmirArt.Course(room.transform, progress);
        SaveLantern(room, progress, new Vector3(2.5f, 0f, -1f));
        SaveLantern(room, progress, new Vector3(0f, 0f, 11.5f));

        var hakeem = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hakeem.name = "Hakeem";
        hakeem.transform.SetParent(room.transform);
        hakeem.transform.position = new Vector3(6f, 1f, -2f);
        hakeem.transform.forward = Vector3.left;
        KashmirArt.Elder(hakeem.transform, true);
        hakeem.AddComponent<CharacterAnimation>();
        var healer = hakeem.AddComponent<Shop>();
        healer.progress = progress;
        healer.sellsHealth = true;

        var kak = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        kak.name = "BoatmanKak";
        kak.transform.SetParent(room.transform);
        kak.transform.position = new Vector3(-3.5f, 1f, -2f);
        kak.transform.forward = Vector3.right;
        KashmirArt.Elder(kak.transform);
        kak.AddComponent<CharacterAnimation>();
        Characters.Dress(kak, "Elder");
        var talk = kak.AddComponent<Talk>();
        talk.player = combat;
        kak.AddComponent<Shop>().progress = progress;
        talk.lines = new[] { "kak_01", "kak_02", "kak_03", "kak_04", "kak_05" };

        Raider(room, combat, new Vector3(-3, 1.1f, 17));
        Raider(room, combat, new Vector3(3, 1.1f, 18));
        Raider(room, combat, new Vector3(-6, 1.1f, 18));
        Raider(room, combat, new Vector3(6, 1.1f, 17));

        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
    }

    static void SaveLantern(GameObject room, Progress progress, Vector3 position)
    {
        var post = new GameObject("SavePoint");
        post.transform.SetParent(room.transform);
        post.transform.position = position;
        KashmirArt.SaveLantern(post.transform);
        post.AddComponent<SavePoint>().progress = progress;
    }

    // Two short curved oar blades, swung around one pivot.
    static Transform Blades(Transform player)
    {
        var pivot = new GameObject("Blades").transform;
        pivot.SetParent(player, false);
        var source = player.GetComponent<Renderer>().sharedMaterial;
        OarBlade.Build(pivot, -1f, source);
        OarBlade.Build(pivot, 1f, source);
        return pivot;
    }

    static Transform Sickles(Transform player)
    {
        var pivot = new GameObject("Sickles").transform;
        pivot.SetParent(player, false);
        var source = player.GetComponent<Renderer>().sharedMaterial;
        OarBlade.Sickle(pivot, -1f, source);
        OarBlade.Sickle(pivot, 1f, source);
        return pivot;
    }

    static Transform Bow(Transform player)
    {
        var pivot = new GameObject("IceBow").transform;
        pivot.SetParent(player, false);
        OarBlade.Bow(pivot, player.GetComponent<Renderer>().sharedMaterial);
        return pivot;
    }

    static void Raider(GameObject room, PlayerCombat player, Vector3 position)
    {
        var raider = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        raider.name = "Raider " + position.x;   // unique, so saves can tell them apart
        raider.transform.SetParent(room.transform);
        raider.transform.position = position;
        raider.transform.forward = Vector3.back;
        Object.DestroyImmediate(raider.GetComponent<CapsuleCollider>());
        raider.AddComponent<CharacterController>();
        var enemy = raider.AddComponent<Frostbound>();
        raider.AddComponent<CharacterAnimation>();
        enemy.player = player;
        enemy.cloth = KashmirArt.Raider(raider.transform, out var mask);
        enemy.mask = mask;
        var model = Characters.Dress(raider, "Raider", mask);
        if (model != null) enemy.cloth = model;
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
