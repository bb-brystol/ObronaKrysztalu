using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public enum GameState { Menu, LevelSelect, Story, Playing, Paused, Won, Lost, Ending }

public class Game : MonoBehaviour
{
    const string UnlockKey = "unlocked_levels";
    const string StarsKey = "stars_";

    static int pendingRestart = -1;

    [SerializeField] private CameraRig cameraRig;
    [SerializeField] private Light sun;
    [SerializeField] private Light crystalLight;
    [SerializeField] private Transform environmentRoot;
    [SerializeField] private Transform gameplayRoot;
    [SerializeField] private Tower towerPrefab;
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private CrystalGate crystalPrefab;
    [SerializeField] private Material baseMaterial;
    [SerializeField] private Material lineMaterial;
    [SerializeField, Min(1)] private int maxLives = 20;
    [SerializeField, Min(0)] private int earlyWaveBonus = 15;
    [SerializeField, Min(0f)] private float waveHealthGrowth = 0.13f;
    [SerializeField, Min(30)] private int targetFrameRate = 120;

    public static Game Instance { get; private set; }

    public GameState State { get; private set; }
    public int LevelIndex { get; private set; }
    public LevelDefinition Level { get; private set; }
    public GridMap Map { get; private set; }
    public Transform WorldRoot { get; private set; }
    public CameraRig Rig { get; private set; }
    public int Gold { get; private set; }
    public int Lives { get; private set; }
    public int WaveIndex { get; private set; }
    public float Speed { get; private set; } = 1f;
    public TowerKind? BuildKind { get; private set; }
    public Tower SelectedTower { get; private set; }
    public bool MeteorArmed { get; private set; }
    public float MeteorReadyIn { get; private set; }
    public int UnlockedLevels { get; private set; }
    public int LastStars { get; private set; }
    public bool ShowHelp { get; set; }
    public readonly List<Enemy> Enemies = new List<Enemy>();

    public int MaxLives
    {
        get { return maxLives; }
    }

    public int EarlyWaveBonus
    {
        get { return earlyWaveBonus; }
    }

    public Projectile ProjectilePrefab
    {
        get { return projectilePrefab; }
    }

    public bool WaveRunning
    {
        get { return activeGroups > 0 || Enemies.Count > 0; }
    }

    public bool HasNextWave
    {
        get { return Level != null && WaveIndex < Level.Waves.Count; }
    }

    public int DepositReward
    {
        get { return 15 + LevelIndex * 5; }
    }

    GameUI ui;
    BuildCursor cursor;
    AudioSource audioSource;
    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    readonly Dictionary<string, float> lastPlayed = new Dictionary<string, float>();
    int activeGroups;
    int spawnCounter;
    bool fieldBusy;
    Vector2Int hoverCell;
    bool hoverValid;
    Vector3 hoverPoint;
    bool hoverPointValid;

    void Awake()
    {
        Instance = this;
        Application.targetFrameRate = targetFrameRate;
        Palette.Setup(baseMaterial, lineMaterial);
        UnlockedLevels = Mathf.Clamp(PlayerPrefs.GetInt(UnlockKey, 1), 1, GameData.Levels.Count);
        SetupScene();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        cursor = gameObject.AddComponent<BuildCursor>();
        cursor.Init();
        ui = gameObject.AddComponent<GameUI>();
        ui.Init(this);
        if (pendingRestart >= 0)
        {
            LoadLevel(pendingRestart);
            pendingRestart = -1;
            State = GameState.Playing;
        }
        else
        {
            ShowMenu();
        }
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        if (Instance == this) Instance = null;
    }

