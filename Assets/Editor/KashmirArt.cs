using System.Collections.Generic;
using UnityEngine;

// Dresses the grey-box room in Kashmiri clothes and buildings.
// Everything is built from simple shapes. Only house walls are solid.
public static class KashmirArt
{
    static readonly Color Maroon = new Color(0.45f, 0.07f, 0.12f);
    static readonly Color Tilla = new Color(0.85f, 0.65f, 0.22f);   // gold embroidery
    static readonly Color Skin = new Color(0.76f, 0.55f, 0.40f);
    static readonly Color Cream = new Color(0.92f, 0.87f, 0.74f);
    static readonly Color Dark = new Color(0.10f, 0.07f, 0.06f);
    static readonly Color Slate = new Color(0.30f, 0.33f, 0.38f);
    static readonly Color Ice = new Color(0.78f, 0.93f, 1f);
    static readonly Color Brick = new Color(0.58f, 0.27f, 0.17f);
    static readonly Color Walnut = new Color(0.27f, 0.15f, 0.07f);
    static readonly Color WalnutLight = new Color(0.44f, 0.27f, 0.13f);
    static readonly Color Tin = new Color(0.33f, 0.38f, 0.42f);
    static readonly Color Stone = new Color(0.42f, 0.39f, 0.35f);
    static readonly Color Copper = new Color(0.72f, 0.40f, 0.22f);
    static readonly Color Glow = new Color(1f, 0.78f, 0.35f);
    static readonly Color SnowWhite = new Color(0.90f, 0.93f, 0.98f);

    static readonly Dictionary<Color, Material> paints = new Dictionary<Color, Material>();
    static Material source;

    public static void Begin()
    {
        paints.Clear();
        var probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        source = probe.GetComponent<Renderer>().sharedMaterial;
        Object.DestroyImmediate(probe);
    }

    public static void Paint(GameObject thing, Color color)
    {
        if (!paints.TryGetValue(color, out var material) || material == null)
        {
            material = new Material(source) { color = color };
            paints[color] = material;
        }
        thing.GetComponent<Renderer>().sharedMaterial = material;
    }

    // Pheran, headscarf and boots. Returns the pheran, which glows with magic.
    public static Renderer Hero(Transform player)
    {
        player.GetComponent<Renderer>().enabled = false;
        var pheran = Robe(player, Maroon, Tilla);

        Shape(player, PrimitiveType.Sphere, "Head", Skin, new Vector3(0, .65f, 0), Vector3.one * .46f);
        Shape(player, PrimitiveType.Sphere, "Scarf", Cream, new Vector3(0, .76f, -.07f), new Vector3(.56f, .46f, .54f));
        Shape(player, PrimitiveType.Cube, "ScarfTail", Cream, new Vector3(0, .42f, -.34f), new Vector3(.34f, .55f, .06f));
        Shape(player, PrimitiveType.Cube, "CapBand", Tilla, new Vector3(0, .84f, .17f), new Vector3(.36f, .07f, .08f));
        Eyes(player, .68f, .22f, Dark);
        return pheran;
    }

    // A Frostbound raider: a person in a dull pheran behind a frost mask.
    public static Renderer Raider(Transform raider, out GameObject mask)
    {
        raider.GetComponent<Renderer>().enabled = false;
        var pheran = Robe(raider, Slate, Dark);

        Shape(raider, PrimitiveType.Sphere, "Head", Skin, new Vector3(0, .65f, 0), Vector3.one * .46f);
        Shape(raider, PrimitiveType.Cylinder, "Cap", Dark, new Vector3(0, .9f, -.02f), new Vector3(.42f, .1f, .42f));
        Eyes(raider, .68f, .22f, Dark);

        // The mask is one piece, so it flies off whole. Children use its own scale.
        mask = Shape(raider, PrimitiveType.Cube, "FrostMask", Ice, new Vector3(0, .63f, .27f), new Vector3(.42f, .44f, .08f));
        foreach (float side in new[] { -1f, 1f })
        {
            Shape(mask.transform, PrimitiveType.Cube, "Slit", Dark, new Vector3(side * .22f, .12f, .55f), new Vector3(.26f, .09f, .2f))
                .transform.localRotation = Quaternion.Euler(0, 0, side * 14f);
            Shape(mask.transform, PrimitiveType.Cube, "Horn", Ice, new Vector3(side * .46f, .62f, 0), new Vector3(.14f, .55f, .6f))
                .transform.localRotation = Quaternion.Euler(0, 0, -side * 28f);
        }
        for (int i = -2; i <= 2; i++)
            Shape(mask.transform, PrimitiveType.Cube, "Icicle", Ice,
                  new Vector3(i * .2f, -.62f + Mathf.Abs(i) * .07f, 0), new Vector3(.1f, .36f - Mathf.Abs(i) * .07f, .6f));
        return pheran;
    }

