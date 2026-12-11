using UnityEngine;

public static class Scenery
{
    public class Prop
    {
        public string Model;
        public float Width;
        public bool Tinted;

        public Prop(string model, float width, bool tinted)
        {
            Model = model;
            Width = width;
            Tinted = tinted;
        }
    }

    public class Set
    {
        public Prop[] Big;
        public Prop[] Medium;
        public Prop[] Small;
        public Prop[] Landmarks;
    }

    public static Color ActiveTint = Color.white;

    static readonly Set Spring = new Set
    {
        Big = new[]
        {
            T("tree_default", 0.75f), T("tree_detailed", 0.8f), N("tree_simple", 0.7f), N("tree_tall", 0.6f),
            N("tree_cone", 0.6f), N("tree_pineRoundA", 0.65f), N("tree_pineTallA", 0.6f), T("tree_oak", 0.85f), T("tree_default", 0.75f)
        },
        Medium = new[]
        {
            N("plant_bush", 0.45f), T("plant_bushDetailed", 0.5f), N("plant_bushLarge", 0.6f), N("tree_small", 0.5f),
            N("tree_pineSmallA", 0.45f), N("rock_largeA", 0.55f), N("rock_tallA", 0.4f)
        },
        Small = new[]
        {
            N("flower_purpleA", 0.2f), N("flower_purpleB", 0.2f), N("flower_redA", 0.2f), N("flower_yellowA", 0.2f),
            N("flower_yellowB", 0.2f), N("flower_purpleA", 0.2f), N("flower_redA", 0.2f), N("flower_yellowB", 0.2f),
            N("grass", 0.22f), N("grass_leafs", 0.25f), N("plant_bushSmall", 0.25f), N("rock_smallA", 0.2f)
        },
        Landmarks = new[]
        {
            N("fence_simple", 0.8f), N("sign", 0.3f), N("statue_obelisk", 0.3f), N("statue_column", 0.3f),
            N("pot_large", 0.3f), N("tent_smallClosed", 0.7f)
        }
    };

    static readonly Set Summer = new Set
    {
        Big = new[]
        {
            T("tree_oak", 0.85f), T("tree_fat", 0.8f), T("tree_detailed", 0.8f), T("tree_default", 0.75f),
            T("tree_pineDefaultA", 0.65f), T("tree_pineRoundC", 0.65f), T("tree_pineTallB", 0.6f)
        },
        Medium = new[]
        {
            T("plant_bushLarge", 0.6f), T("plant_bush", 0.45f), N("rock_largeA", 0.6f), N("rock_largeB", 0.6f),
            N("rock_largeC", 0.55f), N("rock_tallB", 0.4f), N("log", 0.6f), T("tree_small", 0.5f)
        },
        Small = new[]
        {
            T("grass_large", 0.3f), T("grass", 0.22f), T("grass_leafs", 0.25f), N("flower_yellowA", 0.2f),
            N("flower_yellowB", 0.2f), N("rock_smallA", 0.2f), N("rock_smallC", 0.2f), T("plant_bushSmall", 0.25f)
        },
        Landmarks = new[]
        {
            N("tent_detailedOpen", 0.9f), N("tent_smallClosed", 0.7f), N("campfire_stones", 0.45f), N("campfire_logs", 0.45f),
            N("canoe", 0.8f), N("log_stack", 0.6f), N("statue_column", 0.3f)
        }
    };

    static readonly Set Autumn = new Set
    {
        Big = new[]
        {
            N("tree_default_fall", 0.75f), N("tree_oak_fall", 0.85f), N("tree_cone_fall", 0.6f), N("tree_default_fall", 0.75f),
            N("tree_oak_fall", 0.85f), N("tree_cone_fall", 0.6f), T("tree_pineTallA", 0.6f)
        },
        Medium = new[]
        {
            N("stump_old", 0.35f), N("stump_round", 0.35f), N("log", 0.6f), T("plant_bushDetailed", 0.5f),
            T("plant_bushLarge", 0.6f), N("rock_largeA", 0.6f), N("rock_tallB", 0.4f)
        },
        Small = new[]
        {
            N("mushroom_red", 0.14f), N("mushroom_redGroup", 0.24f), N("mushroom_tanGroup", 0.24f), N("crop_pumpkin", 0.25f),
            T("grass_leafs", 0.25f), T("grass", 0.22f), N("rock_smallC", 0.2f), T("plant_bushSmall", 0.25f)
        },
        Landmarks = new[]
        {
            N("crop_pumpkin", 0.3f), N("log_stack", 0.6f), N("campfire_logs", 0.45f), N("statue_columnDamaged", 0.3f),
            N("fence_simple", 0.8f), N("sign", 0.3f), N("pot_large", 0.3f)
        }
    };

    static readonly Set Winter = new Set
    {
        Big = new[]
        {
            H("tree-snow-a", 0.8f), H("tree-snow-b", 0.8f), H("tree-snow-c", 0.75f), N("stone_tallA", 0.45f), N("stone_tallB", 0.45f)
        },
        Medium = new[]
        {
            H("rocks-large", 0.9f), H("rocks-medium", 0.6f), H("snow-pile", 0.7f), N("stone_largeA", 0.6f), N("stone_largeB", 0.6f)
        },
        Small = new[]
        {
            H("rocks-small", 0.35f), H("snow-flat", 0.5f), N("stone_smallA", 0.2f), H("present-a-cube", 0.18f), H("present-b-round", 0.18f)
        },
        Landmarks = new[]
        {
            H("snowman", 0.35f), H("snowman-hat", 0.35f), H("reindeer", 0.55f), H("sled", 0.55f), H("sled-long", 0.8f),
            H("lantern", 0.18f), H("bench", 0.6f), H("tree-decorated-snow", 0.8f)
        }
    };

    static Prop N(string model, float width)
    {
        return new Prop("Nature/" + model, width, false);
    }

    static Prop T(string model, float width)
    {
        return new Prop("Nature/" + model, width, true);
    }

    static Prop H(string model, float width)
    {
        return new Prop("Holiday/" + model, width, false);
    }

    public static Set ForSeason(Season season)
    {
        switch (season)
        {
            case Season.Summer: return Summer;
            case Season.Autumn: return Autumn;
            case Season.Winter: return Winter;
            default: return Spring;
        }
    }

    public static Prop Pick(Prop[] props, System.Random random)
    {
        return props[random.Next(props.Length)];
    }

    public static Transform Place(Prop prop, Transform parent, Vector3 position, System.Random random)
    {
        float width = prop.Width * (float)(0.85 + random.NextDouble() * 0.3);
        Transform placed = Models.SpawnFit(prop.Model, parent, position, width);
        placed.localRotation = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f);
        if (prop.Tinted) Palette.Tint(placed, ActiveTint);
        return placed;
    }

    public static Vector3 Jitter(System.Random random, float amount)
    {
        return new Vector3((float)(random.NextDouble() * 2.0 - 1.0) * amount, 0f, (float)(random.NextDouble() * 2.0 - 1.0) * amount);
    }
}
