using System.Collections.Generic;
using UnityEngine;

// Builds one short curved oar blade from code: walnut grip, brass collar and a
// steel blade that hooks inward and swells into a broad leaf tip like a paddle.
public static class OarBlade
{
    // distance along the blade, half width
    static readonly Vector2[] Shape =
    {
        new Vector2(0.00f, 0.030f), new Vector2(0.12f, 0.035f), new Vector2(0.24f, 0.045f),
        new Vector2(0.36f, 0.075f), new Vector2(0.45f, 0.105f), new Vector2(0.52f, 0.100f),
        new Vector2(0.58f, 0.065f), new Vector2(0.66f, 0.002f)
    };

    public static void Build(Transform pivot, float side, Material source)
    {
        var blade = new GameObject(side < 0 ? "OarBladeLeft" : "OarBladeRight").transform;
        blade.SetParent(pivot, false);
        blade.localPosition = new Vector3(side * 0.6f, 0f, 0.25f);

        Piece(blade, "Grip", Strip(new[] { new Vector2(-0.24f, 0.028f), new Vector2(0f, 0.028f) }, 0f, 0.025f),
              source, new Color(0.30f, 0.17f, 0.08f));
        Piece(blade, "Collar", Strip(new[] { new Vector2(-0.02f, 0.055f), new Vector2(0.03f, 0.055f) }, 0f, 0.032f),
              source, new Color(0.72f, 0.52f, 0.20f));
        Piece(blade, "Edge", Strip(Shape, -side * 0.16f, 0.012f), source, new Color(0.75f, 0.83f, 0.88f));
    }

    static void Piece(Transform parent, string name, Mesh mesh, Material source, Color color)
    {
        var piece = new GameObject(name);
        piece.transform.SetParent(parent, false);
        piece.AddComponent<MeshFilter>().sharedMesh = mesh;
        var material = new Material(source);
        material.color = color;
        piece.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    // A flat solid along +Z that bends sideways by "curve" at its tip.
    static Mesh Strip(Vector2[] shape, float curve, float halfThick)
    {
        var points = new List<Vector3>();
        var triangles = new List<int>();
        float length = shape[shape.Length - 1].x;
        Vector3 up = Vector3.up * halfThick;

        Vector3 Edge(int i, float side)
        {
            float t = curve == 0f ? 0f : shape[i].x / length;
            return new Vector3(curve * t * t + side * shape[i].y, 0f, shape[i].x);
        }

        // Corners listed clockwise as seen from outside.
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int n = points.Count;
            points.AddRange(new[] { a, b, c, d });
            triangles.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 });
        }

        for (int i = 0; i < shape.Length - 1; i++)
        {
            Vector3 l0 = Edge(i, -1), r0 = Edge(i, 1), l1 = Edge(i + 1, -1), r1 = Edge(i + 1, 1);
            Quad(l0 + up, l1 + up, r1 + up, r0 + up);
            Quad(l0 - up, r0 - up, r1 - up, l1 - up);
            Quad(l0 - up, l1 - up, l1 + up, l0 + up);
            Quad(r0 + up, r1 + up, r1 - up, r0 - up);
        }
        Vector3 a0 = Edge(0, -1), b0 = Edge(0, 1);
        Quad(a0 - up, a0 + up, b0 + up, b0 - up);

        var mesh = new Mesh { name = "OarBladePart" };
        mesh.SetVertices(points);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }
}
