using UnityEditor;
using UnityEngine;

// The "finished look" test: the left corner near the start, with photo
// textures (2K, from Poly Haven), snow, a chinar tree and winter light. The style guide for the rest.
public static class CornerArt
{
    static readonly Color Snow = new Color(0.90f, 0.93f, 0.98f);
    static readonly Color Bark = new Color(0.36f, 0.27f, 0.20f);

    public static void Dress(Transform room, Camera cam)
    {
        var brick = Photo("red_brick_03", Color.white);
        var wood = Photo("dark_wooden_planks", new Color(1f, 0.82f, 0.66f));   // warmed to walnut
        var stone = Photo("cobblestone_floor_04", new Color(0.85f, 0.85f, 0.9f));
        var tiles = Photo("grey_roof_tiles_02", Color.white);
        var bark = Photo("bark_brown_02", Color.white);
        var snow = Photo("snow_02", new Color(1f, 1f, 1f));

        foreach (Transform house in room)
        {
            bool inCorner = house.name == "House" && house.position.x < -10f && house.position.z < 3f;
            if (!inCorner) continue;
            foreach (Transform part in house)
            {
                string n = part.name;
                if (n == "Walls") Texture(part, brick, new Vector2(3f, 3f));
                else if (n == "Gable") Texture(part, brick, new Vector2(1.6f, 1.6f));
                else if (n == "Chimney") Texture(part, brick, new Vector2(.5f, .8f));
                else if (n == "Plinth" || n == "Step" || n == "ChimneyCap") Texture(part, stone, new Vector2(1f, .4f));
                else if (n == "Roof") Texture(part, tiles, new Vector2(3f, 1f));
                else if (n.StartsWith("Snow")) Texture(part, snow, new Vector2(3f, 1f));
                else if (n == "Door" || n == "Shutter" || n.StartsWith("Dab")) Texture(part, wood, new Vector2(1f, 1f));
                else if (n == "Beam" || n == "Post" || n == "Sill" || n == "Lintel" || n == "Lattice" ||
                         n == "Jamb" || n == "Arch" || n == "Frame" || n == "Bracket") Texture(part, wood, Vector2.one);
            }
        }

        // One cobbled surface over the corner, in place of the flat blocks.
        var ground = Block(room, PrimitiveType.Cube, "CornerGround", new Vector3(-6.5f, .01f, 0f), new Vector3(9f, .03f, 18f));
        Texture(ground, stone, new Vector2(3.5f, 7f));

        // Snow banks heaped against the houses, and thin patches on the cobbles.
        var random = new System.Random(7);
        float Next(float low, float high) => low + (float)random.NextDouble() * (high - low);
        for (int i = 0; i < 24; i++)
        {
            bool bank = i < 15;
            var at = bank ? new Vector3(Next(-10.8f, -10.2f), 0f, -7f + i + Next(-.3f, .3f))
                          : new Vector3(Next(-9.5f, -4f), .01f, Next(-7f, 8f));
            var size = bank ? new Vector3(Next(1.2f, 2f), Next(.25f, .6f), Next(1.5f, 2.6f))
                            : new Vector3(Next(.6f, 1.6f), Next(.05f, .1f), Next(.6f, 1.6f));
            var pile = KashmirArt.Snow3D(room, "SnowBank", at, size, Quaternion.Euler(0f, Next(-20f, 20f), 0f), true);
            Texture(pile.transform, snow, new Vector2(1f, 1f));
        }

        // Firewood stacked for the winter.
        for (int row = 0; row < 3; row++)
            for (int i = 0; i < 5 - row; i++)
            {
                var log = Block(room, PrimitiveType.Cylinder, "Log", new Vector3(-10.2f, .18f + row * .3f, -2f + i * .34f + row * .17f), new Vector3(.32f, .5f, .32f));
                log.localRotation = Quaternion.Euler(0, 0, 90f);
                Texture(log, bark, Vector2.one);
            }

        Chinar(room, new Vector3(-8.6f, 0f, 2.5f), bark, random);
        Light(room, cam);
        room.gameObject.AddComponent<SnowFall>();
    }

