using System.Collections.Generic;
using UnityEngine;

public enum EnemyKind { Scout, Runner, Tank, Splitter, Healer, Cruiser, Mothership }

public enum TowerKind { Turret, Ballista, Cannon, Catapult }

public enum TowerSkill { Speed, Range, Damage }

public class EnemyStats
{
    public string Name;
    public string Model;
    public float Health;
    public float Speed;
    public int Reward;
    public int Damage;
    public float Size;
    public Color Color;
    public bool Boss;
    public EnemyKind SplitInto;
    public int SplitCount;
    public float HealRadius;
    public float HealPercent;
}

public class TowerStats
{
    public string Name;
    public string Description;
    public string Bottom;
    public string Middle;
    public string Top;
    public string Weapon;
    public string Ammo;
    public float AmmoSize;
    public int Cost;
    public float Range;
    public float Damage;
    public float Interval;
    public float ProjectileSpeed;
    public float Splash;
    public bool Arc;
    public string Sound;
}

public class SpawnGroup
{
    public EnemyKind Kind;
    public int Count;
    public float Interval;
    public float Delay;
    public int Path;
}

public class WaveDefinition
{
    public List<SpawnGroup> Groups = new List<SpawnGroup>();
}

public class LevelDefinition
{
    public string Name;
    public string Tag;
    public string Story;
    public Season Season;
    public string Theme
    {
        get { return Style.Theme; }
    }
    public SeasonStyle Style
    {
        get { return SeasonStyle.For(Season); }
    }
    public int Width;
    public int Height;
    public Vector2Int[][] Paths;
    public int StartGold;
    public float HealthMultiplier;
    public int Seed;
    public int Deposits;
    public Vector2 LakeCenter;
    public Vector2 LakeSize;
    public List<WaveDefinition> Waves;
}

public static class GameData
{
    public const int MaxSkillLevel = 3;
    public const int MaxSkillPaths = 2;
    public const float MeteorCooldown = 30f;
    public const float MeteorRadius = 1.6f;
    public const float MeteorDamage = 150f;

    public const string EndingText = "Statek matka zniszczony. Kraina jest bezpieczna. Dziękujemy za grę!";

    public static readonly Dictionary<EnemyKind, EnemyStats> Enemies = new Dictionary<EnemyKind, EnemyStats>
    {
        { EnemyKind.Scout, new EnemyStats { Name = "Zwiadowca", Model = "enemy-ufo-a", Health = 30f, Speed = 1.4f, Reward = 5, Damage = 1, Size = 0.5f, Color = new Color(0.55f, 0.85f, 0.45f) } },
        { EnemyKind.Runner, new EnemyStats { Name = "Szybki", Model = "enemy-ufo-b", Health = 20f, Speed = 2.6f, Reward = 5, Damage = 1, Size = 0.42f, Color = new Color(0.95f, 0.8f, 0.3f) } },
        { EnemyKind.Tank, new EnemyStats { Name = "Pancerny", Model = "enemy-ufo-c", Health = 120f, Speed = 0.9f, Reward = 14, Damage = 3, Size = 0.66f, Color = new Color(0.6f, 0.6f, 0.75f) } },
        { EnemyKind.Splitter, new EnemyStats { Name = "Rozpadacz", Model = "enemy-ufo-a-weapon", Health = 60f, Speed = 1.2f, Reward = 6, Damage = 2, Size = 0.6f, Color = new Color(0.5f, 0.9f, 0.9f), SplitInto = EnemyKind.Scout, SplitCount = 2 } },
        { EnemyKind.Healer, new EnemyStats { Name = "Medyk", Model = "enemy-ufo-c-weapon", Health = 70f, Speed = 1.1f, Reward = 10, Damage = 1, Size = 0.56f, Color = new Color(0.4f, 1f, 0.5f), HealRadius = 1.6f, HealPercent = 0.12f } },
        { EnemyKind.Cruiser, new EnemyStats { Name = "Krążownik", Model = "enemy-ufo-d", Health = 650f, Speed = 0.65f, Reward = 60, Damage = 8, Size = 0.95f, Color = new Color(0.85f, 0.5f, 0.95f), Boss = true } },
        { EnemyKind.Mothership, new EnemyStats { Name = "Statek matka", Model = "enemy-ufo-d", Health = 1500f, Speed = 0.5f, Reward = 200, Damage = 10, Size = 1.4f, Color = new Color(0.9f, 0.35f, 0.9f), Boss = true } }
    };

