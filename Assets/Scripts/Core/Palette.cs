using System.Collections.Generic;
using UnityEngine;

public static class Palette
{
    static readonly Dictionary<Color, Material> cache = new Dictionary<Color, Material>();
    static readonly Dictionary<string, Material> tinted = new Dictionary<string, Material>();
    static Material baseTemplate;
    static Material lineMaterial;

    public static void Setup(Material baseMaterial, Material line)
    {
        baseTemplate = baseMaterial;
        if (line != null) lineMaterial = line;
        cache.Clear();
    }

    public static Material Get(Color color)
    {
        if (cache.TryGetValue(color, out Material material) && material != null) return material;
        if (baseTemplate != null)
        {
            material = new Material(baseTemplate);
        }
        else
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            material = new Material(shader);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.2f);
        }
        material.color = color;
        cache[color] = material;
        return material;
    }

    public static void Tint(Transform root, Color tint)
    {
        if (root == null || tint == Color.white) return;
        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
        {
            Material[] materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null) materials[i] = Tinted(materials[i], tint);
            }
            renderer.sharedMaterials = materials;
        }
    }

    static Material Tinted(Material source, Color tint)
    {
        string key = source.GetInstanceID() + "_" + tint;
        if (tinted.TryGetValue(key, out Material material) && material != null) return material;
        material = new Material(source);
        material.color = source.color * tint;
        material.enableInstancing = true;
        tinted[key] = material;
        return material;
    }

    public static Material Line()
    {
        if (lineMaterial != null) return lineMaterial;
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        lineMaterial = new Material(shader);
        return lineMaterial;
    }
}
