using System.Collections.Generic;
using UnityEngine;

public class GridMap
{
    static readonly string[] InnerDecorations = { "tile-tree", "tile-tree-double", "tile-tree-quad", "tile-rock" };
    static readonly string[] OuterDecorations = { "tile-tree", "tile-tree-double", "tile-tree-quad", "tile-rock", "tile-crystal" };
    const int Border = 8;

    class Deposit
    {
        public Vector2Int Cell;
        public Transform Gem;
        public bool Ready;
    }

    public readonly int Width;
    public readonly int Height;
    public readonly List<List<Vector3>> Paths = new List<List<Vector3>>();
    public Transform Root { get; private set; }
    public Transform Decor { get; private set; }
    public Vector3 CrystalPosition { get; private set; }

    readonly bool[,] path;
    readonly bool[,] blocked;
    readonly bool[,] lake;
    Material waterMaterial;
    Color waterBase;
    bool frozen;
    readonly Tower[,] towers;
    readonly List<Deposit> deposits = new List<Deposit>();
    readonly Dictionary<Vector2Int, List<Transform>> cellProps = new Dictionary<Vector2Int, List<Transform>>();

    public Vector3 Center
    {
        get { return new Vector3((Width - 1) * 0.5f, 0f, (Height - 1) * 0.5f); }
    }

    public GridMap(LevelDefinition level, Transform parent)
    {
        Width = level.Width;
        Height = level.Height;
        path = new bool[Width, Height];
        blocked = new bool[Width, Height];
        lake = new bool[Width, Height];
        towers = new Tower[Width, Height];
        Root = new GameObject("Map").transform;
        Root.SetParent(parent, false);
        Decor = new GameObject("Decorations").transform;
        Decor.SetParent(Root, false);
        foreach (Vector2Int[] waypoints in level.Paths)
        {
            MarkPath(waypoints);
            List<Vector3> route = new List<Vector3>();
            foreach (Vector2Int point in waypoints) route.Add(CellToWorld(point));
            Paths.Add(route);
        }
        MarkLake(level);
        BuildTiles(level);
        BuildGround(level);
        ProjectLayers.Apply(Root, ProjectLayers.Environment);
        ProjectLayers.Apply(Decor, ProjectLayers.Decoration);
    }

    public static Vector3 CellToWorld(Vector2Int cell)
    {
        return new Vector3(cell.x, 0f, cell.y);
    }

