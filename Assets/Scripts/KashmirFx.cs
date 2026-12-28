using UnityEngine;

// Magic effects drawn from Kashmir: chinar leaves, Dal lotus (pamposh),
// the kangri fire pot and the icicles of Chillai Kalan. All built from code.
public class KashmirFx : MonoBehaviour
{
    public static readonly Color[] Autumn =
        { new Color(0.80f, 0.16f, 0.05f), new Color(0.95f, 0.45f, 0.05f), new Color(0.90f, 0.70f, 0.10f) };
    static readonly Color Pink = new Color(0.95f, 0.45f, 0.65f);
    static readonly Color PadGreen = new Color(0.15f, 0.45f, 0.2f);
    static readonly Color Snow = new Color(0.93f, 0.97f, 1f);
    static readonly Color Wicker = new Color(0.55f, 0.36f, 0.14f);
    static readonly Color Clay = new Color(0.60f, 0.25f, 0.14f);

    // Outlines seen from above (x, z).
    public static readonly Vector2[] ChinarLeaf =
    {
        new Vector2(0f, .50f), new Vector2(.08f, .24f), new Vector2(.20f, .30f), new Vector2(.17f, .12f),
        new Vector2(.48f, .18f), new Vector2(.34f, .02f), new Vector2(.44f, -.08f), new Vector2(.16f, -.10f),
        new Vector2(.24f, -.34f), new Vector2(.03f, -.20f), new Vector2(.025f, -.48f), new Vector2(-.025f, -.48f),
        new Vector2(-.03f, -.20f), new Vector2(-.24f, -.34f), new Vector2(-.16f, -.10f), new Vector2(-.44f, -.08f),
        new Vector2(-.34f, .02f), new Vector2(-.48f, .18f), new Vector2(-.17f, .12f), new Vector2(-.20f, .30f),
        new Vector2(-.08f, .24f)
    };
    static readonly Vector2[] LotusPetal =
    {
        new Vector2(0f, 0f), new Vector2(.15f, .18f), new Vector2(.14f, .36f), new Vector2(0f, .56f),
        new Vector2(-.14f, .36f), new Vector2(-.15f, .18f)
    };

    Vector3 velocity;
    Vector3 spin;
    float fall;
    float life;

    // Chinar leaves flung outward: slams, casts and the final storm.
    public static void Leaves(Vector3 centre, int count, float radius)
    {
        for (int i = 0; i < count; i++)
        {
            var leaf = Flat("ChinarLeaf", ChinarLeaf, Autumn[i % Autumn.Length], Random.Range(0.35f, 0.7f));
            leaf.transform.position = centre;
            Vector2 way = Random.insideUnitCircle.normalized * Random.Range(0.4f, 1f) * radius;
            Move(leaf, new Vector3(way.x, Random.Range(2f, 5f), way.y), 7f, 1.1f);
        }
    }

    // A ring of chinar leaves that circles the hero. Destroy it to stop.
    public static Transform LeafHalo(Transform hero)
    {
        var halo = new GameObject("LeafHalo").transform;
        halo.SetParent(hero, false);
        for (int i = 0; i < 14; i++)
        {
            var leaf = Flat("ChinarLeaf", ChinarLeaf, Autumn[i % Autumn.Length], 0.35f).transform;
            leaf.SetParent(halo, false);
            float a = i * Mathf.PI * 2f / 14f;
            leaf.localPosition = new Vector3(Mathf.Cos(a) * 1.3f, -0.6f + (i % 4) * 0.4f, Mathf.Sin(a) * 1.3f);
            leaf.localRotation = Quaternion.Euler(Random.Range(-60f, 60f), i * 40f, 30f);
        }
        return halo;
    }

    // A lotus flower on its pad that opens on the water, then fades.
    public static void Lotus(Vector3 position, float size)
    {
        var flower = new GameObject("Lotus");
        flower.transform.position = position;
        for (int i = 0; i < 16; i++)
        {
            bool pad = i < 6, inner = i >= 11;
            var petal = Flat("Petal", LotusPetal, pad ? PadGreen : inner ? Snow : Pink,
                             size * (pad ? 1.6f : inner ? 0.7f : 1.1f)).transform;
            petal.SetParent(flower.transform, false);
            petal.localRotation = Quaternion.Euler(pad ? 0f : inner ? -55f : -25f, i * (pad ? 60f : 72f), 0f);
        }
        Move(flower, Vector3.zero, 0f, 1.2f);
        flower.GetComponent<KashmirFx>().spin = Vector3.up * 60f;
    }

    // Snowflakes drifting down over an area.
    public static void Snowfall(Vector3 centre, int count, float radius)
    {
        for (int i = 0; i < count; i++)
        {
            var flake = Flyer.Shape(PrimitiveType.Sphere, Snow, Vector3.one * Random.Range(0.06f, 0.14f));
            Vector2 spot = Random.insideUnitCircle * radius;
            flake.transform.position = centre + new Vector3(spot.x, Random.Range(1.5f, 4f), spot.y);
            Move(flake, new Vector3(Random.Range(-1f, 1f), -2f, Random.Range(-1f, 1f)), 0f, 1.5f);
        }
    }

