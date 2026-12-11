using System.Collections.Generic;
using UnityEngine;

public class MenuBackdrop
{
    const int W = 320;
    const int H = 180;
    const int Horizon = 78;
    const float Step = 1f / 15f;
    const float SeasonTime = 9f;
    const float WipeTime = 1.2f;
    const float TowerRange = 52f;

    static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

    static readonly Vector2[] PathPoints =
    {
        new Vector2(-10f, 112f), new Vector2(52f, 112f), new Vector2(52f, 150f), new Vector2(120f, 150f),
        new Vector2(120f, 128f), new Vector2(200f, 128f), new Vector2(200f, 160f), new Vector2(262f, 160f),
        new Vector2(262f, 126f), new Vector2(298f, 126f)
    };

    static readonly Vector2Int[] TowerSpots =
    {
        new Vector2Int(36, 104), new Vector2Int(86, 142), new Vector2Int(160, 120), new Vector2Int(232, 152), new Vector2Int(284, 150)
    };

    static readonly Vector2Int CrystalSpot = new Vector2Int(302, 120);

    class Look
    {
        public Color32 SkyTop, SkyBottom, Sun, HillFar, HillNear, Grass, GrassDark, Path, PathEdge, Leaf, LeafDark, Trunk, Accent, AccentAlt;
        public int Weather;
    }

    class Ufo
    {
        public float Distance;
        public float Speed;
        public int Health;
        public float Size;
        public Color32 Dome;
        public float Bob;
    }

    class Shot
    {
        public Vector2 From;
        public Ufo Target;
        public Vector2 LastTarget;
        public float Time;
    }