    public bool WorldToCell(Vector3 position, out Vector2Int cell)
    {
        cell = new Vector2Int(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.z));
        return InBounds(cell);
    }

    public bool InBounds(Vector2Int cell)
    {
        return cell.x >= 0 && cell.y >= 0 && cell.x < Width && cell.y < Height;
    }

    public bool CanBuild(Vector2Int cell)
    {
        return InBounds(cell) && !path[cell.x, cell.y] && !blocked[cell.x, cell.y] && towers[cell.x, cell.y] == null;
    }

    public Tower GetTower(Vector2Int cell)
    {
        return InBounds(cell) ? towers[cell.x, cell.y] : null;
    }

    public void SetTower(Vector2Int cell, Tower tower)
    {
        if (!InBounds(cell)) return;
        towers[cell.x, cell.y] = tower;
        if (tower == null || !cellProps.TryGetValue(cell, out List<Transform> props)) return;
        foreach (Transform prop in props)
        {
            if (prop != null) Object.Destroy(prop.gameObject);
        }
        cellProps.Remove(cell);
    }

    public bool IsReadyDeposit(Vector2Int cell)
    {
        foreach (Deposit deposit in deposits)
        {
            if (deposit.Cell == cell) return deposit.Ready;
        }
        return false;
    }

    public bool TryHarvest(Vector2Int cell)
    {
        foreach (Deposit deposit in deposits)
        {
            if (deposit.Cell != cell || !deposit.Ready) continue;
            deposit.Ready = false;
            MoveToPoint mover = deposit.Gem.GetComponent<MoveToPoint>();
            if (mover == null) mover = deposit.Gem.gameObject.AddComponent<MoveToPoint>();
            mover.Go(CrystalPosition + Vector3.up * 0.8f, 7f);
            return true;
        }
        return false;
    }

    public void RefreshDeposits()
    {
        foreach (Deposit deposit in deposits)
        {
            deposit.Ready = true;
            MoveToPoint mover = deposit.Gem.GetComponent<MoveToPoint>();
            if (mover != null) mover.enabled = false;
            deposit.Gem.gameObject.SetActive(true);
        }
    }

    public void AnimateDeposits(float time)
    {
        if (waterMaterial != null)
        {
            float wave = Mathf.Sin(time * (frozen ? 0.8f : 1.8f));
            waterMaterial.color = waterBase * (1f + wave * (frozen ? 0.04f : 0.12f));
        }
        foreach (Deposit deposit in deposits)
        {
            if (!deposit.Ready) continue;
            deposit.Gem.localPosition = new Vector3(deposit.Cell.x, 0.55f + Mathf.Sin(time * 2.5f + deposit.Cell.x) * 0.08f, deposit.Cell.y);
            deposit.Gem.localRotation = Quaternion.Euler(0f, time * 90f, 0f);
        }
    }

    void MarkPath(Vector2Int[] waypoints)
    {
        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            Vector2Int a = waypoints[i];
            Vector2Int b = waypoints[i + 1];
            Vector2Int step = new Vector2Int(System.Math.Sign(b.x - a.x), System.Math.Sign(b.y - a.y));
            Vector2Int current = a;
            int guard = 0;
            while (guard++ < 1000)
            {
                if (InBounds(current)) path[current.x, current.y] = true;
                if (current == b) break;
                current += step;
            }
        }
    }

    void MarkLake(LevelDefinition level)
    {
        if (level.LakeSize.x <= 0f || level.LakeSize.y <= 0f) return;
        frozen = level.Season == Season.Winter;
        for (int x = 0; x < Width; x++)
        {
            for (int z = 0; z < Height; z++)
            {
                float dx = (x - level.LakeCenter.x) / level.LakeSize.x;
                float dz = (z - level.LakeCenter.y) / level.LakeSize.y;
                if (dx * dx + dz * dz > 1f || path[x, z] || NearPath(x, z)) continue;
                lake[x, z] = true;
                blocked[x, z] = true;
            }
        }
    }

    Transform BuildWater(string model, Vector3 position)
    {
        Transform tile = Models.Spawn(model, Root, position + Vector3.down * 0.06f);
        Color tint = frozen ? new Color(0.62f, 0.84f, 1f) : new Color(0.42f, 0.62f, 1.45f);
        Renderer renderer = tile.GetComponentInChildren<Renderer>();
        Color source = renderer != null ? renderer.sharedMaterial.color : Color.white;
        Palette.Tint(tile, tint);
        if (renderer != null && waterMaterial == null)
        {
            waterMaterial = renderer.sharedMaterial;
            waterBase = source * tint;
            if (waterMaterial.HasProperty("_Glossiness")) waterMaterial.SetFloat("_Glossiness", frozen ? 0.9f : 0.75f);
        }
        return tile;
    }

    bool NearPath(int x, int z)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dz = -1; dz <= 1; dz++)
            {
                int nx = x + dx;
                int nz = z + dz;
                if (nx >= 0 && nz >= 0 && nx < Width && nz < Height && path[nx, nz]) return true;
            }
        }
        return false;
    }

    void BuildTiles(LevelDefinition level)
    {
        System.Random random = new System.Random(level.Seed);
        string theme = level.Theme;
        float tileY = -Models.TileHeight;
        Scenery.Set set = Scenery.ForSeason(level.Season);
        Scenery.ActiveTint = level.Style.DecorTint;
        Color tileTint = level.Style.TileTint;
        HashSet<Vector2Int> depositCells = PickDeposits(level, random);
        HashSet<Vector2Int> landmarkCells = PickLandmarks(random, depositCells, 3);
        for (int x = -Border; x < Width + Border; x++)
        {
            for (int z = -Border; z < Height + Border; z++)
            {
                bool inside = x >= 0 && z >= 0 && x < Width && z < Height;
                Vector2Int cell = new Vector2Int(x, z);
                Vector3 surface = new Vector3(x, 0f, z);
                string name;
                if (inside && lake[x, z])
                {
                    BuildWater(theme + "tile", new Vector3(x, tileY, z));
                    if (x == Mathf.RoundToInt(level.LakeCenter.x) && z == Mathf.RoundToInt(level.LakeCenter.y)) Models.SpawnFit(frozen ? "Holiday/sled" : "Nature/canoe", Decor, new Vector3(x, -0.06f, z), frozen ? 0.6f : 0.9f);
                    continue;
                }
                if (inside && path[x, z])
                {
                    name = "tile-dirt";
                }
                else if (inside && depositCells.Contains(cell))
                {
                    name = "tile-crystal";
                    blocked[x, z] = true;
                }
                else if (inside && landmarkCells.Contains(cell))
                {
                    name = "tile";
                    blocked[x, z] = true;
                    Scenery.Place(Scenery.Pick(set.Landmarks, random), Decor, surface, random);
                    Scenery.Place(Scenery.Pick(set.Small, random), Decor, surface + new Vector3(0.36f, 0f, -0.32f), random);
                }
                else if (!inside)
                {
                    int ring = Mathf.Max(Mathf.Max(-x, x - Width + 1), Mathf.Max(-z, z - Height + 1));
                    double chance = ring <= 2 ? 0.35 : 0.5;
                    name = random.NextDouble() < chance ? OuterDecorations[random.Next(OuterDecorations.Length)] : "tile";
                    DecorateOuter(name == "tile", surface, set, random);
                }
                else if (!NearPath(x, z) && random.NextDouble() < 0.1)
                {
                    name = InnerDecorations[random.Next(InnerDecorations.Length)];
                    blocked[x, z] = true;
                    if (random.NextDouble() < 0.5) Scenery.Place(Scenery.Pick(set.Small, random), Decor, surface + Scenery.Jitter(random, 0.35f), random);
                }
                else
                {
                    name = "tile";
                    if (random.NextDouble() < 0.22) AddCellProp(cell, Scenery.Place(Scenery.Pick(set.Small, random), Decor, surface + Scenery.Jitter(random, 0.32f), random));
                }
                string model = name == "tile-dirt" ? name : theme + name;
                Transform tile = Models.Spawn(model, Root, new Vector3(x, tileY, z));
                if (name != "tile-dirt") Palette.Tint(tile, tileTint);
            }
        }
        BuildWilderness(set, random);
        foreach (Vector2Int cell in depositCells)
        {
            Transform gem = Models.SpawnFit("detail-crystal", Root, CellToWorld(cell), 0.32f, true);
            deposits.Add(new Deposit { Cell = cell, Gem = gem, Ready = true });
        }
        foreach (List<Vector3> route in Paths) Models.Spawn("spawn-round", Root, route[0]);
        CrystalPosition = Paths[0][Paths[0].Count - 1];
    }

    void DecorateOuter(bool plain, Vector3 surface, Scenery.Set set, System.Random random)
    {
        double roll = random.NextDouble();
        if (plain)
        {
            if (roll < 0.45) Scenery.Place(Scenery.Pick(set.Big, random), Decor, surface + Scenery.Jitter(random, 0.2f), random);
            else if (roll < 0.7) Scenery.Place(Scenery.Pick(set.Medium, random), Decor, surface + Scenery.Jitter(random, 0.25f), random);
            else if (roll < 0.73) Scenery.Place(Scenery.Pick(set.Landmarks, random), Decor, surface, random);
        }
        if (random.NextDouble() < 0.35) Scenery.Place(Scenery.Pick(set.Small, random), Decor, surface + Scenery.Jitter(random, 0.38f), random);
    }

    void BuildWilderness(Scenery.Set set, System.Random random)
    {
        const float step = 1.4f;
        const float far = 14f;
        float y = -Models.TileHeight + 0.01f;
        for (float x = -Border - far; x < Width + Border + far; x += step)
        {
            for (float z = -Border - far; z < Height + Border + far; z += step)
            {
                bool nearMap = x > -Border - 0.5f && x < Width + Border - 0.5f && z > -Border - 0.5f && z < Height + Border - 0.5f;
                if (nearMap) continue;
                Vector3 position = new Vector3(x, y, z) + Scenery.Jitter(random, 0.5f);
                double roll = random.NextDouble();
                if (roll < 0.5) Scenery.Place(Scenery.Pick(set.Big, random), Decor, position, random);
                else if (roll < 0.68) Scenery.Place(Scenery.Pick(set.Medium, random), Decor, position, random);
                else if (roll < 0.8) Scenery.Place(Scenery.Pick(set.Small, random), Decor, position, random);
                else if (roll < 0.815) Scenery.Place(Scenery.Pick(set.Landmarks, random), Decor, position, random);
            }
        }
    }

    void AddCellProp(Vector2Int cell, Transform prop)
    {
        if (!cellProps.TryGetValue(cell, out List<Transform> list))
        {
            list = new List<Transform>();
            cellProps[cell] = list;
        }
        list.Add(prop);
    }

    HashSet<Vector2Int> PickLandmarks(System.Random random, HashSet<Vector2Int> taken, int count)
    {
        HashSet<Vector2Int> result = new HashSet<Vector2Int>();
        int attempts = 0;
        while (result.Count < count && attempts++ < 500)
        {
            Vector2Int cell = new Vector2Int(random.Next(1, Width - 1), random.Next(1, Height - 1));
            if (path[cell.x, cell.y] || NearPath(cell.x, cell.y) || lake[cell.x, cell.y] || taken.Contains(cell)) continue;
            bool tooClose = false;
            foreach (Vector2Int other in taken)
            {
                if (Mathf.Abs(other.x - cell.x) + Mathf.Abs(other.y - cell.y) < 3) tooClose = true;
            }
            foreach (Vector2Int other in result)
            {
                if (Mathf.Abs(other.x - cell.x) + Mathf.Abs(other.y - cell.y) < 5) tooClose = true;
            }
            if (!tooClose) result.Add(cell);
        }
        return result;
    }

    HashSet<Vector2Int> PickDeposits(LevelDefinition level, System.Random random)
    {
        HashSet<Vector2Int> result = new HashSet<Vector2Int>();
        int attempts = 0;
        while (result.Count < level.Deposits && attempts++ < 500)
        {
            int x = random.Next(1, Width - 1);
            int z = random.Next(1, Height - 1);
            if (path[x, z] || NearPath(x, z) || lake[x, z]) continue;
            Vector2Int cell = new Vector2Int(x, z);
            bool tooClose = false;
            foreach (Vector2Int other in result)
            {
                if (Mathf.Abs(other.x - x) + Mathf.Abs(other.y - z) < 5) tooClose = true;
            }
            if (!tooClose) result.Add(cell);
        }
        return result;
    }

    void BuildGround(LevelDefinition level)
    {
        Color fallback = level.Theme == "snow-" ? new Color(0.92f, 0.95f, 1f) : new Color(0.55f, 0.92f, 0.7f);
        Color color = Models.SurfaceColor(level.Theme + "tile", fallback);
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        Object.Destroy(ground.GetComponent<Collider>());
        ground.name = "Podloze";
        ground.transform.SetParent(Root, false);
        ground.transform.localPosition = new Vector3(Center.x, -Models.TileHeight + 0.01f, Center.z);
        ground.transform.localScale = new Vector3(40f, 1f, 40f);
        ground.GetComponent<Renderer>().sharedMaterial = Palette.Get(color * level.Style.TileTint);
        Weather.Create(level.Style, Root, Center, Width, Height);
    }
}
