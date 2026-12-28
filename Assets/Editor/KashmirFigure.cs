using UnityEngine;

// Code-built Kashmiri people: shaped face, folded pheran, tilla work, headwear,
// and arms and legs on joints so CharacterAnimation can move them.
// Feet are at y = -1, the middle of the character's capsule is y = 0.
public static partial class KashmirArt
{
    class Look
    {
        public Color Pheran, Trim, Skin, Hair;
        public bool Woman, Beard;
        public string Headwear;       // "scarf", "karakul" or "turban"
    }

    static readonly Color Lip = new Color(0.66f, 0.33f, 0.30f);
    static readonly Color EyeWhite = new Color(0.93f, 0.91f, 0.87f);
    static readonly Color Iris = new Color(0.22f, 0.13f, 0.07f);
    static readonly Color Trouser = new Color(0.16f, 0.15f, 0.17f);
    static readonly Color Leather = new Color(0.23f, 0.12f, 0.06f);

    static Renderer Person(Transform body, Look look)
    {
        body.GetComponent<Renderer>().enabled = false;
        var figure = Joint(body, "Figure", Vector3.zero);

        foreach (float side in new[] { -1f, 1f })
        {
            var leg = Joint(figure, side < 0 ? "LegL" : "LegR", new Vector3(side * .13f, -.35f, 0));
            Lathe(leg, "Trouser", Trouser, Vector3.zero, 1f, 0f,
                  new Vector2(.07f, -.57f), new Vector2(.085f, -.35f), new Vector2(.12f, 0f));
            Shape(leg, PrimitiveType.Sphere, "Shoe", Leather, new Vector3(0, -.59f, .06f), new Vector3(.18f, .12f, .32f));
        }

        // The pheran: wide and loose, with deep folds near the hem.
        var pheran = Lathe(figure, "Pheran", look.Pheran, Vector3.zero, .72f, .09f,
            new Vector2(.46f, -.66f), new Vector2(.42f, -.45f), new Vector2(.34f, -.15f), new Vector2(.30f, .10f),
            new Vector2(.33f, .26f), new Vector2(.28f, .37f), new Vector2(.09f, .43f));
        Lathe(figure, "Hem", look.Trim, Vector3.zero, .72f, .09f, new Vector2(.468f, -.665f), new Vector2(.452f, -.585f));

        // Tilla embroidery: the neckline, the front opening and small paisley drops.
        Lathe(figure, "Collar", look.Trim, Vector3.zero, .8f, 0f, new Vector2(.14f, .405f), new Vector2(.105f, .445f));
        for (int i = 0; i < 7; i++)
        {
            float y = .36f - i * .055f;
            float front = .235f + (i < 3 ? -.02f + i * .012f : 0f);
            Shape(figure, PrimitiveType.Sphere, "Tilla", look.Trim, new Vector3(0, y, front), new Vector3(.035f, .045f, .02f));
            if (i > 3) continue;
            foreach (float side in new[] { -1f, 1f })
                Shape(figure, PrimitiveType.Sphere, "Tilla", look.Trim, new Vector3(side * (.05f + i * .022f), .365f - i * .045f, .215f + i * .006f),
                      new Vector3(.03f, .05f, .02f)).transform.localRotation = Quaternion.Euler(0, 0, side * 35f);
        }

        foreach (float side in new[] { -1f, 1f })
        {
            var arm = Joint(figure, side < 0 ? "ArmL" : "ArmR", new Vector3(side * .27f, .29f, 0));
            var hang = Joint(arm, "Hang", Vector3.zero);
            hang.localRotation = Quaternion.Euler(0, 0, side * 17f);
            Lathe(hang, "Sleeve", look.Pheran, Vector3.zero, 1f, .05f,
                  new Vector2(.11f, -.46f), new Vector2(.085f, -.24f), new Vector2(.11f, 0f), new Vector2(.02f, .07f));
            Lathe(hang, "Cuff", look.Trim, Vector3.zero, 1f, 0f, new Vector2(.116f, -.468f), new Vector2(.11f, -.425f));
            Shape(hang, PrimitiveType.Sphere, "Hand", look.Skin, new Vector3(0, -.52f, 0), new Vector3(.11f, .15f, .09f));
        }

        Head(figure, look);
        return pheran.GetComponent<Renderer>();
    }

