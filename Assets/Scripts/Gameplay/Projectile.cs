using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField, Min(0f)] private float arcHeight = 1.6f;

    Enemy target;
    Vector3 targetPoint;
    Vector3 start;
    float speed;
    float damage;
    float splash;
    bool arc;
    float travel;
    float duration;

    public static void Fire(TowerStats stats, Vector3 from, Enemy target, float damage)
    {
        Projectile prefab = Game.Instance.ProjectilePrefab;
        Projectile projectile = prefab != null ? Instantiate(prefab) : new GameObject().AddComponent<Projectile>();
        GameObject go = projectile.gameObject;
        go.name = "Pocisk";
        go.transform.SetParent(Game.Instance.WorldRoot, false);
        go.transform.position = from;
        Models.SpawnFit(stats.Ammo, go.transform, Vector3.zero, stats.AmmoSize, true);
        ProjectLayers.Apply(go.transform, ProjectLayers.Gameplay);
        projectile.target = target;
        projectile.targetPoint = target.AimPoint;
        projectile.start = from;
        projectile.speed = stats.ProjectileSpeed;
        projectile.damage = damage;
        projectile.splash = stats.Splash;
        projectile.arc = stats.Arc;
        projectile.duration = Mathf.Max(0.5f, Vector3.Distance(from, projectile.targetPoint) / Mathf.Max(0.1f, stats.ProjectileSpeed));
        Vector3 direction = projectile.targetPoint - from;
        if (direction.sqrMagnitude > 0.0001f) go.transform.rotation = Quaternion.LookRotation(direction);
    }

    void Update()
    {
        if (target != null && target.Alive) targetPoint = target.AimPoint;
        if (arc)
        {
            travel += Time.deltaTime / duration;
            float t = Mathf.Clamp01(travel);
            transform.position = Vector3.Lerp(start, targetPoint, t) + Vector3.up * (4f * t * (1f - t) * arcHeight);
            transform.Rotate(360f * Time.deltaTime, 0f, 0f);
            if (t >= 1f) Hit();
            return;
        }
        Vector3 toTarget = targetPoint - transform.position;
        float step = speed * Time.deltaTime;
        if (toTarget.magnitude <= step)
        {
            transform.position = targetPoint;
            Hit();
            return;
        }
        transform.position += toTarget.normalized * step;
        transform.rotation = Quaternion.LookRotation(toTarget);
    }

    void Hit()
    {
        Vector3 point = transform.position;
        if (splash > 0f)
        {
            foreach (Enemy enemy in Game.Instance.Enemies.ToArray())
            {
                if (enemy == null || !enemy.Alive) continue;
                Vector3 delta = enemy.transform.position - point;
                delta.y = 0f;
                if (delta.magnitude <= splash) enemy.TakeDamage(damage);
            }
            Fx.Burst(point, new Color(1f, 0.6f, 0.2f), 14, 0.1f, 3f);
            Game.Instance.PlaySound("impactPlate_heavy_000", 0.35f);
        }
        else
        {
            if (target != null && target.Alive) target.TakeDamage(damage);
            Fx.Burst(point, new Color(1f, 0.9f, 0.5f), 4, 0.06f, 1.5f);
        }
        Destroy(gameObject);
    }
}