    class Spark
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Life;
        public Color32 Color;
    }

    class Flake
    {
        public Vector2 Position;
        public float Speed;
        public float Phase;
    }

    public Texture2D Texture { get; private set; }

    readonly Look[] looks;
    readonly Color32[][] bases = new Color32[4][];
    readonly Color32[] frame = new Color32[W * H];
    readonly List<Ufo> ufos = new List<Ufo>();
    readonly List<Shot> shots = new List<Shot>();
    readonly List<Spark> sparks = new List<Spark>();
    readonly List<Flake> flakes = new List<Flake>();
    readonly float[] towerCooldown = new float[TowerSpots.Length];
    readonly Vector2[] towerAim = new Vector2[TowerSpots.Length];
    readonly System.Random random = new System.Random(7);
    readonly float pathLength;

    float clock;
    float lastReal = -1f;
    float accumulator;
    float spawnTimer;
    float crystalHit;
    int spawned;

    public MenuBackdrop()
    {
        looks = new[]
        {
            new Look
            {
                SkyTop = C(110, 170, 235), SkyBottom = C(195, 228, 246), Sun = C(255, 236, 140), HillFar = C(140, 192, 168), HillNear = C(108, 182, 112),
                Grass = C(122, 202, 104), GrassDark = C(96, 172, 88), Path = C(206, 172, 122), PathEdge = C(160, 126, 86),
                Leaf = C(92, 178, 84), LeafDark = C(60, 136, 62), Trunk = C(122, 84, 56), Accent = C(255, 176, 210), AccentAlt = C(255, 240, 120), Weather = 1
            },
            new Look
            {
                SkyTop = C(58, 140, 232), SkyBottom = C(150, 206, 250), Sun = C(255, 226, 90), HillFar = C(110, 170, 120), HillNear = C(82, 152, 70),
                Grass = C(152, 202, 72), GrassDark = C(122, 172, 56), Path = C(216, 182, 122), PathEdge = C(170, 130, 80),
                Leaf = C(62, 142, 52), LeafDark = C(40, 106, 40), Trunk = C(112, 76, 50), Accent = C(255, 214, 60), AccentAlt = C(255, 255, 255), Weather = 2
            },
            new Look
            {
                SkyTop = C(196, 146, 110), SkyBottom = C(242, 208, 162), Sun = C(255, 180, 90), HillFar = C(170, 122, 92), HillNear = C(182, 112, 62),
                Grass = C(212, 152, 72), GrassDark = C(182, 116, 52), Path = C(170, 132, 92), PathEdge = C(122, 86, 56),
                Leaf = C(228, 112, 40), LeafDark = C(182, 72, 30), Trunk = C(96, 64, 44), Accent = C(238, 122, 30), AccentAlt = C(242, 202, 62), Weather = 3
            },
            new Look
            {
                SkyTop = C(130, 160, 202), SkyBottom = C(212, 226, 242), Sun = C(250, 250, 236), HillFar = C(200, 214, 234), HillNear = C(226, 236, 248),
                Grass = C(240, 245, 252), GrassDark = C(208, 220, 240), Path = C(180, 190, 206), PathEdge = C(148, 160, 182),
                Leaf = C(66, 120, 108), LeafDark = C(46, 94, 88), Trunk = C(96, 70, 56), Accent = C(255, 255, 255), AccentAlt = C(220, 234, 255), Weather = 4
            }
        };
        for (int i = 1; i < PathPoints.Length; i++) pathLength += Vector2.Distance(PathPoints[i - 1], PathPoints[i]);
        for (int i = 0; i < 4; i++) bases[i] = BuildBase(looks[i]);
        for (int i = 0; i < 70; i++) flakes.Add(new Flake { Position = new Vector2(Rand(0f, W), Rand(0f, H)), Speed = Rand(10f, 20f), Phase = Rand(0f, 6.28f) });
        for (int i = 0; i < TowerSpots.Length; i++) towerAim[i] = Vector2.right;
        Texture = new Texture2D(W, H, TextureFormat.RGBA32, false);
        Texture.filterMode = FilterMode.Point;
        Texture.wrapMode = TextureWrapMode.Clamp;
        for (int i = 0; i < 60; i++) Simulate(Step);
        Render();
    }

    public void Tick(float realTime)
    {
        if (lastReal < 0f) lastReal = realTime;
        accumulator += Mathf.Min(0.5f, realTime - lastReal);
        lastReal = realTime;
        if (accumulator < Step) return;
        while (accumulator >= Step)
        {
            accumulator -= Step;
            Simulate(Step);
        }
        Render();
    }

    void Simulate(float dt)
    {
        clock += dt;
        crystalHit = Mathf.Max(0f, crystalHit - dt);
        spawnTimer -= dt;
        if (spawnTimer <= 0f)
        {
            spawned++;
            bool boss = spawned % 7 == 0;
            Color32[] domes = { C(90, 230, 220), C(130, 240, 110), C(250, 120, 200), C(250, 210, 80) };
            ufos.Add(new Ufo
            {
                Distance = 0f,
                Speed = boss ? 9f : Rand(13f, 18f),
                Health = boss ? 9 : 3,
                Size = boss ? 1.7f : 1f,
                Dome = boss ? C(230, 80, 240) : domes[random.Next(domes.Length)],
                Bob = Rand(0f, 6.28f)
            });
            spawnTimer = Rand(1.1f, 1.9f);
        }
        for (int i = ufos.Count - 1; i >= 0; i--)
        {
            Ufo ufo = ufos[i];
            ufo.Distance += ufo.Speed * dt;
            ufo.Bob += dt * 4f;
            if (ufo.Distance >= pathLength)
            {
                crystalHit = 0.35f;
                Burst(CrystalSpot, C(230, 140, 255), 10);
                ufos.RemoveAt(i);
            }
        }
        for (int t = 0; t < TowerSpots.Length; t++)
        {
            towerCooldown[t] -= dt;
            Vector2 muzzle = new Vector2(TowerSpots[t].x, TowerSpots[t].y - 17);
            Ufo target = null;
            float best = -1f;
            foreach (Ufo ufo in ufos)
            {
                Vector2 position = UfoPosition(ufo);
                if (Vector2.Distance(position, muzzle) > TowerRange) continue;
                if (ufo.Distance > best)
                {
                    best = ufo.Distance;
                    target = ufo;
                }
            }
            if (target == null) continue;
            towerAim[t] = (UfoPosition(target) - muzzle).normalized;
            if (towerCooldown[t] > 0f) continue;
            towerCooldown[t] = Rand(0.7f, 1.1f);
            shots.Add(new Shot { From = muzzle + towerAim[t] * 4f, Target = target, LastTarget = UfoPosition(target) });
        }
        for (int i = shots.Count - 1; i >= 0; i--)
        {
            Shot shot = shots[i];
            shot.Time += dt / 0.28f;
            if (shot.Target != null && ufos.Contains(shot.Target)) shot.LastTarget = UfoPosition(shot.Target);
            if (shot.Time < 1f) continue;
            shots.RemoveAt(i);
            if (shot.Target == null || !ufos.Contains(shot.Target)) continue;
            shot.Target.Health--;
            Burst(shot.LastTarget, C(255, 240, 150), 3);
            if (shot.Target.Health > 0) continue;
            Burst(shot.LastTarget, C(255, 150, 40), 10);
            Burst(shot.LastTarget, C(255, 230, 90), 8);
            ufos.Remove(shot.Target);
        }
        for (int i = sparks.Count - 1; i >= 0; i--)
        {
            Spark spark = sparks[i];
            spark.Velocity.y += 60f * dt;
            spark.Position += spark.Velocity * dt;
            spark.Life -= dt;
            if (spark.Life <= 0f) sparks.RemoveAt(i);
        }
        foreach (Flake flake in flakes)
        {
            flake.Phase += dt * 2f;
            flake.Position.y += flake.Speed * dt;
            flake.Position.x += (Mathf.Sin(flake.Phase) * 8f + 4f) * dt;
            if (flake.Position.y > H) flake.Position = new Vector2(Rand(-20f, W), -2f);
            if (flake.Position.x > W) flake.Position.x -= W;
        }
    }

    void Render()
    {
        float cycle = clock / SeasonTime;
        int season = Mathf.FloorToInt(cycle) % 4;
        int previous = (season + 3) % 4;
        float wipe = (clock - Mathf.Floor(cycle) * SeasonTime) / WipeTime;
        Color32[] current = bases[season];
        if (wipe >= 1f)
        {
            System.Array.Copy(current, frame, frame.Length);
        }
        else
        {
            Color32[] old = bases[previous];
            int threshold = Mathf.FloorToInt(wipe * 17f);
            for (int y = 0; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    int index = y * W + x;
                    frame[index] = Bayer[(x & 3) + ((y & 3) << 2)] < threshold ? current[index] : old[index];
                }
            }
        }
        Look look = looks[season];
        DrawClouds();
        if (look.Weather == 2) DrawBirds();
        DrawCrystal();
        for (int t = 0; t < TowerSpots.Length; t++) DrawTurret(t);
        List<Ufo> ordered = new List<Ufo>(ufos);
        ordered.Sort((a, b) => UfoPosition(a).y.CompareTo(UfoPosition(b).y));
        foreach (Ufo ufo in ordered) DrawUfo(ufo);
        foreach (Shot shot in shots)
        {
            Vector2 p = Vector2.Lerp(shot.From, shot.LastTarget, shot.Time);
            Vector2 tail = Vector2.Lerp(shot.From, shot.LastTarget, Mathf.Max(0f, shot.Time - 0.15f));
            Line(frame, tail, p, C(255, 200, 90));
            Fill(frame, Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), 2, 2, C(255, 250, 200));
        }
        foreach (Spark spark in sparks) Px(frame, Mathf.RoundToInt(spark.Position.x), Mathf.RoundToInt(spark.Position.y), spark.Color);
        if (look.Weather != 2) DrawWeather(look);
        Texture.SetPixels32(frame);
        Texture.Apply(false);
    }

    Color32[] BuildBase(Look look)
    {
        Color32[] buffer = new Color32[W * H];
        for (int y = 0; y < H; y++)
        {
            for (int x = 0; x < W; x++)
            {
                Color32 color;
                if (y < Horizon)
                {
                    float level = y / (float)Horizon * 5f;
                    int band = Mathf.FloorToInt(level);
                    if ((level - band) * 16f > Bayer[(x & 3) + ((y & 3) << 2)]) band++;
                    color = Color32.Lerp(look.SkyTop, look.SkyBottom, band / 5f);
                }
                else
                {
                    color = ((x * 7 + y * 13) % 23 == 0 || (x * 3 + y * 5) % 37 == 0) ? look.GrassDark : look.Grass;
                }
                Px(buffer, x, y, color);
            }
        }
        Disc(buffer, 46, 24, 10, look.Sun);
        Disc(buffer, 44, 22, 4, Color32.Lerp(look.Sun, C(255, 255, 255), 0.6f));
        for (int x = 0; x < W; x++)
        {
            int far = Mathf.RoundToInt(Horizon - 16f - 8f * Mathf.Sin(x * 0.03f + 1f) - 5f * Mathf.Sin(x * 0.071f));
            for (int y = far; y < Horizon; y++) Px(buffer, x, y, look.HillFar);
            int near = Mathf.RoundToInt(Horizon - 5f - 6f * Mathf.Sin(x * 0.045f + 3f));
            for (int y = near; y < Horizon + 2; y++) Px(buffer, x, y, look.HillNear);
            if (x % 9 == 0) Disc(buffer, x, near - 1, 3, look.LeafDark);
        }
        for (int y = Horizon; y < H; y++)
        {
            for (int x = 0; x < W; x++)
            {
                float distance = PathDistance(new Vector2(x, y));
                if (distance <= 5.2f) Px(buffer, x, y, ((x + y * 3) % 17 == 0) ? look.PathEdge : look.Path);
                else if (distance <= 6.6f) Px(buffer, x, y, look.PathEdge);
            }
        }
        System.Random scatter = new System.Random(11);
        for (int i = 0; i < 260; i++)
        {
            int x = scatter.Next(W);
            int y = scatter.Next(Horizon + 2, H);
            if (PathDistance(new Vector2(x, y)) < 8f) continue;
            if (look.Weather == 1 || look.Weather == 2) Px(buffer, x, y, scatter.Next(3) == 0 ? look.AccentAlt : look.Accent);
            else if (look.Weather == 3 && i % 3 == 0) Fill(buffer, x, y, 2, 1, look.Accent);
            else if (look.Weather == 4) Px(buffer, x, y, look.GrassDark);
        }
        Disc(buffer, 4, 110, 8, C(70, 40, 100));
        Disc(buffer, 4, 110, 5, C(140, 70, 200));
        List<Vector2Int> trees = new List<Vector2Int>();
        System.Random planter = new System.Random(3);
        int attempts = 0;
        while (trees.Count < 34 && attempts < 2000)
        {
            attempts++;
            Vector2Int spot = new Vector2Int(planter.Next(4, W - 4), planter.Next(Horizon + 4, H + 4));
            if (PathDistance(spot) < 11f) continue;
            if (Mathf.Abs(spot.x - CrystalSpot.x) < 16 && Mathf.Abs(spot.y - CrystalSpot.y) < 20) continue;
            bool blocked = false;
            foreach (Vector2Int tower in TowerSpots)
            {
                if (Mathf.Abs(spot.x - tower.x) < 12 && spot.y > tower.y - 20 && spot.y < tower.y + 10) blocked = true;
            }
            foreach (Vector2Int other in trees)
            {
                if (Mathf.Abs(other.x - spot.x) < 9 && Mathf.Abs(other.y - spot.y) < 6) blocked = true;
            }
            if (!blocked) trees.Add(spot);
        }
        List<Vector2Int> drawables = new List<Vector2Int>(trees);
        drawables.AddRange(TowerSpots);
        drawables.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (Vector2Int spot in drawables)
        {
            if (System.Array.IndexOf(TowerSpots, spot) >= 0) DrawTowerBase(buffer, spot);
            else DrawTree(buffer, spot, look);
        }
        Fill(buffer, CrystalSpot.x - 8, CrystalSpot.y + 2, 17, 4, C(120, 120, 132));
        Fill(buffer, CrystalSpot.x - 6, CrystalSpot.y + 1, 13, 1, C(160, 160, 172));
        return buffer;
    }

    void DrawTree(Color32[] buffer, Vector2Int foot, Look look)
    {
        int x = foot.x;
        int y = foot.y;
        if (look.Weather == 4)
        {
            Fill(buffer, x - 1, y - 3, 2, 3, look.Trunk);
            for (int row = 0; row < 12; row++)
            {
                int half = (row % 4) + row / 3;
                Color32 color = row % 4 == 0 ? C(250, 252, 255) : (row % 2 == 0 ? look.LeafDark : look.Leaf);
                Fill(buffer, x - half, y - 15 + row, half * 2, 1, color);
            }
            return;
        }
        Fill(buffer, x - 1, y - 4, 2, 4, look.Trunk);
        Disc(buffer, x, y - 9, 5, look.LeafDark);
        Disc(buffer, x - 1, y - 10, 4, look.Leaf);
        Px(buffer, x - 3, y - 12, Color32.Lerp(look.Leaf, C(255, 255, 255), 0.35f));
        if (look.Weather == 1)
        {
            Px(buffer, x + 1, y - 12, look.Accent);
            Px(buffer, x - 2, y - 8, look.Accent);
            Px(buffer, x + 2, y - 9, look.Accent);
        }
    }

    void DrawTowerBase(Color32[] buffer, Vector2Int foot)
    {
        int x = foot.x;
        int y = foot.y;
        Fill(buffer, x - 5, y - 12, 10, 12, C(150, 150, 162));
        Fill(buffer, x + 3, y - 12, 2, 12, C(118, 118, 132));
        for (int row = y - 10; row < y; row += 3) Fill(buffer, x - 5, row, 10, 1, C(128, 128, 142));
        Fill(buffer, x - 6, y - 14, 12, 2, C(170, 170, 182));
        Px(buffer, x - 3, y - 15, C(170, 170, 182));
        Px(buffer, x, y - 15, C(170, 170, 182));
        Px(buffer, x + 3, y - 15, C(170, 170, 182));
        Fill(buffer, x - 1, y - 5, 2, 5, C(90, 64, 46));
    }

    void DrawTurret(int index)
    {
        Vector2Int foot = TowerSpots[index];
        Vector2 muzzle = new Vector2(foot.x, foot.y - 17);
        Fill(frame, foot.x - 2, foot.y - 18, 5, 3, C(80, 84, 98));
        Line(frame, muzzle, muzzle + towerAim[index] * 5f, C(50, 52, 62));
        if (towerCooldown[index] > 0.6f) Px(frame, Mathf.RoundToInt(muzzle.x + towerAim[index].x * 6f), Mathf.RoundToInt(muzzle.y + towerAim[index].y * 6f), C(255, 230, 120));
    }

    void DrawCrystal()
    {
        int cx = CrystalSpot.x;
        int cy = CrystalSpot.y - 10;
        float pulse = 0.5f + 0.5f * Mathf.Sin(clock * 3f);
        Color32 glow = crystalHit > 0f ? C(255, 90, 90) : C(210, 150, 255);
        int radius = 14 + Mathf.RoundToInt(pulse * 3f);
        for (int y = -radius; y <= radius; y++)
        {
            for (int x = -radius; x <= radius; x++)
            {
                float d = Mathf.Sqrt(x * x + y * y) / radius;
                if (d > 1f) continue;
                int px = cx + x;
                int py = cy + y;
                if (Bayer[(px & 3) + ((py & 3) << 2)] < (1f - d) * 9f) Blend(px, py, glow, 0.45f);
            }
        }
        for (int dy = -11; dy <= 11; dy++)
        {
            int half = Mathf.RoundToInt((11 - Mathf.Abs(dy)) * 0.55f);
            for (int dx = -half; dx <= half; dx++)
            {
                Color32 color = dx < 0 ? C(150, 80, 220) : C(205, 145, 255);
                if (dx == -half || dx == half) color = C(90, 40, 140);
                if (dx == 1 && dy < 0 && dy > -8) color = C(245, 220, 255);
                Px(frame, cx + dx, cy + dy, color);
            }
        }
    }

    void DrawUfo(Ufo ufo)
    {
        Vector2 position = UfoPosition(ufo);
        int cx = Mathf.RoundToInt(position.x);
        int cy = Mathf.RoundToInt(position.y);
        int rx = Mathf.RoundToInt(6f * ufo.Size);
        int ry = Mathf.Max(2, Mathf.RoundToInt(2f * ufo.Size));
        int dome = Mathf.RoundToInt(3f * ufo.Size);
        Fill(frame, cx - rx + 2, cy + ry + 4, rx * 2 - 4, 1, C(0, 0, 0, 60), true);
        Ellipse(cx, cy - ry, dome, dome, ufo.Dome);
        Px(frame, cx - dome / 2, cy - ry - dome / 2, C(255, 255, 255));
        Ellipse(cx, cy, rx, ry, C(176, 180, 198));
        Fill(frame, cx - rx + 1, cy + 1, rx * 2 - 1, ry, C(108, 112, 134));
        bool blink = Mathf.FloorToInt(clock * 6f + ufo.Bob) % 2 == 0;
        for (int i = -1; i <= 1; i++) Px(frame, cx + i * (rx - 2), cy + 1, blink == (i == 0) ? C(255, 230, 90) : C(255, 90, 80));
    }

    void DrawClouds()
    {
        for (int i = 0; i < 4; i++)
        {
            float x = Mathf.Repeat(clock * (4f + i * 1.5f) + i * 97f, W + 60f) - 30f;
            int y = 12 + i * 9;
            int cx = Mathf.RoundToInt(x);
            Color32 white = C(255, 255, 255);
            Ellipse(cx, y, 12, 4, white);
            Ellipse(cx - 7, y + 1, 7, 3, white);
            Ellipse(cx + 8, y - 1, 8, 4, white);
            Fill(frame, cx - 14, y + 3, 28, 1, C(226, 236, 248));
        }
    }

    void DrawBirds()
    {
        for (int i = 0; i < 3; i++)
        {
            int x = Mathf.RoundToInt(Mathf.Repeat(clock * 22f + i * 40f, W + 40f) - 20f);
            int y = 30 + i * 6 + Mathf.RoundToInt(Mathf.Sin(clock * 2f + i) * 2f);
            bool up = Mathf.FloorToInt(clock * 5f + i) % 2 == 0;
            Color32 color = C(50, 60, 80);
            Px(frame, x, y, color);
            Px(frame, x - 1, up ? y - 1 : y + 1, color);
            Px(frame, x + 1, up ? y - 1 : y + 1, color);
            Px(frame, x - 2, up ? y - 2 : y + 1, color);
            Px(frame, x + 2, up ? y - 2 : y + 1, color);
        }
    }

    void DrawWeather(Look look)
    {
        foreach (Flake flake in flakes)
        {
            int x = Mathf.RoundToInt(flake.Position.x);
            int y = Mathf.RoundToInt(flake.Position.y);
            Color32 color = flake.Speed > 15f ? look.Accent : look.AccentAlt;
            if (look.Weather == 4)
            {
                Px(frame, x, y, color);
                if (flake.Speed > 17f) Px(frame, x + 1, y, color);
            }
            else if (look.Weather == 3)
            {
                bool flip = Mathf.Sin(flake.Phase * 2f) > 0f;
                Px(frame, x, y, color);
                Px(frame, flip ? x + 1 : x, flip ? y : y + 1, color);
            }
            else
            {
                Px(frame, x, y, color);
                if (flake.Speed > 16f) Px(frame, x + 1, y + 1, color);
            }
        }
    }

    Vector2 UfoPosition(Ufo ufo)
    {
        Vector2 point = PointAt(ufo.Distance);
        return new Vector2(point.x, point.y - 7f * ufo.Size + Mathf.Sin(ufo.Bob) * 1.2f);
    }

    Vector2 PointAt(float distance)
    {
        for (int i = 1; i < PathPoints.Length; i++)
        {
            float length = Vector2.Distance(PathPoints[i - 1], PathPoints[i]);
            if (distance <= length) return Vector2.Lerp(PathPoints[i - 1], PathPoints[i], distance / length);
            distance -= length;
        }
        return PathPoints[PathPoints.Length - 1];
    }

    static float PathDistance(Vector2 point)
    {
        float best = float.MaxValue;
        for (int i = 1; i < PathPoints.Length; i++)
        {
            Vector2 a = PathPoints[i - 1];
            Vector2 b = PathPoints[i];
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(point - a, ab) / ab.sqrMagnitude);
            best = Mathf.Min(best, Vector2.Distance(point, a + ab * t));
        }
        return best;
    }

    void Burst(Vector2 position, Color32 color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = Rand(0f, 6.28f);
            float speed = Rand(15f, 45f);
            sparks.Add(new Spark
            {
                Position = position,
                Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) - 0.6f) * speed,
                Life = Rand(0.3f, 0.7f),
                Color = color
            });
        }
    }

    void Blend(int x, int y, Color32 color, float amount)
    {
        if (x < 0 || y < 0 || x >= W || y >= H) return;
        int index = (H - 1 - y) * W + x;
        frame[index] = Color32.Lerp(frame[index], color, amount);
    }

    static void Px(Color32[] buffer, int x, int y, Color32 color)
    {
        if (x < 0 || y < 0 || x >= W || y >= H) return;
        buffer[(H - 1 - y) * W + x] = color;
    }

    static void Fill(Color32[] buffer, int x, int y, int width, int height, Color32 color, bool blend = false)
    {
        for (int j = y; j < y + height; j++)
        {
            for (int i = x; i < x + width; i++)
            {
                if (i < 0 || j < 0 || i >= W || j >= H) continue;
                int index = (H - 1 - j) * W + i;
                buffer[index] = blend ? Color32.Lerp(buffer[index], C(color.r, color.g, color.b), color.a / 255f) : color;
            }
        }
    }

    static void Disc(Color32[] buffer, int cx, int cy, int radius, Color32 color)
    {
        for (int y = -radius; y <= radius; y++)
        {
            for (int x = -radius; x <= radius; x++)
            {
                if (x * x + y * y <= radius * radius + radius) Px(buffer, cx + x, cy + y, color);
            }
        }
    }

    void Ellipse(int cx, int cy, int rx, int ry, Color32 color)
    {
        for (int y = -ry; y <= ry; y++)
        {
            for (int x = -rx; x <= rx; x++)
            {
                float d = (x * x) / (float)(rx * rx) + (y * y) / (float)(ry * ry);
                if (d <= 1.05f) Px(frame, cx + x, cy + y, color);
            }
        }
    }

    static void Line(Color32[] buffer, Vector2 from, Vector2 to, Color32 color)
    {
        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(from, to)));
        for (int i = 0; i <= steps; i++)
        {
            Vector2 p = Vector2.Lerp(from, to, i / (float)steps);
            Px(buffer, Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), color);
        }
    }

    float Rand(float min, float max)
    {
        return min + (float)random.NextDouble() * (max - min);
    }

    static Color32 C(byte r, byte g, byte b, byte a = 255)
    {
        return new Color32(r, g, b, a);
    }
}