    // Boatman Kak (brown pheran) or the hakeem (green): white beard and cap.
    public static void Elder(Transform body, bool hakeem = false)
    {
        body.GetComponent<Renderer>().enabled = false;
        Robe(body, hakeem ? new Color(0.12f, 0.32f, 0.22f) : Walnut, Cream);
        Shape(body, PrimitiveType.Sphere, "Head", Skin, new Vector3(0, .65f, 0), Vector3.one * .46f);
        Shape(body, PrimitiveType.Sphere, "Cap", Cream, new Vector3(0, .86f, -.02f), new Vector3(.44f, .24f, .44f));
        Shape(body, PrimitiveType.Sphere, "Beard", Cream, new Vector3(0, .5f, .17f), new Vector3(.3f, .3f, .18f));
        Eyes(body, .68f, .22f, Dark);
    }

    // A walnut post with a glowing lantern: the save point.
    public static void SaveLantern(Transform post)
    {
        Shape(post, PrimitiveType.Cylinder, "Ring", new Color(0.80f, 0.16f, 0.05f), new Vector3(0, .02f, 0), new Vector3(1.8f, .02f, 1.8f));
        Shape(post, PrimitiveType.Cylinder, "Post", Walnut, new Vector3(0, .6f, 0), new Vector3(.16f, .6f, .16f));
        Shape(post, PrimitiveType.Cube, "Flame", Glow, new Vector3(0, 1.4f, 0), new Vector3(.3f, .36f, .3f));
        Shape(post, PrimitiveType.Cube, "Cap", Copper, new Vector3(0, 1.64f, 0), new Vector3(.44f, .1f, .44f));
    }

    static Renderer Robe(Transform body, Color cloth, Color trim)
    {
        var robe = Cone(body, "Pheran", cloth, new Vector3(0, -.85f, 0), .60f, .30f, 1.32f);
        Cone(body, "Hem", trim, new Vector3(0, -.86f, 0), .615f, .59f, .09f);
        Cone(body, "Collar", trim, new Vector3(0, .42f, 0), .33f, .29f, .07f);
        Shape(body, PrimitiveType.Cube, "Placket", trim, new Vector3(0, .2f, .37f), new Vector3(.07f, .46f, .05f))
            .transform.localRotation = Quaternion.Euler(-13f, 0, 0);
        foreach (float side in new[] { -1f, 1f })
        {
            var sleeve = Cone(body, "Sleeve", cloth, new Vector3(side * .55f, -.18f, .08f), .17f, .11f, .58f);
            sleeve.transform.localRotation = Quaternion.Euler(0, 0, side * 28f);
            Shape(body, PrimitiveType.Sphere, "Hand", Skin, new Vector3(side * .58f, -.2f, .12f), Vector3.one * .15f);
            Shape(body, PrimitiveType.Cube, "Boot", Dark, new Vector3(side * .2f, -.93f, .08f), new Vector3(.22f, .14f, .42f));
        }
        return robe.GetComponent<Renderer>();
    }

    static void Eyes(Transform body, float height, float front, Color color)
    {
        foreach (float side in new[] { -1f, 1f })
            Shape(body, PrimitiveType.Sphere, "Eye", color, new Vector3(side * .09f, height, front), Vector3.one * .06f);
    }

