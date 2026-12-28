using UnityEditor;
using UnityEngine;

public static class RoomBuilder
{
    [MenuItem("Rantas/Build Test Room")]
    static void Build()
    {
        if (GameObject.Find("TestRoom") != null)
        {
            Debug.Log("TestRoom already exists. Delete it to rebuild.");
            return;
        }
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

        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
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
