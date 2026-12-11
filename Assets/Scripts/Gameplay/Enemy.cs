using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField, Min(0f)] private float hover = 0.35f;
    [SerializeField, Min(0.1f)] private float healInterval = 2f;
    [SerializeField] private float spinSpeed = 90f;

    public EnemyStats Stats { get; private set; }
    public float Health { get; private set; }
    public float MaxHealth { get; private set; }
    public float Progress { get; private set; }
    public float HealthMultiplier { get; private set; }
    public List<Vector3> Route { get; private set; }
    public int WaypointIndex { get; private set; }
    public bool Alive
    {
        get { return Health > 0f && !finished; }
    }
    public Vector3 AimPoint
    {
        get { return transform.position + Vector3.up * aimHeight; }
    }
    public float BarHeight
    {
        get { return aimHeight * 2f + 0.25f; }
    }

    bool finished;
    float bob;
    float aimHeight;
    float healTimer;
    Vector3 lane;
    Transform visual;
    Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    public void Init(EnemyStats stats, float healthMultiplier, List<Vector3> route, int waypointIndex, Vector3 position, float progress)
    {
        Stats = stats;
        HealthMultiplier = healthMultiplier;
        MaxHealth = stats.Health * healthMultiplier;
        Health = MaxHealth;
        Route = route;
        WaypointIndex = Mathf.Clamp(waypointIndex, 1, route.Count - 1);
        Progress = progress;
        Vector2 offset = Random.insideUnitCircle * (stats.Boss ? 0f : 0.14f);
        lane = new Vector3(offset.x, 0f, offset.y);
        transform.position = position + Vector3.up * hover;
        if (body != null) body.position = transform.position;
        visual = Models.SpawnFit(stats.Model, transform, Vector3.zero, stats.Size);
        aimHeight = Models.Size(visual).y * 0.5f;
        bob = Random.value * 6.28f;
        healTimer = healInterval;
        ProjectLayers.Apply(transform, ProjectLayers.Gameplay);
    }

    void FixedUpdate()
    {
        if (!Alive) return;
        Vector3 current = body != null ? body.position : transform.position;
        Vector3 goal = Route[WaypointIndex] + lane + Vector3.up * hover;
        Vector3 toGoal = goal - current;
        float step = Stats.Speed * Time.fixedDeltaTime;
        Vector3 next;
        if (toGoal.magnitude <= step)
        {
            next = goal;
            Progress += toGoal.magnitude;
            WaypointIndex++;
        }
        else
        {
            next = current + toGoal.normalized * step;
            Progress += step;
        }
        if (body != null) body.MovePosition(next);
        else transform.position = next;
        if (WaypointIndex >= Route.Count) ReachCrystal();
    }

    void Update()
    {
        if (!Alive) return;
        bob += Time.deltaTime * 3f;
        visual.localPosition = new Vector3(0f, Mathf.Sin(bob) * 0.06f, 0f);
        visual.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
        if (Stats.HealRadius > 0f) UpdateHealing();
    }

    void UpdateHealing()
    {
        healTimer -= Time.deltaTime;
        if (healTimer > 0f) return;
        healTimer = healInterval;
        bool healed = false;
        foreach (Enemy other in Game.Instance.Enemies)
        {
            if (other == null || other == this || !other.Alive || other.Health >= other.MaxHealth) continue;
            if (Vector3.Distance(other.transform.position, transform.position) > Stats.HealRadius) continue;
            other.Heal(other.MaxHealth * Stats.HealPercent);
            healed = true;
        }
        if (healed) Fx.Burst(AimPoint, new Color(0.4f, 1f, 0.5f), 8, 0.07f, 1.8f);
    }

    public void ReachCrystal()
    {
        if (!Alive) return;
        finished = true;
        Game.Instance.EnemyReachedEnd(this);
    }

    public void Heal(float amount)
    {
        if (!Alive) return;
        Health = Mathf.Min(MaxHealth, Health + amount);
    }

    public void TakeDamage(float amount)
    {
        if (!Alive) return;
        Health -= amount;
        if (Health <= 0f)
        {
            Health = 0f;
            Game.Instance.EnemyKilled(this);
        }
    }
}