    // Old-city Srinagar: cobbles, timber-and-brick houses, lamps and a samovar.
    public static void Lane(Transform room)
    {
        for (int x = -4; x <= 4; x++)
            for (int z = -4; z <= 9; z++)
                Shape(room, PrimitiveType.Cube, "Cobble", (x + z) % 2 == 0 ? Stone : Stone * 0.85f,
                      new Vector3(x * 2.3f + (z % 2) * .5f, .005f, z * 2.2f + 2f), new Vector3(1.9f, .02f, 1.8f));

        for (int i = 0; i < 5; i++)
        {
            float z = -5f + i * 6f;
            House(room, new Vector3(-12.5f, 0, z), 90f, i);
            House(room, new Vector3(12.5f, 0, z), -90f, i + 1);
        }
        for (int i = -1; i <= 1; i++) House(room, new Vector3(i * 6f, 0, 24f), 180f, i + 2);

        foreach (float side in new[] { -1f, 1f })
        {
            Shape(room, PrimitiveType.Cylinder, "LampPost", Walnut, new Vector3(side * 9f, 1.5f, 8f), new Vector3(.18f, 1.5f, .18f));
            Shape(room, PrimitiveType.Cube, "Lantern", Glow, new Vector3(side * 9f, 3.2f, 8f), new Vector3(.4f, .5f, .4f));
            Shape(room, PrimitiveType.Cube, "LanternRoof", Copper, new Vector3(side * 9f, 3.52f, 8f), new Vector3(.55f, .12f, .55f));
        }
        Samovar(room, new Vector3(8.5f, 0, -1f));
    }

    // Built facing +Z, then turned to face the lane.
    static void House(Transform room, Vector3 position, float turn, int kind)
    {
        var house = new GameObject("House").transform;
        house.SetParent(room, false);
        house.localPosition = position;
        house.localRotation = Quaternion.Euler(0, turn, 0);

        float height = 5.2f + (kind % 3) * .6f;
        var walls = Shape(house, PrimitiveType.Cube, "Walls", kind % 2 == 0 ? Brick : Brick * 1.18f,
                          new Vector3(0, height / 2, 0), new Vector3(5.8f, height, 3f));
        walls.AddComponent<BoxCollider>();

        // Timber frame.
        foreach (float y in new[] { .15f, 2.5f, height - .1f })
            Shape(house, PrimitiveType.Cube, "Beam", Walnut, new Vector3(0, y, 1.53f), new Vector3(5.9f, .18f, .1f));
        foreach (float x in new[] { -2.8f, -1f, 1f, 2.8f })
            Shape(house, PrimitiveType.Cube, "Post", Walnut, new Vector3(x, height / 2, 1.52f), new Vector3(.14f, height, .08f));

        Shape(house, PrimitiveType.Cube, "Door", WalnutLight, new Vector3(0, 1.05f, 1.56f), new Vector3(1.2f, 2.1f, .08f));
        Window(house, new Vector3(-1.9f, 1.4f, 1.56f), true);
        Window(house, new Vector3(1.9f, 1.4f, 1.56f), true);
        Details(house, height, kind);

        // The dab: a carved wooden balcony that leans over the lane.
        Shape(house, PrimitiveType.Cube, "DabFloor", WalnutLight, new Vector3(0, 2.9f, 1.95f), new Vector3(3.2f, .16f, .9f));
        Shape(house, PrimitiveType.Cube, "DabRail", WalnutLight, new Vector3(0, 3.45f, 2.38f), new Vector3(3.2f, .1f, .08f));
        for (int i = 0; i <= 10; i++)
            Shape(house, PrimitiveType.Cube, "Baluster", Walnut, new Vector3(-1.55f + i * .31f, 3.18f, 2.38f), new Vector3(.07f, .5f, .07f));
        Window(house, new Vector3(-.8f, 3.85f, 1.56f));
        Window(house, new Vector3(.8f, 3.85f, 1.56f));

        // Steep roof, so snow slides off.
        foreach (float side in new[] { -1f, 1f })
            Shape(house, PrimitiveType.Cube, "Roof", Tin, new Vector3(0, height + .55f, side * .9f), new Vector3(6.1f, .15f, 2.2f))
                .transform.localRotation = Quaternion.Euler(side * 32f, 0, 0);
    }