    static void Head(Transform figure, Look look)
    {
        var head = Joint(figure, "Neck", new Vector3(0, .42f, 0));
        Lathe(head, "Throat", look.Skin, Vector3.zero, 1f, 0f, new Vector2(.08f, -.03f), new Vector2(.07f, .09f));
        // Chin, jaw, cheeks, brow and crown.
        Lathe(head, "Face", look.Skin, Vector3.zero, 1f, 0f,
              new Vector2(.012f, .045f), new Vector2(.085f, .06f), new Vector2(.14f, .11f), new Vector2(.175f, .18f),
              new Vector2(.19f, .26f), new Vector2(.19f, .33f), new Vector2(.16f, .41f), new Vector2(.09f, .455f), new Vector2(.005f, .47f));

        foreach (float side in new[] { -1f, 1f })
        {
            Shape(head, PrimitiveType.Sphere, "EyeWhite", EyeWhite, new Vector3(side * .068f, .262f, .172f), new Vector3(.062f, .034f, .03f));
            Shape(head, PrimitiveType.Sphere, "Iris", Iris, new Vector3(side * .066f, .262f, .187f), new Vector3(.027f, .028f, .012f));
            Shape(head, PrimitiveType.Sphere, "Brow", look.Hair, new Vector3(side * .072f, .303f, .183f), new Vector3(.085f, .017f, .022f))
                .transform.localRotation = Quaternion.Euler(0, side * 18f, -side * 7f);
            Shape(head, PrimitiveType.Sphere, "Ear", look.Skin, new Vector3(side * .19f, .245f, 0), new Vector3(.04f, .09f, .065f));
            if (look.Woman)   // dangling silver earrings
                Shape(head, PrimitiveType.Sphere, "Earring", new Color(0.82f, 0.82f, 0.86f), new Vector3(side * .2f, .165f, .02f), new Vector3(.035f, .07f, .035f));
        }
        // A long straight nose.
        Shape(head, PrimitiveType.Sphere, "Bridge", look.Skin, new Vector3(0, .232f, .186f), new Vector3(.034f, .11f, .045f))
            .transform.localRotation = Quaternion.Euler(-14f, 0, 0);
        Shape(head, PrimitiveType.Sphere, "NoseTip", look.Skin, new Vector3(0, .195f, .198f), new Vector3(.05f, .036f, .045f));
        Shape(head, PrimitiveType.Sphere, "Lips", look.Woman ? Lip : Lip * .9f, new Vector3(0, .138f, .167f), new Vector3(.078f, .025f, .025f));

        if (look.Beard)
        {
            Lathe(head, "Beard", look.Hair, new Vector3(0, 0, .022f), 1f, .04f,
                  new Vector2(.02f, -.035f), new Vector2(.09f, .01f), new Vector2(.15f, .09f), new Vector2(.172f, .125f));
            Shape(head, PrimitiveType.Sphere, "Moustache", look.Hair, new Vector3(0, .158f, .182f), new Vector3(.115f, .028f, .035f));
        }

        switch (look.Headwear)
        {
            case "scarf":
                Shape(head, PrimitiveType.Sphere, "HairFront", look.Hair, new Vector3(0, .375f, .035f), new Vector3(.34f, .1f, .29f));
                Shape(head, PrimitiveType.Sphere, "ScarfTop", Cream, new Vector3(0, .405f, -.025f), new Vector3(.45f, .22f, .43f));
                Lathe(head, "ScarfFall", Cream, new Vector3(0, 0, -.085f), .65f, .07f,
                      new Vector2(.27f, -.17f), new Vector2(.24f, .08f), new Vector2(.215f, .3f), new Vector2(.14f, .45f));
                Lathe(head, "ScarfBand", look.Trim, new Vector3(0, 0, -.02f), 1f, 0f, new Vector2(.196f, .375f), new Vector2(.182f, .41f));
                break;
            case "karakul":   // the folded lambskin cap
                Lathe(head, "Cap", Dark, new Vector3(0, 0, -.01f), 1.12f, .03f,
                      new Vector2(.198f, .355f), new Vector2(.205f, .45f), new Vector2(.16f, .53f), new Vector2(.02f, .545f));
                break;
            default:          // a wound white turban
                for (int i = 0; i < 3; i++)
                    Shape(head, PrimitiveType.Sphere, "Turban", Cream * (1f - i * .05f), new Vector3(0, .39f + i * .055f, -.01f),
                          new Vector3(.45f - i * .07f, .13f, .45f - i * .07f)).transform.localRotation = Quaternion.Euler(i * 7f - 7f, 0, i * 9f - 9f);
                break;
        }
    }

    static Transform Joint(Transform parent, string name, Vector3 position)
    {
        var joint = new GameObject(name).transform;
        joint.SetParent(parent, false);
        joint.localPosition = position;
        return joint;
    }

    // A smooth shape spun around the upright axis. profile = (radius, height), bottom to top.
    // depth squashes front to back; fold adds cloth folds that are strongest at the bottom.
    static GameObject Lathe(Transform parent, string name, Color color, Vector3 position, float depth, float fold, params Vector2[] profile)
    {
        const int sides = 40;
        int rows = profile.Length;
        var points = new Vector3[(sides + 1) * rows];
        var uv = new Vector2[points.Length];
        var triangles = new int[sides * (rows - 1) * 6];
        for (int j = 0; j < rows; j++)
            for (int i = 0; i <= sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides;
                float wave = 1f + fold * (1f - j / (float)rows) * Mathf.Sin(a * 9f);
                float r = profile[j].x * wave;
                int p = j * (sides + 1) + i;
                points[p] = new Vector3(Mathf.Cos(a) * r, profile[j].y, Mathf.Sin(a) * r * depth);
                uv[p] = new Vector2(i / (float)sides, j / (float)(rows - 1));
                if (i == sides || j == rows - 1) continue;
                int t = (j * sides + i) * 6, up = p + sides + 1;
                triangles[t] = p; triangles[t + 1] = up; triangles[t + 2] = up + 1;
                triangles[t + 3] = p; triangles[t + 4] = up + 1; triangles[t + 5] = p + 1;
            }
        var shape = Shape(parent, PrimitiveType.Cube, name, color, position, Vector3.one);
        var mesh = new Mesh { name = name, vertices = points, uv = uv, triangles = triangles };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        shape.GetComponent<MeshFilter>().sharedMesh = mesh;
        return shape;
    }
}
