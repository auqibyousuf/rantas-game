using UnityEngine;

// The "finished look" test: the left corner near the start, with painted
// textures, snow, a chinar tree and winter light. The style guide for the rest.
public static class CornerArt
{
    static readonly Color Snow = new Color(0.90f, 0.93f, 0.98f);
    static readonly Color Bark = new Color(0.36f, 0.27f, 0.20f);

    public static void Dress(Transform room, Camera cam)
    {
        var brick = Painted("Brick", (x, y) =>
        {
            int row = y / 16, shifted = (x + (row % 2) * 16) % 128;
            if (y % 16 < 2 || shifted % 32 < 2) return new Color(0.68f, 0.60f, 0.50f);   // mortar
            return new Color(0.58f, 0.26f, 0.16f) * (0.8f + 0.4f * Hash(shifted / 32, row));
        });
        var wood = Painted("Walnut", (x, y) =>
        {
            float grain = Mathf.PerlinNoise(x * 0.16f, y * 0.012f);
            return Color.Lerp(new Color(0.20f, 0.10f, 0.05f), new Color(0.50f, 0.30f, 0.15f), grain);
        });
        var stone = Painted("Stone", (x, y) =>
            new Color(0.45f, 0.42f, 0.39f) * (0.75f + 0.5f * Mathf.PerlinNoise(x * 0.07f, y * 0.07f)));
        var snow = Painted("Snow", (x, y) =>
            Color.Lerp(new Color(0.78f, 0.84f, 0.95f), Color.white, Mathf.PerlinNoise(x * 0.05f, y * 0.05f)));

        foreach (Transform house in room)
        {
            bool inCorner = house.name == "House" && house.position.x < -10f && house.position.z < 3f;
            if (!inCorner) continue;
            float height = 0f;
            foreach (Transform part in house)
            {
                if (part.name == "Walls") { Texture(part, brick, new Vector2(2.5f, 2.5f)); height = part.localScale.y; }
                else if (part.name == "Door" || part.name.StartsWith("Dab")) Texture(part, wood, new Vector2(2f, 1f));
                else if (part.name == "Beam" || part.name == "Post") Texture(part, wood, Vector2.one);
            }
            // Snow lying on the roof and the balcony rail.
            foreach (float side in new[] { -1f, 1f })
            {
                var cap = Block(house, PrimitiveType.Cube, "RoofSnow", new Vector3(0, height + .68f, side * .86f), new Vector3(6.15f, .14f, 2f));
                cap.localRotation = Quaternion.Euler(side * 32f, 0, 0);
                Texture(cap, snow, new Vector2(3f, 1f));
            }
            Texture(Block(house, PrimitiveType.Cube, "RailSnow", new Vector3(0, 3.54f, 2.38f), new Vector3(3.25f, .09f, .15f)), snow, Vector2.one);
        }

        foreach (Transform cobble in room)
            if (cobble.name == "Cobble" && cobble.position.x < -3f && cobble.position.z < 9f)
                Texture(cobble, stone, Vector2.one);

        // Drifts against the houses and loose patches on the cobbles.
        var random = new System.Random(7);
        float Next(float low, float high) => low + (float)random.NextDouble() * (high - low);
        for (int i = 0; i < 26; i++)
        {
            bool drift = i < 16;
            var at = new Vector3(drift ? Next(-10.9f, -9.9f) : Next(-9.5f, -4f), 0f, Next(-7f, 8f));
            var size = drift ? new Vector3(Next(1f, 2f), Next(.3f, .7f), Next(1.2f, 2.4f))
                             : new Vector3(Next(.5f, 1.4f), .05f, Next(.5f, 1.4f));
            Texture(Block(room, PrimitiveType.Sphere, "SnowDrift", at, size), snow, Vector2.one);
        }

        // Firewood stacked for the winter.
        for (int row = 0; row < 3; row++)
            for (int i = 0; i < 5 - row; i++)
            {
                var log = Block(room, PrimitiveType.Cylinder, "Log", new Vector3(-10.2f, .18f + row * .3f, -2f + i * .34f + row * .17f), new Vector3(.32f, .5f, .32f));
                log.localRotation = Quaternion.Euler(0, 0, 90f);
                Texture(log, wood, Vector2.one);
            }

        Chinar(room, new Vector3(-8.6f, 0f, 2.5f), wood, random);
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
        sun.intensity = 1.25f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(34f, 42f, 0f);

        var haze = new Color(0.52f, 0.60f, 0.72f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.42f, 0.48f, 0.62f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = haze;
        RenderSettings.fogStartDistance = 16f;
        RenderSettings.fogEndDistance = 55f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = haze;

        var lantern = new GameObject("LanternLight").AddComponent<Light>();
        lantern.transform.SetParent(room, false);
        lantern.transform.position = new Vector3(-9f, 3.2f, -1f);
        lantern.type = LightType.Point;
        lantern.color = new Color(1f, 0.68f, 0.3f);
        lantern.range = 8f;
        lantern.intensity = 3f;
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

    delegate Color Pixel(int x, int y);

    // A small texture painted from code, so nothing is copied from anyone.
    static Material Painted(string name, Pixel pixel)
    {
        const int size = 128;
        var texture = new Texture2D(size, size) { name = name, wrapMode = TextureWrapMode.Repeat };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                Color c = pixel(x, y);
                c.a = 1f;
                texture.SetPixel(x, y, c);
            }
        texture.Apply();
        var probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        var material = new Material(probe.GetComponent<Renderer>().sharedMaterial) { color = Color.white, mainTexture = texture };
        Object.DestroyImmediate(probe);
        return material;
    }

    static float Hash(int x, int y) => Mathf.Abs(Mathf.Sin(x * 12.9898f + y * 78.233f) * 43758.5453f) % 1f;
}