    // Pinjrakari window: a deep walnut frame, pointed arch, lattice and shutters.
    static void Window(Transform house, Vector3 centre, bool shutters = false)
    {
        Shape(house, PrimitiveType.Cube, "Glass", Glow, centre, new Vector3(1f, 1.1f, .04f));
        foreach (float tilt in new[] { -45f, 45f })
            for (int i = -2; i <= 2; i++)
            {
                float length = 1.3f - Mathf.Abs(i) * .42f;
                Vector3 step = Quaternion.Euler(0, 0, tilt) * Vector3.right * (i * .26f);
                Shape(house, PrimitiveType.Cube, "Lattice", Walnut, centre + step + Vector3.forward * .05f, new Vector3(.045f, length, .03f))
                    .transform.localRotation = Quaternion.Euler(0, 0, tilt);
            }
        foreach (float side in new[] { -1f, 1f })
        {
            Shape(house, PrimitiveType.Cube, "Jamb", WalnutLight, centre + new Vector3(side * .56f, 0, .12f), new Vector3(.13f, 1.22f, .24f));
            Shape(house, PrimitiveType.Cube, "Arch", WalnutLight, centre + new Vector3(side * .28f, .8f, .12f), new Vector3(.66f, .11f, .22f))
                .transform.localRotation = Quaternion.Euler(0, 0, -side * 24f);
            if (!shutters) continue;
            Shape(house, PrimitiveType.Cube, "Shutter", WalnutLight, centre + new Vector3(side * .78f, 0, .2f), new Vector3(.32f, 1.12f, .06f))
                .transform.localRotation = Quaternion.Euler(0, side * 32f, 0);
        }
        Shape(house, PrimitiveType.Cube, "Sill", WalnutLight, centre + new Vector3(0, -.66f, .17f), new Vector3(1.36f, .13f, .34f));
        Shape(house, PrimitiveType.Cube, "Lintel", WalnutLight, centre + new Vector3(0, .63f, .14f), new Vector3(1.3f, .14f, .28f));
        Snow3D(house, "SnowSill", centre + new Vector3(0, -.6f, .2f), new Vector3(1.3f, .13f, .34f), Quaternion.identity);
    }

    // Stone base, doorway, gables, chimney, balcony brackets, roof snow and icicles.
    static void Details(Transform house, float height, int kind)
    {
        foreach (float x in new[] { -1.85f, 1.85f })
            Shape(house, PrimitiveType.Cube, "Plinth", Stone, new Vector3(x, .3f, 1.62f), new Vector3(2.3f, .6f, .26f));
        Shape(house, PrimitiveType.Cube, "Step", Stone, new Vector3(0, .08f, 1.85f), new Vector3(1.6f, .16f, .6f));
        foreach (float side in new[] { -1f, 1f })
        {
            Shape(house, PrimitiveType.Cube, "Frame", Walnut, new Vector3(side * .68f, 1.1f, 1.64f), new Vector3(.17f, 2.2f, .22f));
            Shape(house, PrimitiveType.Cube, "Arch", Walnut, new Vector3(side * .34f, 2.35f, 1.64f), new Vector3(.82f, .15f, .22f))
                .transform.localRotation = Quaternion.Euler(0, 0, -side * 22f);
        }
        foreach (float x in new[] { -1.5f, -.5f, .5f, 1.5f })
            Shape(house, PrimitiveType.Cube, "Bracket", Walnut, new Vector3(x, 2.62f, 1.86f), new Vector3(.13f, .13f, .82f))
                .transform.localRotation = Quaternion.Euler(-40f, 0, 0);
        // Ends of the floor beams poking out under the eaves.
        for (int i = 0; i <= 12; i++)
            Shape(house, PrimitiveType.Cube, "Bracket", Walnut, new Vector3(-2.75f + i * .458f, height - .28f, 1.66f), new Vector3(.14f, .16f, .34f));

        foreach (float side in new[] { -1f, 1f }) Gable(house, side * 2.9f, height, kind % 2 == 0 ? Brick : Brick * 1.18f);
        float chimneyX = kind % 2 == 0 ? 1.8f : -1.8f;
        Shape(house, PrimitiveType.Cube, "Chimney", Brick, new Vector3(chimneyX, height + 1.15f, -.5f), new Vector3(.5f, 1.1f, .5f));
        Shape(house, PrimitiveType.Cube, "ChimneyCap", Stone, new Vector3(chimneyX, height + 1.75f, -.5f), new Vector3(.66f, .12f, .66f));

        foreach (float side in new[] { -1f, 1f })
            Snow3D(house, "SnowRoof", new Vector3(0, height + .93f, side * .55f), new Vector3(6.2f, .26f, 1.35f),
                   Quaternion.Euler(side * 32f, 0, 0));
        Snow3D(house, "SnowRidge", new Vector3(0, height + 1.1f, 0), new Vector3(6.3f, .3f, .7f), Quaternion.identity);
        Snow3D(house, "SnowRail", new Vector3(0, 3.49f, 2.38f), new Vector3(3.3f, .14f, .22f), Quaternion.identity);

        for (int i = 0; i < 34; i++)
        {
            float length = .1f + .28f * Mathf.PerlinNoise(i * .9f, kind * 3.1f);
            var ice = Cone(house, "Icicle", Ice, new Vector3(-2.95f + i * .178f, height - .08f - length, 1.8f), 0f, .035f, length);
            ice.transform.localScale = Vector3.one;
        }
    }

