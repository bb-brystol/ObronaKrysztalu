using UnityEngine;

public class Tower : MonoBehaviour
{
    public const float WeaponYawOffset = 0f;

    public TowerKind Kind { get; private set; }
    public TowerStats Stats { get; private set; }
    public int Spent { get; private set; }
    public Vector2Int Cell { get; private set; }

    [SerializeField, Min(0f)] private float rangePerLevel = 0.5f;
    [SerializeField, Min(1f)] private float damageGrowth = 1.4f;
    [SerializeField, Range(0.1f, 1f)] private float speedGrowth = 0.8f;
    [SerializeField, Min(0f)] private float upgradeCostFactor = 0.6f;
    [SerializeField, Min(1f)] private float turnSpeed = 540f;

    readonly int[] skills = new int[3];

    public float Range
    {
        get { return Stats.Range + rangePerLevel * SkillLevel(TowerSkill.Range); }
    }
    public float Damage
    {
        get { return Stats.Damage * Mathf.Pow(damageGrowth, SkillLevel(TowerSkill.Damage)); }
    }
    public float Interval
    {
        get { return Stats.Interval * Mathf.Pow(speedGrowth, SkillLevel(TowerSkill.Speed)); }
    }
    public int SellValue
    {
        get { return Spent / 2; }
    }
    public int TotalUpgrades
    {
        get { return skills[0] + skills[1] + skills[2]; }
    }
    public int UsedPaths
    {
        get
        {
            int used = 0;
            foreach (int level in skills)
            {
                if (level > 0) used++;
            }
            return used;
        }
    }

    Transform visual;
    Transform weapon;
    float cooldown;
    float muzzleHeight;
    Enemy target;

    public void Init(TowerKind kind, Vector2Int cell)
    {
        Kind = kind;
        Stats = GameData.Towers[kind];
        Cell = cell;
        Spent = Stats.Cost;
        cooldown = 0.2f;
        BuildVisual();
    }

    public int SkillLevel(TowerSkill skill)
    {
        return skills[(int)skill];
    }

    public bool IsLocked(TowerSkill skill)
    {
        return SkillLevel(skill) == 0 && UsedPaths >= GameData.MaxSkillPaths;
    }

    public bool IsMaxed(TowerSkill skill)
    {
        return SkillLevel(skill) >= GameData.MaxSkillLevel;
    }

    public bool CanUpgrade(TowerSkill skill)
    {
        return !IsLocked(skill) && !IsMaxed(skill);
    }

    public int UpgradeCost(TowerSkill skill)
    {
        return Mathf.RoundToInt(Stats.Cost * upgradeCostFactor * (SkillLevel(skill) + 1));
    }

    public void Upgrade(TowerSkill skill, int cost)
    {
        if (!CanUpgrade(skill)) return;
        Spent += cost;
        skills[(int)skill]++;
        int middles = TotalUpgrades / 2;
        if (middles != (TotalUpgrades - 1) / 2) RebuildKeepingAim();
    }

    void RebuildKeepingAim()
    {
        Quaternion rotation = weapon != null ? weapon.rotation : Quaternion.identity;
        BuildVisual();
        weapon.rotation = rotation;
    }

    void BuildVisual()
    {
        if (visual != null) Destroy(visual.gameObject);
        visual = new GameObject("Visual").transform;
        visual.SetParent(transform, false);
        float y = Stack(Stats.Bottom, 0f);
        int middles = TotalUpgrades / 2;
        for (int i = 0; i < middles; i++) y = Stack(Stats.Middle, y);
        y = Stack(Stats.Top, y);
        weapon = Models.Spawn(Stats.Weapon, visual, new Vector3(0f, y, 0f));
        muzzleHeight = y + Models.Size(weapon).y * 0.6f;
        ProjectLayers.Apply(transform, ProjectLayers.Gameplay);
    }

    float Stack(string model, float y)
    {
        Transform piece = Models.Spawn(model, visual, new Vector3(0f, y, 0f));
        return y + Models.Size(piece).y;
    }

    void Update()
    {
        if (Game.Instance == null || Game.Instance.State != GameState.Playing) return;
        cooldown -= Time.deltaTime;
        if (target == null || !target.Alive || FlatDistance(target.transform.position) > Range) target = FindTarget();
        if (target == null) return;
        Vector3 direction = target.transform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.0001f)
        {
            Quaternion wanted = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, WeaponYawOffset, 0f);
            weapon.rotation = Quaternion.RotateTowards(weapon.rotation, wanted, turnSpeed * Time.deltaTime);
        }
        if (cooldown <= 0f)
        {
            cooldown = Interval;
            Projectile.Fire(Stats, transform.position + Vector3.up * muzzleHeight, target, Damage);
            Game.Instance.PlaySound(Stats.Sound, 0.25f);
        }
    }

    Enemy FindTarget()
    {
        Enemy best = null;
        float bestProgress = -1f;
        foreach (Enemy enemy in Game.Instance.Enemies)
        {
            if (enemy == null || !enemy.Alive) continue;
            if (FlatDistance(enemy.transform.position) > Range) continue;
            if (enemy.Progress > bestProgress)
            {
                bestProgress = enemy.Progress;
                best = enemy;
            }
        }
        return best;
    }

    float FlatDistance(Vector3 position)
    {
        Vector3 delta = position - transform.position;
        delta.y = 0f;
        return delta.magnitude;
    }
}
