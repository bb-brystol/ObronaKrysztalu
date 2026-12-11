using UnityEngine;

public static class ProjectLayers
{
    public const string Environment = "Environment";
    public const string Gameplay = "Gameplay";
    public const string Decoration = "Decoration";

    public const string CrystalTag = "Crystal";
    public const string EnemyTag = "Enemy";
    public const string TowerTag = "Tower";
    public const string ProjectileTag = "Projectile";

    public static readonly string[] Layers = { Environment, Gameplay, Decoration };
    public static readonly string[] Tags = { CrystalTag, EnemyTag, TowerTag, ProjectileTag };

    public static void Apply(Transform root, string layerName)
    {
        if (root == null) return;
        int layer = LayerMask.NameToLayer(layerName);
        if (layer < 0) return;
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = layer;
    }
}
