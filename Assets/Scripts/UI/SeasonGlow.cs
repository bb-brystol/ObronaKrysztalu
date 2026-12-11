using UnityEngine;

public class SeasonGlow
{
    readonly Texture2D edge;
    readonly Texture2D frost;
    readonly Texture2D radial;

    public SeasonGlow()
    {
        edge = Build(160, 90, EdgeAlpha);
        frost = Build(320, 180, FrostAlpha);
        radial = Build(128, 128, RadialAlpha);
    }

    public void Draw(SeasonStyle style, float time)
    {
        if (Event.current.type != EventType.Repaint) return;
        Color saved = GUI.color;
        Matrix4x4 matrix = GUI.matrix;
        GUI.matrix = Matrix4x4.identity;
        float w = Screen.width;
        float h = Screen.height;
        float pulse = 0.85f + 0.15f * Mathf.Sin(time * 1.6f);
        Color edgeColor = style.Glow;
        edgeColor.a *= pulse;
        GUI.color = edgeColor;
        GUI.DrawTexture(new Rect(0f, 0f, w, h), style.GlowStyle == 3 ? frost : edge, ScaleMode.StretchToFill);
        if (style.GlowStyle == 3)
        {
            Color cold = style.Glow;
            cold.a *= 0.35f;
            GUI.color = cold;
            GUI.DrawTexture(new Rect(0f, 0f, w, h), edge, ScaleMode.StretchToFill);
        }
        Color corner = style.CornerGlow;
        if (corner.a > 0f)
        {
            float size = h * (style.GlowStyle == 1 ? 1.3f : 1f) * (0.95f + 0.05f * Mathf.Sin(time * 2.2f));
            corner.a *= 0.8f + 0.2f * Mathf.Sin(time * 1.3f + 1f);
            GUI.color = corner;
            Vector2 anchor = style.GlowStyle == 2 ? new Vector2(0f, h) : style.GlowStyle == 0 ? Vector2.zero : new Vector2(w, 0f);
            GUI.DrawTexture(new Rect(anchor.x - size * 0.5f, anchor.y - size * 0.5f, size, size), radial, ScaleMode.StretchToFill);
        }
        GUI.color = saved;
        GUI.matrix = matrix;
    }

    static Texture2D Build(int width, int height, System.Func<float, float, float> alpha)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        Color32[] pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float a = Mathf.Clamp01(alpha((x + 0.5f) / width, (y + 0.5f) / height));
                pixels[y * width + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply(false);
        return texture;
    }

    static float EdgeDistance(float u, float v)
    {
        float dx = Mathf.Min(u, 1f - u) * 16f / 9f;
        float dy = Mathf.Min(v, 1f - v);
        return Mathf.Min(dx, dy);
    }

    static float EdgeAlpha(float u, float v)
    {
        float d = EdgeDistance(u, v);
        float t = Mathf.Clamp01(1f - d / 0.26f);
        return Mathf.Pow(t, 1.6f);
    }

    static float FrostAlpha(float u, float v)
    {
        float d = EdgeDistance(u, v);
        float noise = Mathf.PerlinNoise(u * 18f, v * 10f) * 0.6f + Mathf.PerlinNoise(u * 60f, v * 34f) * 0.4f;
        float reach = 0.05f + noise * 0.11f;
        if (d > reach) return 0f;
        float t = 1f - d / reach;
        float crystals = Mathf.PerlinNoise(u * 140f, v * 80f) > 0.55f ? 1f : 0.7f;
        return Mathf.Pow(t, 0.6f) * crystals;
    }

    static float RadialAlpha(float u, float v)
    {
        float r = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f)) * 2f;
        float t = Mathf.Clamp01(1f - r);
        return t * t;
    }
}
