using System.Collections.Generic;
using UnityEngine;

public enum Season { Spring, Summer, Autumn, Winter }

public class SeasonStyle
{
    public string Name;
    public string Theme;
    public Color TileTint;
    public Color DecorTint;
    public Color Sky;
    public Color SunColor;
    public float SunIntensity;
    public Color Ambient;
    public Color Label;
    public Color ParticleA;
    public Color ParticleB;
    public float ParticleRate;
    public float FallSpeed;
    public Color Glow;
    public Color CornerGlow;
    public int GlowStyle;

    static readonly Dictionary<Season, SeasonStyle> styles = new Dictionary<Season, SeasonStyle>
    {
        {
            Season.Spring, new SeasonStyle
            {
                Name = "Wiosna",
                Theme = "",
                TileTint = new Color(0.8f, 1f, 0.72f),
                DecorTint = Color.white,
                Sky = new Color(0.72f, 0.88f, 0.98f),
                SunColor = new Color(1f, 0.98f, 0.92f),
                SunIntensity = 1.1f,
                Ambient = new Color(0.58f, 0.62f, 0.66f),
                Label = new Color(0.35f, 0.7f, 0.3f),
                ParticleA = new Color(1f, 0.72f, 0.85f),
                ParticleB = new Color(1f, 0.95f, 0.97f),
                ParticleRate = 30f,
                FallSpeed = 0.6f,
                Glow = new Color(1f, 0.55f, 0.8f, 0.7f),
                CornerGlow = new Color(1f, 0.95f, 0.8f, 0.4f),
                GlowStyle = 0
            }
        },
        {
            Season.Summer, new SeasonStyle
            {
                Name = "Lato",
                Theme = "",
                TileTint = new Color(1.2f, 0.95f, 0.4f),
                DecorTint = new Color(0.95f, 1f, 0.55f),
                Sky = new Color(0.45f, 0.74f, 1f),
                SunColor = new Color(1f, 0.93f, 0.75f),
                SunIntensity = 1.3f,
                Ambient = new Color(0.6f, 0.6f, 0.58f),
                Label = new Color(0.9f, 0.6f, 0.05f),
                ParticleA = Color.clear,
                ParticleB = Color.clear,
                ParticleRate = 0f,
                FallSpeed = 0f,
                Glow = new Color(1f, 0.6f, 0.1f, 0.6f),
                CornerGlow = new Color(1f, 0.92f, 0.45f, 0.75f),
                GlowStyle = 1
            }
        },
        {
            Season.Autumn, new SeasonStyle
            {
                Name = "Jesień",
                Theme = "",
                TileTint = new Color(1f, 0.7f, 0.38f),
                DecorTint = new Color(1f, 0.62f, 0.32f),
                Sky = new Color(0.86f, 0.77f, 0.64f),
                SunColor = new Color(1f, 0.8f, 0.58f),
                SunIntensity = 1f,
                Ambient = new Color(0.6f, 0.54f, 0.5f),
                Label = new Color(0.85f, 0.4f, 0.1f),
                ParticleA = new Color(0.95f, 0.45f, 0.1f),
                ParticleB = new Color(0.95f, 0.8f, 0.2f),
                ParticleRate = 35f,
                FallSpeed = 0.9f,
                Glow = new Color(1f, 0.6f, 0.05f, 0.75f),
                CornerGlow = new Color(1f, 0.78f, 0.3f, 0.5f),
                GlowStyle = 2
            }
        },
        {
            Season.Winter, new SeasonStyle
            {
                Name = "Zima",
                Theme = "snow-",
                TileTint = Color.white,
                DecorTint = Color.white,
                Sky = new Color(0.78f, 0.87f, 0.96f),
                SunColor = new Color(0.9f, 0.95f, 1f),
                SunIntensity = 1.05f,
                Ambient = new Color(0.6f, 0.65f, 0.75f),
                Label = new Color(0.3f, 0.55f, 0.9f),
                ParticleA = Color.white,
                ParticleB = new Color(0.85f, 0.92f, 1f),
                ParticleRate = 90f,
                FallSpeed = 0.8f,
                Glow = new Color(0.85f, 0.95f, 1f, 0.9f),
                CornerGlow = Color.clear,
                GlowStyle = 3
            }
        }
    };

    public static SeasonStyle For(Season season)
    {
        return styles[season];
    }
}
