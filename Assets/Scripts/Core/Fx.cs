using UnityEngine;
using UnityEngine.Rendering;

public class Fx : MonoBehaviour
{
    Vector3 velocity;
    float life;
    float maxLife;
    Vector3 startScale;

    public static void Burst(Vector3 position, Color color, int count, float size, float force)
    {
        Material material = Palette.Get(color);
        Transform parent = Game.Instance != null ? Game.Instance.WorldRoot : null;
        int layer = LayerMask.NameToLayer(ProjectLayers.Gameplay);
        for (int i = 0; i < count; i++)
        {
            GameObject piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(piece.GetComponent<Collider>());
            if (layer >= 0) piece.layer = layer;
            Renderer renderer = piece.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            piece.transform.SetParent(parent, false);
            piece.transform.position = position;
            piece.transform.rotation = Random.rotation;
            piece.transform.localScale = Vector3.one * size * Random.Range(0.6f, 1.2f);
            Fx fx = piece.AddComponent<Fx>();
            fx.velocity = Random.insideUnitSphere * force + Vector3.up * force * 0.6f;
            fx.maxLife = Random.Range(0.4f, 0.8f);
            fx.life = fx.maxLife;
            fx.startScale = piece.transform.localScale;
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        velocity += Vector3.down * 9f * dt;
        transform.position += velocity * dt;
        transform.Rotate(300f * dt, 200f * dt, 0f);
        life -= dt;
        transform.localScale = startScale * Mathf.Clamp01(life / maxLife);
        if (life <= 0f) Destroy(gameObject);
    }
}