    void SetupScene()
    {
        if (environmentRoot == null) environmentRoot = new GameObject("Environment").transform;
        if (gameplayRoot == null) gameplayRoot = new GameObject("Gameplay").transform;
        if (cameraRig == null) cameraRig = new GameObject("Main Camera").AddComponent<CameraRig>();
        Rig = cameraRig;
        Rig.Init();
        if (sun == null) sun = CreateSun(null);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.65f);
        QualitySettings.shadowDistance = 80f;
    }

    public static Color WaveTint(int wave)
    {
        Color[] tiers =
        {
            Color.white,
            new Color(1f, 0.95f, 0.45f),
            new Color(1f, 0.68f, 0.3f),
            new Color(1f, 0.38f, 0.35f),
            new Color(0.78f, 0.4f, 1f)
        };
        int tier = Mathf.Clamp((wave - 1) / 4, 0, tiers.Length - 1);
        return tiers[tier];
    }

    public static Light CreateSun(Transform parent)
    {
        GameObject sunObject = new GameObject("Directional Light");
        sunObject.transform.SetParent(parent, false);
        Light light = sunObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.color = new Color(1f, 0.96f, 0.88f);
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.6f;
        sunObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
        return light;
    }

    public int GetStars(int levelIndex)
    {
        return PlayerPrefs.GetInt(StarsKey + levelIndex, 0);
    }

    public void ShowMenu()
    {
        LoadLevel(0);
        State = GameState.Menu;
    }

    public void ShowLevelSelect()
    {
        State = GameState.LevelSelect;
    }

    public void StartLevel(int index)
    {
        LoadLevel(index);
        State = GameState.Story;
    }

    public void BeginLevel()
    {
        State = GameState.Playing;
    }

    public void RestartLevel()
    {
        pendingRestart = LevelIndex;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        if (LevelIndex + 1 < GameData.Levels.Count) StartLevel(LevelIndex + 1);
        else State = GameState.Ending;
    }

    public void Pause()
    {
        if (State == GameState.Playing) State = GameState.Paused;
    }

    public void Resume()
    {
        if (State == GameState.Paused) State = GameState.Playing;
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void ShakeCamera(float amount)
    {
        if (Rig != null) Rig.Shake(amount);
    }

    void LoadLevel(int index)
    {
        StopAllCoroutines();
        Enemies.Clear();
        ClearSelection();
        if (Map != null && Map.Root != null) Destroy(Map.Root.gameObject);
        if (WorldRoot != null) Destroy(WorldRoot.gameObject);
        WorldRoot = new GameObject("Level").transform;
        WorldRoot.SetParent(gameplayRoot, false);
        LevelIndex = index;
        Level = GameData.Levels[index];
        Map = new GridMap(Level, environmentRoot);
        SpawnCrystal();
        Gold = Level.StartGold;
        Lives = maxLives;
        WaveIndex = 0;
        activeGroups = 0;
        spawnCounter = 0;
        fieldBusy = false;
        MeteorReadyIn = 0f;
        Speed = 1f;
        Rig.Frame(Map.Center, Map.Width, Map.Height);
        ApplySeason(Level.Style);
    }

    void ApplySeason(SeasonStyle style)
    {
        Rig.SetSky(style.Sky);
        sun.color = style.SunColor;
        sun.intensity = style.SunIntensity;
        RenderSettings.ambientLight = style.Ambient;
    }

    void SpawnCrystal()
    {
        CrystalGate crystal = crystalPrefab != null ? Instantiate(crystalPrefab) : new GameObject().AddComponent<CrystalGate>();
        crystal.name = "Crystal";
        crystal.transform.SetParent(WorldRoot, false);
        crystal.Place(Map.CrystalPosition);
        if (crystalLight != null) crystalLight.transform.position = Map.CrystalPosition + Vector3.up * 1.4f;
    }

    void Update()
    {
        if (State == GameState.Playing) Time.timeScale = Speed;
        else if (State == GameState.Paused || State == GameState.Won || State == GameState.Lost) Time.timeScale = 0f;
        else Time.timeScale = 1f;
        bool backdrop = State == GameState.Menu || State == GameState.LevelSelect;
        Rig.Orbit = State == GameState.Ending;
        Rig.Cam.cullingMask = backdrop ? 0 : ~0;
        Rig.AllowInput = State == GameState.Playing;
        if (Map != null) Map.AnimateDeposits(Time.time);
        if (State == GameState.Playing)
        {
            MeteorReadyIn = Mathf.Max(0f, MeteorReadyIn - Time.deltaTime);
            HandleInput();
            CheckWave();
        }
        else if (State == GameState.Paused && Input.GetKeyDown(KeyCode.Escape))
        {
            Resume();
        }
        UpdateCursor();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (BuildKind.HasValue || SelectedTower != null || MeteorArmed || ShowHelp)
            {
                ClearSelection();
                ShowHelp = false;
            }
            else
            {
                Pause();
            }
            return;
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            Pause();
            return;
        }
        if (Input.GetKeyDown(KeyCode.H)) ShowHelp = !ShowHelp;
        if (Input.GetKeyDown(KeyCode.Space)) StartNextWave();
        if (Input.GetKeyDown(KeyCode.F)) CycleSpeed();
        if (Input.GetKeyDown(KeyCode.R)) ArmMeteor();
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectBuild(TowerKind.Turret);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectBuild(TowerKind.Ballista);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectBuild(TowerKind.Cannon);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SelectBuild(TowerKind.Catapult);
        if (SelectedTower != null)
        {
            if (Input.GetKeyDown(KeyCode.Z)) UpgradeSelected(TowerSkill.Speed);
            if (Input.GetKeyDown(KeyCode.C)) UpgradeSelected(TowerSkill.Range);
            if (Input.GetKeyDown(KeyCode.V)) UpgradeSelected(TowerSkill.Damage);
            if (Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.Delete)) SellSelected();
        }
        if (Input.GetMouseButtonDown(1)) ClearSelection();
        UpdateHover();
        if (Input.GetMouseButtonDown(0) && !ui.IsMouseOverUI()) Click();
    }

    void UpdateHover()
    {
        hoverValid = false;
        hoverPointValid = false;
        if (ui.IsMouseOverUI()) return;
        Ray ray = Rig.Cam.ScreenPointToRay(Input.mousePosition);
        Plane ground = new Plane(Vector3.up, Vector3.zero);
        if (!ground.Raycast(ray, out float distance)) return;
        hoverPoint = ray.GetPoint(distance);
        hoverPointValid = hoverPoint.x > -1f && hoverPoint.z > -1f && hoverPoint.x < Map.Width && hoverPoint.z < Map.Height;
        hoverValid = Map.WorldToCell(hoverPoint, out hoverCell);
    }

    void Click()
    {
        if (MeteorArmed)
        {
            if (hoverPointValid) CastMeteor(hoverPoint);
            return;
        }
        if (!hoverValid)
        {
            ClearSelection();
            return;
        }
        Tower tower = Map.GetTower(hoverCell);
        if (tower != null)
        {
            BuildKind = null;
            SelectedTower = tower;
            PlaySound("click_001", 0.5f);
            return;
        }
        if (Map.TryHarvest(hoverCell))
        {
            int reward = DepositReward;
            Gold += reward;
            Fx.Burst(GridMap.CellToWorld(hoverCell) + Vector3.up * 0.5f, new Color(0.85f, 0.5f, 1f), 16, 0.08f, 2.5f);
            PlaySound("confirmation_001", 0.6f);
            ui.Toast("Kryształy! +" + reward + " zł");
            return;
        }
        if (BuildKind.HasValue)
        {
            TryBuild(BuildKind.Value, hoverCell);
            return;
        }
        SelectedTower = null;
    }

    void TryBuild(TowerKind kind, Vector2Int cell)
    {
        TowerStats stats = GameData.Towers[kind];
        if (!Map.CanBuild(cell))
        {
            PlaySound("error_001", 0.5f);
            ui.Toast("Tu nie można budować");
            return;
        }
        if (Gold < stats.Cost)
        {
            PlaySound("error_001", 0.5f);
            ui.Toast("Za mało złota");
            return;
        }
        Gold -= stats.Cost;
        Tower tower = towerPrefab != null ? Instantiate(towerPrefab) : new GameObject().AddComponent<Tower>();
        GameObject towerObject = tower.gameObject;
        towerObject.name = stats.Name;
        towerObject.transform.SetParent(WorldRoot, false);
        towerObject.transform.position = GridMap.CellToWorld(cell);
        tower.Init(kind, cell);
        Map.SetTower(cell, tower);
        Fx.Burst(towerObject.transform.position + Vector3.up * 0.1f, new Color(0.75f, 0.6f, 0.45f), 10, 0.08f, 2f);
        PlaySound("drop_001", 0.6f);
        if (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift)) BuildKind = null;
    }

    public void SelectBuild(TowerKind kind)
    {
        SelectedTower = null;
        MeteorArmed = false;
        if (BuildKind.HasValue && BuildKind.Value == kind) BuildKind = null;
        else BuildKind = kind;
        PlaySound("click_001", 0.5f);
    }

    public void ClearSelection()
    {
        BuildKind = null;
        SelectedTower = null;
        MeteorArmed = false;
    }

    public void ArmMeteor()
    {
        if (MeteorReadyIn > 0f)
        {
            PlaySound("error_001", 0.5f);
            ui.Toast("Meteor się ładuje");
            return;
        }
        BuildKind = null;
        SelectedTower = null;
        MeteorArmed = !MeteorArmed;
        PlaySound("click_001", 0.5f);
    }

    void CastMeteor(Vector3 point)
    {
        MeteorArmed = false;
        MeteorReadyIn = GameData.MeteorCooldown;
        Meteor.Drop(point, GameData.MeteorDamage * (1f + 0.25f * LevelIndex), GameData.MeteorRadius);
    }

    public void UpgradeSelected(TowerSkill skill)
    {
        Tower tower = SelectedTower;
        if (tower == null) return;
        if (tower.IsLocked(skill))
        {
            PlaySound("error_001", 0.5f);
            ui.Toast("Wieża ma już dwie umiejętności");
            return;
        }
        if (tower.IsMaxed(skill)) return;
        int cost = tower.UpgradeCost(skill);
        if (Gold < cost)
        {
            PlaySound("error_001", 0.5f);
            ui.Toast("Za mało złota");
            return;
        }
        Gold -= cost;
        tower.Upgrade(skill, cost);
        Fx.Burst(tower.transform.position + Vector3.up * 0.8f, new Color(1f, 0.85f, 0.3f), 14, 0.08f, 2.5f);
        PlaySound("confirmation_001", 0.5f);
    }

    public void SellSelected()
    {
        Tower tower = SelectedTower;
        if (tower == null) return;
        Gold += tower.SellValue;
        Map.SetTower(tower.Cell, null);
        Fx.Burst(tower.transform.position + Vector3.up * 0.3f, new Color(0.7f, 0.7f, 0.7f), 12, 0.1f, 2f);
        Destroy(tower.gameObject);
        SelectedTower = null;
        PlaySound("drop_001", 0.5f);
    }

    public void CycleSpeed()
    {
        Speed = Speed >= 3f ? 1f : Speed + 1f;
        PlaySound("click_001", 0.5f);
    }

    public void StartNextWave()
    {
        if (State != GameState.Playing || !HasNextWave) return;
        if (WaveRunning)
        {
            Gold += earlyWaveBonus;
            ui.Toast("Wczesna fala! +" + earlyWaveBonus + " zł");
        }
        WaveDefinition wave = Level.Waves[WaveIndex];
        float healthMultiplier = Level.HealthMultiplier * (1f + waveHealthGrowth * WaveIndex);
        foreach (SpawnGroup group in wave.Groups)
        {
            activeGroups++;
            StartCoroutine(RunGroup(group, healthMultiplier));
        }
        WaveIndex++;
        fieldBusy = true;
        PlaySound("maximize_001", 0.6f);
    }

    IEnumerator RunGroup(SpawnGroup group, float healthMultiplier)
    {
        if (group.Delay > 0f) yield return new WaitForSeconds(group.Delay);
        for (int i = 0; i < group.Count; i++)
        {
            int pathIndex = group.Path >= 0 ? Mathf.Min(group.Path, Map.Paths.Count - 1) : spawnCounter++ % Map.Paths.Count;
            List<Vector3> route = Map.Paths[pathIndex];
            SpawnEnemy(group.Kind, healthMultiplier, route, 1, route[0], 0f);
            if (i < group.Count - 1) yield return new WaitForSeconds(group.Interval);
        }
        activeGroups--;
    }

    void SpawnEnemy(EnemyKind kind, float healthMultiplier, List<Vector3> route, int waypointIndex, Vector3 position, float progress)
    {
        EnemyStats stats = GameData.Enemies[kind];
        Enemy enemy = enemyPrefab != null ? Instantiate(enemyPrefab) : new GameObject().AddComponent<Enemy>();
        enemy.name = stats.Name;
        enemy.transform.SetParent(WorldRoot, false);
        enemy.Init(stats, healthMultiplier, route, waypointIndex, position, progress);
        Palette.Tint(enemy.transform, WaveTint(WaveIndex));
        Enemies.Add(enemy);
    }

    void CheckWave()
    {
        if (!fieldBusy || WaveRunning) return;
        fieldBusy = false;
        if (!HasNextWave)
        {
            Win();
            return;
        }
        int bonus = 20 + WaveIndex * 5;
        Gold += bonus;
        Map.RefreshDeposits();
        PlaySound("confirmation_001", 0.5f);
        ui.Toast("Fala pokonana! +" + bonus + " zł");
    }

    void Win()
    {
        ClearSelection();
        ShowHelp = false;
        LastStars = Lives >= maxLives - 2 ? 3 : Lives >= maxLives / 2 ? 2 : 1;
        if (LastStars > GetStars(LevelIndex)) PlayerPrefs.SetInt(StarsKey + LevelIndex, LastStars);
        if (LevelIndex + 2 > UnlockedLevels && LevelIndex + 1 < GameData.Levels.Count)
        {
            UnlockedLevels = LevelIndex + 2;
            PlayerPrefs.SetInt(UnlockKey, UnlockedLevels);
        }
        PlayerPrefs.Save();
        State = GameState.Won;
        PlaySound("confirmation_001", 0.8f);
    }

    void Lose()
    {
        ClearSelection();
        ShowHelp = false;
        StopAllCoroutines();
        activeGroups = 0;
        State = GameState.Lost;
        PlaySound("glitch_001", 0.8f);
    }

    public void EnemyKilled(Enemy enemy)
    {
        Gold += enemy.Stats.Reward;
        Fx.Burst(enemy.AimPoint, enemy.Stats.Color, enemy.Stats.Boss ? 40 : 12, enemy.Stats.Boss ? 0.16f : 0.1f, enemy.Stats.Boss ? 4f : 2.5f);
        PlaySound("impactGeneric_light_000", 0.35f);
        if (enemy.Stats.Boss) ShakeCamera(0.4f);
        if (enemy.Stats.SplitCount > 0)
        {
            for (int i = 0; i < enemy.Stats.SplitCount; i++)
            {
                SpawnEnemy(enemy.Stats.SplitInto, enemy.HealthMultiplier, enemy.Route, enemy.WaypointIndex, enemy.transform.position - Vector3.up * 0.35f, enemy.Progress - i * 0.2f);
            }
        }
        RemoveEnemy(enemy);
    }

    public void EnemyReachedEnd(Enemy enemy)
    {
        Lives = Mathf.Max(0, Lives - enemy.Stats.Damage);
        Fx.Burst(Map.CrystalPosition + Vector3.up * 0.8f, new Color(0.85f, 0.45f, 1f), 16, 0.1f, 3f);
        PlaySound("impactBell_heavy_000", 0.5f);
        ShakeCamera(0.15f);
        RemoveEnemy(enemy);
        if (Lives <= 0 && State == GameState.Playing) Lose();
    }

    void RemoveEnemy(Enemy enemy)
    {
        Enemies.Remove(enemy);
        Destroy(enemy.gameObject);
    }

    void UpdateCursor()
    {
        if (State != GameState.Playing)
        {
            cursor.Hide();
            return;
        }
        if (MeteorArmed)
        {
            if (hoverPointValid) cursor.Show(hoverPoint, GameData.MeteorRadius, new Color(1f, 0.5f, 0.1f, 0.95f), false);
            else cursor.Hide();
            return;
        }
        if (SelectedTower != null)
        {
            cursor.Show(SelectedTower.transform.position, SelectedTower.Range, new Color(1f, 1f, 1f, 0.9f), true);
            return;
        }
        if (BuildKind.HasValue && hoverValid)
        {
            TowerStats stats = GameData.Towers[BuildKind.Value];
            bool canPlace = Map.CanBuild(hoverCell) && Gold >= stats.Cost;
            Color color = canPlace ? new Color(0.4f, 1f, 0.4f, 0.9f) : new Color(1f, 0.3f, 0.3f, 0.9f);
            cursor.Show(GridMap.CellToWorld(hoverCell), stats.Range, color, canPlace);
            return;
        }
        if (hoverValid && (Map.GetTower(hoverCell) != null || Map.IsReadyDeposit(hoverCell)))
        {
            cursor.Show(GridMap.CellToWorld(hoverCell), 0f, Color.white, true);
            return;
        }
        cursor.Hide();
    }

    public void PlaySound(string name, float volume = 1f)
    {
        if (string.IsNullOrEmpty(name)) return;
        if (!clips.TryGetValue(name, out AudioClip clip))
        {
            clip = Resources.Load<AudioClip>("Sounds/" + name);
            clips[name] = clip;
        }
        if (clip == null) return;
        float now = Time.unscaledTime;
        if (lastPlayed.TryGetValue(name, out float last) && now - last < 0.06f) return;
        lastPlayed[name] = now;
        audioSource.PlayOneShot(clip, volume);
    }
}