    public static readonly Dictionary<TowerKind, TowerStats> Towers = new Dictionary<TowerKind, TowerStats>
    {
        {
            TowerKind.Turret, new TowerStats
            {
                Name = "Działko", Description = "Szybko strzela. Małe obrażenia.",
                Bottom = "tower-round-bottom-a", Middle = "tower-round-middle-a", Top = "tower-round-top-a",
                Weapon = "weapon-turret", Ammo = "weapon-ammo-bullet", AmmoSize = 0.12f,
                Cost = 50, Range = 2.5f, Damage = 5f, Interval = 0.3f, ProjectileSpeed = 16f, Splash = 0f, Arc = false,
                Sound = "impactMetal_light_000"
            }
        },
        {
            TowerKind.Ballista, new TowerStats
            {
                Name = "Balista", Description = "Duży zasięg. Mocne strzały.",
                Bottom = "tower-round-bottom-b", Middle = "tower-round-middle-b", Top = "tower-round-top-b",
                Weapon = "weapon-ballista", Ammo = "weapon-ammo-arrow", AmmoSize = 0.35f,
                Cost = 75, Range = 3.6f, Damage = 20f, Interval = 1f, ProjectileSpeed = 14f, Splash = 0f, Arc = false,
                Sound = "impactGeneric_light_000"
            }
        },
        {
            TowerKind.Cannon, new TowerStats
            {
                Name = "Armata", Description = "Kule ranią kilku wrogów.",
                Bottom = "tower-square-bottom-a", Middle = "tower-square-middle-a", Top = "tower-square-top-a",
                Weapon = "weapon-cannon", Ammo = "weapon-ammo-cannonball", AmmoSize = 0.18f,
                Cost = 100, Range = 2.8f, Damage = 30f, Interval = 1.5f, ProjectileSpeed = 12f, Splash = 0.9f, Arc = false,
                Sound = "impactMetal_heavy_000"
            }
        },
        {
            TowerKind.Catapult, new TowerStats
            {
                Name = "Katapulta", Description = "Bardzo daleko. Rani całe grupy.",
                Bottom = "tower-square-bottom-b", Middle = "tower-square-middle-b", Top = "tower-square-top-b",
                Weapon = "weapon-catapult", Ammo = "weapon-ammo-boulder", AmmoSize = 0.26f,
                Cost = 130, Range = 4.2f, Damage = 28f, Interval = 2.4f, ProjectileSpeed = 6f, Splash = 1.4f, Arc = true,
                Sound = "impactMining_000"
            }
        }
    };

    public static readonly List<LevelDefinition> Levels = new List<LevelDefinition>
    {
        new LevelDefinition
        {
            Name = "Wiosenna Łąka",
            Tag = "Wiosna",
            Story = "Obce statki lecą po Wielki Kryształ. Zbuduj wieże przy drodze i je zatrzymaj!",
            Season = Season.Spring,
            Width = 20,
            Height = 14,
            Paths = new[]
            {
                P(0, 3, 5, 3, 5, 10, 10, 10, 10, 4, 15, 4, 15, 10, 19, 10)
            },
            StartGold = 160,
            HealthMultiplier = 1f,
            Seed = 11,
            Deposits = 3,
            Waves = WaveGenerator.Build(0)
        },
        new LevelDefinition
        {
            Name = "Letnia Dolina",
            Tag = "Lato",
            Story = "Wrogowie wrócili. Tym razem lecą z dwóch stron naraz.",
            Season = Season.Summer,
            LakeCenter = new Vector2(18.5f, 12.5f),
            LakeSize = new Vector2(2.6f, 2.6f),
            Width = 22,
            Height = 16,
            Paths = new[]
            {
                P(0, 13, 4, 13, 4, 8, 9, 8, 9, 13, 14, 13, 14, 8, 18, 8, 18, 3, 21, 3),
                P(0, 2, 10, 2, 10, 5, 14, 5, 14, 8, 18, 8, 18, 3, 21, 3)
            },
            StartGold = 200,
            HealthMultiplier = 1.15f,
            Seed = 23,
            Deposits = 4,
            Waves = WaveGenerator.Build(1)
        },
        new LevelDefinition
        {
            Name = "Jesienny Las",
            Tag = "Jesień",
            Story = "Ścigamy obcych przez jesienny las. Droga jest długa i kręta.",
            Season = Season.Autumn,
            Width = 24,
            Height = 16,
            Paths = new[]
            {
                P(0, 1, 4, 1, 4, 13, 9, 13, 9, 3, 14, 3, 14, 13, 19, 13, 19, 4, 23, 4)
            },
            StartGold = 240,
            HealthMultiplier = 1.3f,
            Seed = 37,
            Deposits = 4,
            Waves = WaveGenerator.Build(2)
        },
        new LevelDefinition
        {
            Name = "Lodowa Twierdza",
            Tag = "Zima",
            Story = "Ostatnia bitwa. Nadlatuje statek matka. Pokonaj go!",
            Season = Season.Winter,
            LakeCenter = new Vector2(21f, 14f),
            LakeSize = new Vector2(2.6f, 3.2f),
            Width = 24,
            Height = 18,
            Paths = new[]
            {
                P(0, 15, 6, 15, 6, 10, 12, 10, 12, 15, 17, 15, 17, 9, 23, 9),
                P(0, 3, 6, 3, 6, 7, 12, 7, 12, 2, 17, 2, 17, 9, 23, 9)
            },
            StartGold = 380,
            HealthMultiplier = 1.3f,
            Seed = 53,
            Deposits = 5,
            Waves = WaveGenerator.Build(3)
        }
    };

    static Vector2Int[] P(params int[] values)
    {
        Vector2Int[] points = new Vector2Int[values.Length / 2];
        for (int i = 0; i < points.Length; i++) points[i] = new Vector2Int(values[i * 2], values[i * 2 + 1]);
        return points;
    }
}