    // A crown of icicles around a raider's feet.
    public static GameObject Icicles(Transform raider)
    {
        var crown = new GameObject("Icicles");
        crown.transform.SetParent(raider, false);
        for (int i = 0; i < 9; i++)
        {
            float a = i * Mathf.PI * 2f / 9f;
            var spike = Spike(Snow, 0.14f, 0.5f + (i % 3) * 0.3f).transform;
            spike.SetParent(crown.transform, false);
            spike.localPosition = new Vector3(Mathf.Cos(a) * 0.55f, -1f, Mathf.Sin(a) * 0.55f);
            spike.localRotation = Quaternion.Euler(Mathf.Sin(a) * 18f, 0f, -Mathf.Cos(a) * 18f);
        }
        return crown;
    }

    // A kangri: wicker basket, clay pot, glowing coals and a looped handle.
    public static void Kangri(Transform parent, Vector3 position)
    {
        var pot = new GameObject("Kangri").transform;
        pot.SetParent(parent, false);
        pot.localPosition = position;
        Part(pot, PrimitiveType.Sphere, Wicker, new Vector3(0, .22f, 0), new Vector3(.5f, .42f, .5f), 0f);
        Part(pot, PrimitiveType.Cylinder, Clay, new Vector3(0, .42f, 0), new Vector3(.42f, .05f, .42f), 0f);
        Part(pot, PrimitiveType.Sphere, Autumn[1], new Vector3(0, .47f, 0), new Vector3(.32f, .12f, .32f), 0f);
        Part(pot, PrimitiveType.Cube, Wicker, new Vector3(-.22f, .65f, 0), new Vector3(.04f, .45f, .04f), -20f);
        Part(pot, PrimitiveType.Cube, Wicker, new Vector3(.22f, .65f, 0), new Vector3(.04f, .45f, .04f), 20f);
        Part(pot, PrimitiveType.Cube, Wicker, new Vector3(0, .86f, 0), new Vector3(.32f, .04f, .04f), 0f);
    }

    static void Part(Transform parent, PrimitiveType type, Color color, Vector3 position, Vector3 size, float lean)
    {
        var part = Flyer.Shape(type, color, size).transform;
        part.SetParent(parent, false);
        part.localPosition = position;
        part.localRotation = Quaternion.Euler(0f, 0f, lean);
    }

    static void Move(GameObject thing, Vector3 velocity, float fall, float life)
    {
        var fx = thing.AddComponent<KashmirFx>();
        fx.velocity = velocity;
        fx.fall = fall;
        fx.life = life;
        fx.spin = fall > 0f ? Random.insideUnitSphere * 360f : Vector3.zero;
    }

    // A flat shape visible from both sides.
    static GameObject Flat(string name, Vector2[] outline, Color color, float size)
    {
        int n = outline.Length;
        Vector2 middle = Vector2.zero;
        foreach (var p in outline) middle += p / n;
        if (name == "ChinarLeaf") middle = Vector2.zero;

        var points = new Vector3[(n + 1) * 2];
        var triangles = new int[n * 6];
        for (int side = 0; side < 2; side++)
        {
            int start = side * (n + 1);
            points[start] = new Vector3(middle.x, 0f, middle.y) * size;
            for (int i = 0; i < n; i++)
            {
                points[start + 1 + i] = new Vector3(outline[i].x, 0f, outline[i].y) * size;
                int t = (side * n + i) * 3, a = start + 1 + i, b = start + 1 + (i + 1) % n;
                triangles[t] = start;
                triangles[t + 1] = side == 0 ? a : b;
                triangles[t + 2] = side == 0 ? b : a;
            }
        }
        return Solid(name, points, triangles, color);
    }

    // A four-sided icicle pointing up.
    static GameObject Spike(Color color, float width, float height)
    {
        var points = new Vector3[12];
        var triangles = new int[12];
        Vector3[] foot = { new Vector3(-width, 0, -width), new Vector3(-width, 0, width),
                           new Vector3(width, 0, width), new Vector3(width, 0, -width) };
        for (int i = 0; i < 4; i++)
        {
            points[i * 3] = foot[i];
            points[i * 3 + 1] = Vector3.up * height;
            points[i * 3 + 2] = foot[(i + 1) % 4];
            for (int j = 0; j < 3; j++) triangles[i * 3 + j] = i * 3 + 2 - j;
        }
        return Solid("Icicle", points, triangles, color);
    }

    static GameObject Solid(string name, Vector3[] points, int[] triangles, Color color)
    {
        // Borrow the material of a built-in shape so it matches the render pipeline.
        var thing = Flyer.Shape(PrimitiveType.Cube, color, Vector3.one);
        thing.name = name;
        var mesh = new Mesh { vertices = points, triangles = triangles };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        thing.GetComponent<MeshFilter>().mesh = mesh;
        return thing;
    }

    void Update()
    {
        velocity.y -= fall * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
        transform.Rotate(spin * Time.deltaTime);
        life -= Time.deltaTime;
        if (life <= 0f) Destroy(gameObject);
    }
}
