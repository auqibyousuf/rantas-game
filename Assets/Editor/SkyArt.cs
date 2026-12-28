using UnityEngine;

// A winter sky painted from code, all the way round: clouds, two snowy
// mountain ranges and a fort on a hill ahead. Used as the skybox, so fog
// does not hide it.
public static class SkyArt
{
    const int Width = 2048, Height = 1024;

    static readonly Color Zenith = new Color(0.27f, 0.42f, 0.68f);
    static readonly Color Horizon = new Color(0.62f, 0.69f, 0.80f);
    static readonly Color Cloud = new Color(0.93f, 0.92f, 0.93f);
    static readonly Color FarRock = new Color(0.38f, 0.47f, 0.64f);
    static readonly Color NearRock = new Color(0.22f, 0.29f, 0.42f);
    static readonly Color SnowLight = new Color(0.93f, 0.94f, 0.98f);
    static readonly Color Hill = new Color(0.20f, 0.20f, 0.22f);
    static readonly Color FortStone = new Color(0.36f, 0.28f, 0.25f);

    public static void Apply(Camera cam)
    {
        var shader = Shader.Find("Skybox/Panoramic");
        if (shader == null)
        {
            Debug.LogWarning("Skybox/Panoramic shader not found; keeping a plain sky.");
            return;
        }
        var sky = new Material(shader) { mainTexture = Paint() };
        RenderSettings.skybox = sky;
        cam.clearFlags = CameraClearFlags.Skybox;
    }

    static Texture2D Paint()
    {
        var pixels = new Color[Width * Height];
        for (int x = 0; x < Width; x++)
        {
            float u = x / (float)Width;
            float around = (0.5f - u) * Mathf.PI * 2f;      // matches the panoramic shader
            float cx = Mathf.Cos(around), cz = Mathf.Sin(around);

            // Ridge heights in degrees above the horizon.
            float far = 11f + 13f * Ridge(cx, cz, 2.2f, 3f);
            float near = 5f + 10f * Ridge(cx, cz, 3.4f, 17f);
            float snowLine = 11f + 4f * Noise(cx, cz, 14f, 5f);

            // The fort hill, straight ahead (+Z is u = 0.25).
            float off = (u - 0.25f) * 360f;                 // degrees from straight ahead
            float hill = 15f * Mathf.Exp(-off * off / 260f) + Noise(cx, cz, 40f, 9f) * 0.8f;
            float wall = 0f;
            if (Mathf.Abs(off) < 9f) wall = Mathf.Repeat(off, 1.2f) < 0.7f ? 1.9f : 1.3f;         // battlements
            if (Mathf.Abs(Mathf.Abs(off) - 8f) < 1.3f || Mathf.Abs(off) < 1.6f) wall = 3.4f;     // towers

            for (int y = 0; y < Height; y++)
            {
                float el = (y / (float)Height - 0.5f) * 180f;
                float up = Mathf.Clamp01(el / 70f);
                Color colour = Color.Lerp(Horizon, Zenith, Mathf.Sqrt(up));

                if (el > 2f)
                {
                    float rad = el * Mathf.PI / 180f;
                    float spread = Mathf.Cos(rad) / (Mathf.Sin(rad) + 0.25f);
                    float puff = Clouds(cx * spread, cz * spread);
                    float cover = Mathf.Clamp01((puff - 0.48f) * 3.2f) * Mathf.Clamp01((el - 2f) / 10f);
                    colour = Color.Lerp(colour, Cloud, cover * 0.85f);
                }

                float streak = Mathf.PerlinNoise(u * 260f + el * 0.9f, el * 0.35f);   // gullies on the slopes
                if (el < far)
                {
                    bool snow = el > snowLine - 1f + streak * 4f;
                    colour = snow ? Color.Lerp(SnowLight, FarRock, streak * 0.45f) : FarRock;
                    colour = Color.Lerp(colour, Horizon, 0.25f);
                }
                if (el < near)
                {
                    bool snow = el > near - 4f + streak * 3.5f;
                    colour = snow ? Color.Lerp(SnowLight, NearRock, streak * 0.55f) : NearRock * (0.85f + streak * 0.3f);
                }
                if (hill > 1f && el < hill) colour = Color.Lerp(Hill, SnowLight, streak > 0.66f ? 0.55f : 0f);
                if (wall > 0f && el >= hill - 0.3f && el < hill + wall) colour = FortStone * (0.9f + streak * 0.25f);

                // Haze at the foot of everything, matching the fog.
                if (el < 6f) colour = Color.Lerp(Horizon, colour, Mathf.Clamp01(el / 6f));
                colour.a = 1f;
                pixels[y * Width + x] = colour;
            }
        }
        var texture = new Texture2D(Width, Height) { name = "WinterSky", wrapMode = TextureWrapMode.Repeat };
        texture.SetPixels(pixels);
        texture.Apply();
        return texture;
    }

    // Noise around a circle, so the two ends of the sky join up.
    static float Noise(float cx, float cz, float scale, float seed) =>
        Mathf.PerlinNoise(cx * scale + seed + 20f, cz * scale + seed + 20f);

    static float Ridge(float cx, float cz, float scale, float seed)
    {
        float height = 0f, weight = 0.6f;
        for (int i = 0; i < 4; i++)
        {
            height += weight * (1f - Mathf.Abs(Noise(cx, cz, scale, seed + i * 7f) * 2f - 1f));   // sharp peaks
            scale *= 2.3f;
            weight *= 0.45f;
        }
        return Mathf.Clamp01(height);
    }

    static float Clouds(float x, float z)
    {
        float total = 0f, weight = 0.55f, scale = 1.3f;
        for (int i = 0; i < 4; i++)
        {
            total += weight * Mathf.PerlinNoise(x * scale + 31f + i * 5f, z * scale * 1.6f + 47f);
            scale *= 2.1f;
            weight *= 0.5f;
        }
        return total;
    }
}