    // The triangle of wall that closes each end of the roof.
    static void Gable(Transform house, float x, float height, Color color)
    {
        var gable = Shape(house, PrimitiveType.Cube, "Gable", color, new Vector3(x, height, 0), Vector3.one);
        var mesh = new Mesh { name = "Gable" };
        mesh.vertices = new[] { new Vector3(0, 0, -1.5f), new Vector3(0, 1.02f, 0), new Vector3(0, 0, 1.5f),
                                new Vector3(0, 0, -1.5f), new Vector3(0, 1.02f, 0), new Vector3(0, 0, 1.5f) };
        mesh.uv = new[] { new Vector2(0, 0), new Vector2(.5f, .34f), new Vector2(1, 0),
                          new Vector2(0, 0), new Vector2(.5f, .34f), new Vector2(1, 0) };
        mesh.triangles = new[] { 0, 1, 2, 3, 5, 4 };
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        gable.GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    // A soft, lumpy pile of snow: 1 x 1 x 1 before scaling, flat underneath.
    public static GameObject Snow3D(Transform parent, string name, Vector3 position, Vector3 size, Quaternion turn, bool round = false)
    {
        var snow = Shape(parent, PrimitiveType.Cube, name, SnowWhite, position, size);
        snow.transform.localRotation = turn;

        const int columns = 24, rows = 8;
        var points = new Vector3[(columns + 1) * (rows + 1)];
        var uv = new Vector2[points.Length];
        var triangles = new int[columns * rows * 6];
        float seed = position.x * 1.7f + position.y * 3.3f + position.z * 5.9f;
        for (int j = 0; j <= rows; j++)
            for (int i = 0; i <= columns; i++)
            {
                float u = i / (float)columns, v = j / (float)rows;
                // Round off towards every edge, then add lumps.
                // Clamped: rounding can take the sine just below zero at the far edge.
                float edge = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * u)), .25f) *
                             Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * v)), .5f);
                if (round)
                {
                    // Heaps and patches: an uneven circle instead of a rectangle.
                    float a = u * 2f - 1f, b = v * 2f - 1f;
                    float reach = .7f + .3f * Mathf.PerlinNoise(u * 4f + seed, v * 4f);
                    edge = Mathf.Pow(Mathf.Max(0f, 1f - (a * a + b * b) / (reach * reach)), .5f);
                }
                float lump = .55f + .75f * Mathf.PerlinNoise(u * size.x * 1.6f + seed, v * size.z * 1.6f);
                int p = j * (columns + 1) + i;
                points[p] = new Vector3(u - .5f, edge * lump, v - .5f);
                uv[p] = new Vector2(u, v);
                if (i == columns || j == rows) continue;
                int t = (j * columns + i) * 6, up = p + columns + 1;
                triangles[t] = p; triangles[t + 1] = up; triangles[t + 2] = up + 1;
                triangles[t + 3] = p; triangles[t + 4] = up + 1; triangles[t + 5] = p + 1;
            }
        var mesh = new Mesh { name = name, vertices = points, uv = uv, triangles = triangles };
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        snow.GetComponent<MeshFilter>().sharedMesh = mesh;
        return snow;
    }

    // Carved panels on the plate door. They ride up with it.
    public static void CarveDoor(Transform door)
    {
        foreach (float x in new[] { -.25f, .25f })
            foreach (float y in new[] { -.26f, .22f })
            {
                Shape(door, PrimitiveType.Cube, "Panel", WalnutLight, new Vector3(x, y, -.53f), new Vector3(.36f, .36f, .08f));
                Shape(door, PrimitiveType.Cube, "Rosette", Copper, new Vector3(x, y, -.59f), new Vector3(.12f, .12f, .08f))
                    .transform.localRotation = Quaternion.Euler(0, 0, 45f);
            }
    }

    // Timber bands across a brick wall of the gate.
    public static void TimberWall(GameObject wall)
    {
        Paint(wall, Brick);
        foreach (float y in new[] { -.3f, .05f, .46f })
            Shape(wall.transform, PrimitiveType.Cube, "Beam", Walnut, new Vector3(0, y, -.52f), new Vector3(1f, .05f, .08f));
    }

    static void Samovar(Transform room, Vector3 position)
    {
        var pot = new GameObject("Samovar").transform;
        pot.SetParent(room, false);
        pot.localPosition = position;
        Cone(pot, "Foot", Copper, Vector3.zero, .35f, .18f, .25f);
        Shape(pot, PrimitiveType.Sphere, "Belly", Copper, new Vector3(0, .6f, 0), new Vector3(.85f, .8f, .85f));
        Cone(pot, "Neck", Tilla, new Vector3(0, .9f, 0), .26f, .2f, .35f);
        Cone(pot, "Chimney", Copper, new Vector3(0, 1.25f, 0), .12f, .2f, .28f);
        Shape(pot, PrimitiveType.Cylinder, "Spout", Tilla, new Vector3(.48f, .72f, 0), new Vector3(.1f, .28f, .1f))
            .transform.localRotation = Quaternion.Euler(0, 0, -55f);
    }

    static GameObject Shape(Transform parent, PrimitiveType type, string name, Color color, Vector3 position, Vector3 size)
    {
        var shape = GameObject.CreatePrimitive(type);
        shape.name = name;
        Object.DestroyImmediate(shape.GetComponent<Collider>());
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = position;
        shape.transform.localScale = size;
        Paint(shape, color);
        return shape;
    }

    // A round shape that narrows from bottom to top, standing on "position".
    static GameObject Cone(Transform parent, string name, Color color, Vector3 position, float bottom, float top, float height)
    {
        const int sides = 16;
        var points = new Vector3[sides * 4];
        var triangles = new int[sides * 6];
        for (int i = 0; i < sides; i++)
        {
            float a = i * Mathf.PI * 2f / sides, b = (i + 1) * Mathf.PI * 2f / sides;
            var from = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            var to = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b));
            int p = i * 4, t = i * 6;
            points[p] = from * bottom;
            points[p + 1] = from * top + Vector3.up * height;
            points[p + 2] = to * top + Vector3.up * height;
            points[p + 3] = to * bottom;
            triangles[t] = p; triangles[t + 1] = p + 1; triangles[t + 2] = p + 2;
            triangles[t + 3] = p; triangles[t + 4] = p + 2; triangles[t + 5] = p + 3;
        }
        var cone = Shape(parent, PrimitiveType.Cube, name, color, position, Vector3.one);
        var mesh = new Mesh { name = name, vertices = points, triangles = triangles };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        cone.GetComponent<MeshFilter>().sharedMesh = mesh;
        return cone;
    }
}
