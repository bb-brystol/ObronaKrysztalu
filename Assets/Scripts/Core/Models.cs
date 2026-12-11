using System.Collections.Generic;
using UnityEngine;

public static class Models
{
    static readonly Dictionary<string, GameObject> cache = new Dictionary<string, GameObject>();
    static bool measured;
    static float unitScale = 1f;
    static float tileHeight = 0.2f;

    public static float UnitScale
    {
        get { Measure(); return unitScale; }
    }

    public static float TileHeight
    {
        get { Measure(); return tileHeight; }
    }

    static void Measure()
    {
        if (measured) return;
        measured = true;
        GameObject prefab = Load("tile");
        if (prefab == null) return;
        GameObject probe = Object.Instantiate(prefab);
        probe.transform.position = Vector3.zero;
        Bounds bounds = GetBounds(probe);
        if (bounds.size.x > 0.0001f) unitScale = 1f / bounds.size.x;
        tileHeight = bounds.size.y * unitScale;
        Object.DestroyImmediate(probe);
    }

    public static GameObject Load(string name)
    {
        if (!cache.TryGetValue(name, out GameObject prefab))
        {
            string path = name.Contains("/") ? name : "Models/" + name;
            prefab = Resources.Load<GameObject>(path);
            if (prefab == null) Debug.LogWarning("Brak modelu: " + name);
            else EnableInstancing(prefab);
            cache[name] = prefab;
        }
        return prefab;
    }

    static void EnableInstancing(GameObject prefab)
    {
        foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>())
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material != null) material.enableInstancing = true;
            }
        }
    }

    public static Transform Spawn(string name, Transform parent, Vector3 localPosition)
    {
        return Create(name, parent, localPosition, -1f, false);
    }

    public static Transform SpawnFit(string name, Transform parent, Vector3 localPosition, float width, bool centerVertically = false)
    {
        return Create(name, parent, localPosition, width, centerVertically);
    }

    static Transform Create(string name, Transform parent, Vector3 localPosition, float fitWidth, bool centerVertically)
    {
        Transform wrapper = new GameObject(name).transform;
        GameObject prefab = Load(name);
        GameObject model;
        if (prefab != null)
        {
            model = Object.Instantiate(prefab);
        }
        else
        {
            model = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(model.GetComponent<Collider>());
        }
        Transform modelTransform = model.transform;
        modelTransform.SetParent(wrapper, false);
        modelTransform.localScale = modelTransform.localScale * UnitScale;
        Bounds bounds = GetBounds(model);
        if (fitWidth > 0f)
        {
            float size = Mathf.Max(bounds.size.x, bounds.size.z);
            if (size > 0.0001f)
            {
                modelTransform.localScale = modelTransform.localScale * (fitWidth / size);
                bounds = GetBounds(model);
            }
        }
        float baseY = centerVertically ? bounds.center.y : bounds.min.y;
        modelTransform.localPosition -= new Vector3(bounds.center.x, baseY, bounds.center.z);
        wrapper.SetParent(parent, false);
        wrapper.localPosition = localPosition;
        return wrapper;
    }

    public static Bounds GetBounds(GameObject go)
    {
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    public static Color SurfaceColor(string name, Color fallback)
    {
        GameObject prefab = Load(name);
        if (prefab == null) return fallback;
        float bestY = float.MinValue;
        Vector2 bestUv = Vector2.zero;
        Material bestMaterial = null;
        foreach (MeshFilter filter in prefab.GetComponentsInChildren<MeshFilter>())
        {
            Mesh mesh = filter.sharedMesh;
            Renderer renderer = filter.GetComponent<Renderer>();
            if (mesh == null || renderer == null || !mesh.isReadable) continue;
            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;
            Vector2[] uvs = mesh.uv;
            if (normals.Length != vertices.Length || uvs.Length != vertices.Length) continue;
            Matrix4x4 matrix = filter.transform.localToWorldMatrix;
            for (int i = 0; i < vertices.Length; i++)
            {
                if (matrix.MultiplyVector(normals[i]).normalized.y < 0.95f) continue;
                float y = matrix.MultiplyPoint3x4(vertices[i]).y;
                if (y <= bestY) continue;
                bestY = y;
                bestUv = uvs[i];
                bestMaterial = renderer.sharedMaterial;
            }
        }
        if (bestMaterial == null) return fallback;
        Texture2D texture = bestMaterial.mainTexture as Texture2D;
        if (texture == null || !texture.isReadable) return bestMaterial.color;
        return texture.GetPixelBilinear(bestUv.x, bestUv.y) * bestMaterial.color;
    }

    public static Vector3 Size(Transform target)
    {
        return GetBounds(target.gameObject).size;
    }
}
