using UnityEngine;

public class Meteor : MonoBehaviour
{
    const float FallTime = 0.6f;

    Vector3 start;
    Vector3 target;
    float damage;
    float radius;
    float time;

    public static void Drop(Vector3 point, float damage, float radius)
    {
        GameObject go = new GameObject("Meteor");
        go.transform.SetParent(Game.Instance.WorldRoot, false);
        Meteor meteor = go.AddComponent<Meteor>();
        meteor.target = point;
        meteor.start = point + new Vector3(-3f, 10f, -3f);
        meteor.damage = damage;
        meteor.radius = radius;
        go.transform.position = meteor.start;
        Models.SpawnFit("weapon-ammo-boulder", go.transform, Vector3.zero, 0.8f, true);
    }

    void Update()
    {
        time += Time.deltaTime / FallTime;
        float t = Mathf.Clamp01(time);
        transform.position = Vector3.Lerp(start, target, t * t);
        transform.Rotate(400f * Time.deltaTime, 250f * Time.deltaTime, 0f);
        if (Random.value < 0.6f) Fx.Burst(transform.position, new Color(1f, 0.5f, 0.15f), 1, 0.12f, 0.5f);
        if (t >= 1f) Explode();
    }

    void Explode()
    {
        foreach (Enemy enemy in Game.Instance.Enemies.ToArray())
        {
            if (enemy == null || !enemy.Alive) continue;
            Vector3 delta = enemy.transform.position - target;
            delta.y = 0f;
            if (delta.magnitude <= radius) enemy.TakeDamage(damage);
        }
        Fx.Burst(target + Vector3.up * 0.2f, new Color(1f, 0.55f, 0.15f), 30, 0.14f, 5f);
        Fx.Burst(target + Vector3.up * 0.2f, new Color(0.95f, 0.25f, 0.15f), 16, 0.12f, 4f);
        Fx.Burst(target + Vector3.up * 0.1f, new Color(0.45f, 0.4f, 0.38f), 12, 0.16f, 3f);
        Game.Instance.PlaySound("impactPlate_heavy_000", 1f);
        Game.Instance.ShakeCamera(0.65f);
        Destroy(gameObject);
    }
}