    static void Chinar(Transform room, Vector3 position, Material wood, System.Random random)
    {
        var tree = new GameObject("Chinar").transform;
        tree.SetParent(room, false);
        tree.localPosition = position;

        var trunk = Block(tree, PrimitiveType.Cylinder, "Trunk", new Vector3(0, 1.8f, 0), new Vector3(.8f, 1.8f, .8f));
        Texture(trunk, wood, new Vector2(2f, 2f));
        trunk.gameObject.AddComponent<CapsuleCollider>();
        foreach (float turn in new[] { 0f, 130f, 250f })
        {
            var branch = Block(tree, PrimitiveType.Cylinder, "Branch", Vector3.zero, new Vector3(.3f, 1f, .3f));
            branch.localRotation = Quaternion.Euler(40f, turn, 0);
            branch.localPosition = new Vector3(0, 3.2f, 0) + branch.localRotation * Vector3.up * .9f;
            Texture(branch, wood, Vector2.one);
        }

        var outline = KashmirFx.ChinarLeaf;
        for (int shade = 0; shade < 3; shade++)
        {
            var points = new System.Collections.Generic.List<Vector3>();
            var triangles = new System.Collections.Generic.List<int>();
            for (int leaf = 0; leaf < 170; leaf++)
            {
                float u = (float)random.NextDouble(), v = (float)random.NextDouble(), w = (float)random.NextDouble();
                float a = u * Mathf.PI * 2f, b = Mathf.Acos(2f * v - 1f), r = Mathf.Pow(w, 0.3f);
                var centre = new Vector3(Mathf.Sin(b) * Mathf.Cos(a) * 2.3f, 4.4f + Mathf.Cos(b) * 1.4f, Mathf.Sin(b) * Mathf.Sin(a) * 2.3f) * 1f;
                centre.x *= r; centre.z *= r;
                var turn = Quaternion.Euler(u * 70f - 35f, v * 360f, w * 70f - 35f);
                // Both faces, so a leaf shows from above and below.
                foreach (bool back in new[] { false, true })
                {
                    int start = points.Count;
                    points.Add(centre);
                    foreach (var p in outline) points.Add(centre + turn * new Vector3(p.x, 0, p.y) * .55f);
                    for (int i = 0; i < outline.Length; i++)
                    {
                        int first = start + 1 + i, second = start + 1 + (i + 1) % outline.Length;
                        triangles.Add(start);
                        triangles.Add(back ? second : first);
                        triangles.Add(back ? first : second);
                    }
                }
            }
            var mesh = new Mesh { name = "ChinarLeaves" };
            mesh.SetVertices(points);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var leaves = Block(tree, PrimitiveType.Cube, "Leaves", Vector3.zero, Vector3.one);
            leaves.GetComponent<MeshFilter>().sharedMesh = mesh;
            KashmirArt.Paint(leaves.gameObject, KashmirFx.Autumn[shade]);
        }
    }

    // Low warm sun against cold blue shade, a soft haze and one lantern.
    static void Light(Transform room, Camera cam)
    {
        Light sun = null;
        foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (light.type == LightType.Directional) sun = light;
        if (sun == null) sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.83f, 0.62f);
        sun.intensity = 1.6f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(34f, 42f, 0f);

        var haze = new Color(0.52f, 0.60f, 0.72f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.36f, 0.42f, 0.58f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = haze;
        RenderSettings.fogStartDistance = 16f;
        RenderSettings.fogEndDistance = 75f;
        cam.clearFlags = CameraClearFlags.SolidColor;   // used only if the sky fails
        cam.backgroundColor = haze;
        SkyArt.Apply(cam);

        var lantern = new GameObject("LanternLight").AddComponent<Light>();
        lantern.transform.SetParent(room, false);
        lantern.transform.position = new Vector3(-9f, 3.2f, -1f);
        lantern.type = LightType.Point;
        lantern.color = new Color(1f, 0.68f, 0.3f);
        lantern.range = 8f;
        lantern.intensity = 3f;

        foreach (float z in new[] { -4f, 2.5f })
        {
            var window = new GameObject("WindowLight").AddComponent<Light>();
            window.transform.SetParent(room, false);
            window.transform.position = new Vector3(-10f, 1.5f, z);
            window.type = LightType.Point;
            window.color = new Color(1f, 0.6f, 0.25f);
            window.range = 5f;
            window.intensity = 2.5f;
        }
    }

    static Transform Block(Transform parent, PrimitiveType type, string name, Vector3 position, Vector3 size)
    {
        var block = GameObject.CreatePrimitive(type);
        block.name = name;
        Object.DestroyImmediate(block.GetComponent<Collider>());
        block.transform.SetParent(parent, false);
        block.transform.localPosition = position;
        block.transform.localScale = size;
        return block.transform;
    }

    static void Texture(Transform thing, Material painted, Vector2 tiling)
    {
        var material = new Material(painted) { mainTextureScale = tiling };
        thing.GetComponent<Renderer>().sharedMaterial = material;
    }

    // A 2K photo texture with its bump map, from Assets/Art/Textures.
    static Material Photo(string name, Color tint)
    {
        string path = "Assets/Art/Textures/" + name + "/" + name;
        var colour = AssetDatabase.LoadAssetAtPath<Texture2D>(path + "_diff_2k.jpg");
        var bumps = AssetDatabase.LoadAssetAtPath<Texture2D>(path + "_nor_gl_2k.jpg");
        if (colour == null) Debug.LogWarning("Missing texture: " + name + ". Pull again with Git LFS.");

        var probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        var material = new Material(probe.GetComponent<Renderer>().sharedMaterial) { color = tint, mainTexture = colour };
        Object.DestroyImmediate(probe);
        if (bumps != null)
        {
            material.SetTexture("_BumpMap", bumps);
            material.EnableKeyword("_NORMALMAP");
        }
        material.SetFloat("_Smoothness", 0.12f);
        return material;
    }
}
