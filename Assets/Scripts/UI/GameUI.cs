using System.Collections.Generic;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    const float RefHeight = 1080f;
    static readonly TowerKind[] BuildOrder = { TowerKind.Turret, TowerKind.Ballista, TowerKind.Cannon, TowerKind.Catapult };

    static readonly Color Cream = new Color(1f, 0.97f, 0.88f);
    static readonly Color Brown = new Color(0.42f, 0.27f, 0.15f);
    static readonly Color TextDark = new Color(0.3f, 0.2f, 0.11f);
    static readonly Color TextSoft = new Color(0.5f, 0.38f, 0.26f);
    static readonly Color Gold = new Color(1f, 0.72f, 0.2f);

    Game game;
    float scale = 1f;
    float width = 1920f;
    bool stylesReady;
    Font display;
    Font body;
    Texture2D white;
    Texture2D coin;
    Texture2D starFull;
    Texture2D starEmpty;
    Texture2D badge;
    GUIStyle panel;
    GUIStyle chip;
    GUIStyle card;
    GUIStyle cardSelected;
    GUIStyle greenButton;
    GUIStyle blueButton;
    GUIStyle orangeButton;
    GUIStyle redButton;
    GUIStyle titleText;
    GUIStyle headingText;
    GUIStyle valueText;
    GUIStyle cardText;
    GUIStyle bodyText;
    GUIStyle bodyCenter;
    GUIStyle smallText;
    GUIStyle badgeText;
    MenuBackdrop backdrop;
    SeasonGlow seasonGlow;
    readonly Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>();
    string toast;
    float toastUntil;

    public void Init(Game owner)
    {
        game = owner;
    }

    public void Toast(string message)
    {
        toast = message;
        toastUntil = Time.unscaledTime + 2.5f;
    }

    void UpdateScale()
    {
        scale = Mathf.Max(0.3f, Screen.height / RefHeight);
        width = Screen.width / scale;
    }

    Vector2 MouseVirtual()
    {
        return new Vector2(Input.mousePosition.x / scale, (Screen.height - Input.mousePosition.y) / scale);
    }

    public bool IsMouseOverUI()
    {
        if (game == null || game.State != GameState.Playing || game.ShowHelp) return true;
        UpdateScale();
        Vector2 mouse = MouseVirtual();
        if (TopLeftRect().Contains(mouse) || TopRightRect().Contains(mouse)) return true;
        if (BuildBarRect().Contains(mouse) || WavePanelRect().Contains(mouse)) return true;
        return game.SelectedTower != null && TowerPanelRect().Contains(mouse);
    }

    Rect TopLeftRect()
    {
        return new Rect(0f, 0f, 700f, 100f);
    }

    Rect TopRightRect()
    {
        return new Rect(width - 330f, 0f, 330f, 100f);
    }

    const float CardWidth = 236f;
    const float CardHeight = 118f;
    const float CardGap = 10f;

    Rect BuildBarRect()
    {
        float h = 5f * CardHeight + 4f * CardGap + 28f;
        return new Rect(16f, 110f, CardWidth + 28f, h);
    }

    Rect CardRect(int index)
    {
        Rect bar = BuildBarRect();
        return new Rect(bar.x + 14f, bar.y + 14f + index * (CardHeight + CardGap), CardWidth, CardHeight);
    }

    Rect WavePanelRect()
    {
        return new Rect(width - 360f, 110f, 340f, 236f);
    }

    Rect TowerPanelRect()
    {
        return new Rect(width - 360f, 362f, 340f, 566f);
    }

    Rect Centered(float w, float h, float yOffset = 0f)
    {
        return new Rect((width - w) * 0.5f, (RefHeight - h) * 0.5f + yOffset, w, h);
    }

    static Texture2D Finish(Texture2D texture)
    {
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        texture.hideFlags = HideFlags.DontSave;
        texture.Apply();
        return texture;
    }

    static Texture2D Solid(Color color)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        return Finish(texture);
    }

    static Texture2D Rounded(Color fill, Color edge, int radius, int border, int bottom)
    {
        int size = radius * 2 + 4;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float px = x + 0.5f;
                float py = y + 0.5f;
                float dx = px < radius ? radius - px : px > size - radius ? px - (size - radius) : 0f;
                float dy = py < radius ? radius - py : py > size - radius ? py - (size - radius) : 0f;
                float inside = radius - Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(inside + 0.5f);
                Color color;
                if (inside < border || py < border + bottom) color = edge;
                else color = Color.Lerp(fill, Color.white, 0.15f * (py / size));
                color.a *= alpha;
                texture.SetPixel(x, y, color);
            }
        }
        return Finish(texture);
    }

    static bool InStar(float x, float y, float outer, float inner)
    {
        bool inside = false;
        int count = 10;
        for (int i = 0, j = count - 1; i < count; j = i++)
        {
            float ai = Mathf.PI * 0.5f + i * Mathf.PI / 5f;
            float aj = Mathf.PI * 0.5f + j * Mathf.PI / 5f;
            float ri = i % 2 == 0 ? outer : inner;
            float rj = j % 2 == 0 ? outer : inner;
            float xi = Mathf.Cos(ai) * ri;
            float yi = Mathf.Sin(ai) * ri;
            float xj = Mathf.Cos(aj) * rj;
            float yj = Mathf.Sin(aj) * rj;
            if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) inside = !inside;
        }
        return inside;
    }

    static Texture2D Star(Color fill, Color edge)
    {
        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int outerHits = 0;
                int innerHits = 0;
                for (int sy = 0; sy < 3; sy++)
                {
                    for (int sx = 0; sx < 3; sx++)
                    {
                        float fx = (x + (sx + 0.5f) / 3f) - size * 0.5f;
                        float fy = (y + (sy + 0.5f) / 3f) - size * 0.5f + 2f;
                        if (InStar(fx, fy, 31f, 14f)) outerHits++;
                        if (InStar(fx, fy, 25f, 10f)) innerHits++;
                    }
                }
                Color color = innerHits > 4 ? fill : edge;
                color.a = outerHits / 9f;
                texture.SetPixel(x, y, color);
            }
        }
        return Finish(texture);
    }

    static GUIStyle Frame(Texture2D texture, int radius)
    {
        GUIStyle style = new GUIStyle();
        style.normal.background = texture;
        style.border = new RectOffset(radius, radius, radius, radius);
        return style;
    }

    GUIStyle ButtonStyle(Color fill, Color edge)
    {
        GUIStyle style = new GUIStyle();
        style.normal.background = Rounded(fill, edge, 16, 3, 5);
        style.hover.background = Rounded(Color.Lerp(fill, Color.white, 0.2f), edge, 16, 3, 5);
        style.active.background = Rounded(Color.Lerp(fill, edge, 0.3f), edge, 16, 3, 2);
        style.border = new RectOffset(16, 16, 16, 16);
        style.padding = new RectOffset(10, 10, 4, 10);
        style.font = display;
        style.fontStyle = FontStyle.Bold;
        style.fontSize = 32;
        style.alignment = TextAnchor.MiddleCenter;
        style.richText = true;
        style.wordWrap = true;
        style.normal.textColor = Color.white;
        style.hover.textColor = Color.white;
        style.active.textColor = Color.white;
        return style;
    }

    GUIStyle Text(Font font, int size, TextAnchor anchor, Color color)
    {
        GUIStyle style = new GUIStyle();
        style.font = font;
        style.fontStyle = font == display ? FontStyle.Bold : FontStyle.Normal;
        style.fontSize = size;
        style.alignment = anchor;
        style.normal.textColor = color;
        style.richText = true;
        style.wordWrap = true;
        return style;
    }

    void BuildStyles()
    {
        display = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Arial" }, 32);
        body = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Arial" }, 28);
        if (display == null) display = GUI.skin.font;
        if (body == null) body = display;
        white = Solid(Color.white);
        coin = Rounded(new Color(1f, 0.82f, 0.25f), new Color(0.8f, 0.5f, 0.1f), 14, 3, 0);
        badge = Rounded(new Color(0.3f, 0.58f, 0.9f), new Color(0.16f, 0.35f, 0.62f), 14, 2, 0);
        starFull = Star(new Color(1f, 0.85f, 0.25f), new Color(0.75f, 0.45f, 0.1f));
        starEmpty = Star(new Color(0.82f, 0.78f, 0.7f), new Color(0.6f, 0.55f, 0.48f));
        panel = Frame(Rounded(Cream, Brown, 26, 4, 4), 26);
        chip = Frame(Rounded(Cream, Brown, 18, 3, 3), 18);
        card = ButtonStyle(Cream, Brown);
        card.hover.background = Rounded(new Color(1f, 0.99f, 0.95f), Brown, 16, 3, 5);
        cardSelected = ButtonStyle(new Color(1f, 0.86f, 0.42f), new Color(0.78f, 0.42f, 0.08f));
        greenButton = ButtonStyle(new Color(0.38f, 0.76f, 0.3f), new Color(0.2f, 0.48f, 0.15f));
        blueButton = ButtonStyle(new Color(0.3f, 0.58f, 0.9f), new Color(0.16f, 0.35f, 0.62f));
        orangeButton = ButtonStyle(new Color(1f, 0.66f, 0.2f), new Color(0.78f, 0.42f, 0.08f));
        redButton = ButtonStyle(new Color(0.92f, 0.38f, 0.33f), new Color(0.6f, 0.18f, 0.15f));
        titleText = Text(display, 110, TextAnchor.MiddleCenter, Gold);
        titleText.wordWrap = false;
        headingText = Text(display, 48, TextAnchor.MiddleCenter, TextDark);
        valueText = Text(display, 36, TextAnchor.MiddleLeft, TextDark);
        valueText.wordWrap = false;
        cardText = Text(display, 26, TextAnchor.MiddleCenter, TextDark);
        bodyText = Text(body, 30, TextAnchor.UpperLeft, TextDark);
        bodyCenter = Text(body, 32, TextAnchor.MiddleCenter, TextDark);
        smallText = Text(body, 24, TextAnchor.MiddleCenter, TextSoft);
        badgeText = Text(display, 22, TextAnchor.MiddleCenter, Color.white);
    }

    Texture2D Icon(string name)
    {
        if (!icons.TryGetValue(name, out Texture2D texture))
        {
            texture = Resources.Load<Texture2D>("Icons/" + name);
            icons[name] = texture;
        }
        return texture;
    }

    void DrawIcon(Rect rect, string name)
    {
        Texture2D texture = Icon(name);
        if (texture != null) GUI.DrawTexture(rect, texture, ScaleMode.ScaleToFit);
    }

    void OnGUI()
    {
        if (game == null) return;
        if (!stylesReady)
        {
            BuildStyles();
            stylesReady = true;
        }
        if (game.State == GameState.Menu || game.State == GameState.LevelSelect) DrawBackdrop();
        if (InLevel()) DrawSeasonGlow();
        UpdateScale();
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
        switch (game.State)
        {
            case GameState.Menu:
                DrawMenu();
                break;
            case GameState.LevelSelect:
                DrawLevelSelect();
                break;
            case GameState.Story:
                Dim();
                DrawStory();
                break;
            case GameState.Playing:
                DrawHud(true);
                if (game.ShowHelp) DrawHelp();
                break;
            case GameState.Paused:
                DrawHud(false);
                Dim();
                DrawPause();
                break;
            case GameState.Won:
                DrawHud(false);
                Dim();
                DrawWon();
                break;
            case GameState.Lost:
                DrawHud(false);
                Dim();
                DrawLost();
                break;
            case GameState.Ending:
                Dim();
                DrawEnding();
                break;
        }
        DrawToast();
    }

    bool InLevel()
    {
        GameState state = game.State;
        return game.Level != null && (state == GameState.Story || state == GameState.Playing || state == GameState.Paused || state == GameState.Won || state == GameState.Lost);
    }

    void DrawSeasonGlow()
    {
        if (seasonGlow == null) seasonGlow = new SeasonGlow();
        seasonGlow.Draw(game.Level.Style, Time.unscaledTime);
    }

    void DrawBackdrop()
    {
        if (Event.current.type != EventType.Repaint) return;
        if (backdrop == null) backdrop = new MenuBackdrop();
        backdrop.Tick(Time.unscaledTime);
        GUI.matrix = Matrix4x4.identity;
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), backdrop.Texture, ScaleMode.ScaleAndCrop);
    }

    bool Button(Rect rect, string label, GUIStyle style)
    {
        if (GUI.Button(rect, label, style))
        {
            game.PlaySound("click_001", 0.5f);
            return true;
        }
        return false;
    }

    void Fill(Rect rect, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color * previous;
        GUI.DrawTexture(rect, white);
        GUI.color = previous;
    }

    void Dim()
    {
        Fill(new Rect(0f, 0f, width, RefHeight), new Color(0.05f, 0.08f, 0.15f, 0.35f));
    }

    void Outlined(Rect rect, string text, GUIStyle style, Color outline)
    {
        int originalSize = style.fontSize;
        bool originalWrap = style.wordWrap;
        style.wordWrap = false;
        while (style.fontSize > 20 && style.CalcSize(new GUIContent(text)).x > rect.width - 40f) style.fontSize -= 4;
        DrawOutlined(rect, text, style, outline);
        style.fontSize = originalSize;
        style.wordWrap = originalWrap;
    }

    void DrawOutlined(Rect rect, string text, GUIStyle style, Color outline)
    {
        Color main = style.normal.textColor;
        style.normal.textColor = outline;
        float o = Mathf.Max(2f, style.fontSize * 0.04f);
        GUI.Label(new Rect(rect.x, rect.y + o * 2f, rect.width, rect.height), text, style);
        GUI.Label(new Rect(rect.x - o, rect.y, rect.width, rect.height), text, style);
        GUI.Label(new Rect(rect.x + o, rect.y, rect.width, rect.height), text, style);
        GUI.Label(new Rect(rect.x, rect.y - o, rect.width, rect.height), text, style);
        GUI.Label(new Rect(rect.x, rect.y + o, rect.width, rect.height), text, style);
        style.normal.textColor = main;
        GUI.Label(rect, text, style);
    }

    void DrawStars(Rect area, int filled, float size)
    {
        float gap = size * 0.15f;
        float total = size * 3f + gap * 2f;
        float x = area.x + (area.width - total) * 0.5f;
        for (int i = 0; i < 3; i++)
        {
            GUI.DrawTexture(new Rect(x + i * (size + gap), area.y, size, size), i < filled ? starFull : starEmpty);
        }
    }

    void DrawMenu()
    {
        Outlined(new Rect(0f, 110f, width, 160f), "Obrona Kryształu", titleText, Brown);
        Rect r = Centered(480f, 356f, 90f);
        GUI.Box(r, GUIContent.none, panel);
        float x = r.x + 50f;
        if (Button(new Rect(x, r.y + 40f, 380f, 80f), "Graj", greenButton)) game.StartLevel(Mathf.Clamp(game.UnlockedLevels - 1, 0, GameData.Levels.Count - 1));
        if (Button(new Rect(x, r.y + 138f, 380f, 80f), "Poziomy", blueButton)) game.ShowLevelSelect();
        if (Button(new Rect(x, r.y + 236f, 380f, 80f), "Wyjście", redButton)) game.Quit();
    }

    void DrawLevelSelect()
    {
        Outlined(new Rect(0f, 90f, width, 120f), "Wybierz poziom", Text(display, 84, TextAnchor.MiddleCenter, Gold), Brown);
        int count = GameData.Levels.Count;
        float cardWidth = 320f;
        float gap = 28f;
        float total = count * cardWidth + (count - 1) * gap;
        float fit = Mathf.Min(1f, (width - 60f) / total);
        cardWidth *= fit;
        gap *= fit;
        total *= fit;
        float x = (width - total) * 0.5f;
        float y = 250f;
        for (int i = 0; i < count; i++)
        {
            LevelDefinition level = GameData.Levels[i];
            bool unlocked = i < game.UnlockedLevels;
            Rect r = new Rect(x + i * (cardWidth + gap), y, cardWidth, 420f);
            GUI.Box(r, GUIContent.none, panel);
            Outlined(new Rect(r.x, r.y + 20f, r.width, 90f), (i + 1).ToString(), Text(display, 80, TextAnchor.MiddleCenter, unlocked ? Gold : new Color(0.75f, 0.72f, 0.66f)), Brown);
            GUI.Label(new Rect(r.x + 16f, r.y + 112f, r.width - 32f, 84f), level.Name, Text(display, 30, TextAnchor.MiddleCenter, TextDark));
            GUI.Label(new Rect(r.x + 16f, r.y + 198f, r.width - 32f, 40f), level.Tag, Text(display, 26, TextAnchor.MiddleCenter, level.Style.Label));
            DrawStars(new Rect(r.x, r.y + 250f, r.width, 50f), game.GetStars(i), 50f);
            GUI.enabled = unlocked;
            if (Button(new Rect(r.x + 30f, r.y + r.height - 100f, r.width - 60f, 72f), unlocked ? "Graj" : "Zamknięty", greenButton)) game.StartLevel(i);
            GUI.enabled = true;
        }
        if (Button(new Rect((width - 280f) * 0.5f, y + 460f, 280f, 72f), "Wróć", blueButton)) game.ShowMenu();
    }

    void DrawStory()
    {
        LevelDefinition level = game.Level;
        Rect r = Centered(820f, 400f);
        GUI.Box(r, GUIContent.none, panel);
        GUI.Label(new Rect(r.x, r.y + 24f, r.width, 40f), "Poziom " + (game.LevelIndex + 1) + "  " + level.Style.Name, Text(display, 30, TextAnchor.MiddleCenter, level.Style.Label));
        GUI.Label(new Rect(r.x, r.y + 62f, r.width, 70f), level.Name, Text(display, 56, TextAnchor.MiddleCenter, TextDark));
        GUI.Label(new Rect(r.x + 60f, r.y + 145f, r.width - 120f, 110f), level.Story, bodyCenter);
        if (Button(new Rect(r.x + (r.width - 320f) * 0.5f, r.y + r.height - 112f, 320f, 84f), "Start!", greenButton)) game.BeginLevel();
    }

    void DrawHud(bool interactive)
    {
        DrawHealthBars();
        DrawChip(new Rect(20f, 18f, 210f, 68f), null, true, game.Gold.ToString());
        DrawChip(new Rect(244f, 18f, 190f, 68f), "detail-crystal", false, game.Lives.ToString());
        DrawChip(new Rect(448f, 18f, 230f, 68f), "enemy-ufo-a", false, game.WaveIndex + "/" + game.Level.Waves.Count);
        if (!interactive) return;
        float right = width - 20f;
        right -= 76f;
        if (Button(new Rect(right, 18f, 76f, 68f), "II", blueButton)) game.Pause();
        right -= 120f;
        if (Button(new Rect(right, 18f, 108f, 68f), "x" + Mathf.RoundToInt(game.Speed), blueButton)) game.CycleSpeed();
        right -= 88f;
        if (Button(new Rect(right, 18f, 76f, 68f), "?", blueButton)) game.ShowHelp = !game.ShowHelp;
        DrawBuildBar();
        DrawWavePanel();
        if (game.SelectedTower != null) DrawTowerPanel(game.SelectedTower);
    }

    void DrawChip(Rect r, string icon, bool coinIcon, string value)
    {
        GUI.Box(r, GUIContent.none, chip);
        Rect iconRect = new Rect(r.x + 14f, r.y + 10f, 48f, 48f);
        if (coinIcon) GUI.DrawTexture(new Rect(r.x + 18f, r.y + 14f, 40f, 40f), coin);
        else DrawIcon(iconRect, icon);
        GUI.Label(new Rect(r.x + 74f, r.y, r.width - 84f, r.height), value, valueText);
    }

    void DrawCost(Rect r, int amount, GUIStyle style)
    {
        GUIContent content = new GUIContent(amount.ToString());
        float textWidth = style.CalcSize(content).x;
        float iconSize = r.height * 0.8f;
        float total = iconSize + 6f + textWidth;
        float x = r.x + (r.width - total) * 0.5f;
        GUI.DrawTexture(new Rect(x, r.y + (r.height - iconSize) * 0.5f, iconSize, iconSize), coin);
        TextAnchor anchor = style.alignment;
        style.alignment = TextAnchor.MiddleLeft;
        GUI.Label(new Rect(x + iconSize + 6f, r.y, textWidth + 4f, r.height), content, style);
        style.alignment = anchor;
    }

    void DrawBadge(Rect r, string text)
    {
        GUI.DrawTexture(r, badge);
        GUI.Label(r, text, badgeText);
    }

    void DrawBuildBar()
    {
        Rect bar = BuildBarRect();
        GUI.Box(bar, GUIContent.none, panel);
        string tooltip = null;
        Rect tooltipAnchor = new Rect();
        Vector2 mouse = Event.current.mousePosition;
        GUIStyle nameStyle = Text(display, 24, TextAnchor.MiddleLeft, TextDark);
        nameStyle.wordWrap = false;
        GUIStyle costStyle = Text(display, 26, TextAnchor.MiddleLeft, TextDark);
        GUIStyle poorStyle = Text(display, 26, TextAnchor.MiddleLeft, new Color(0.85f, 0.25f, 0.2f));
        for (int i = 0; i < BuildOrder.Length; i++)
        {
            TowerKind kind = BuildOrder[i];
            TowerStats stats = GameData.Towers[kind];
            bool selected = game.BuildKind.HasValue && game.BuildKind.Value == kind;
            bool affordable = game.Gold >= stats.Cost;
            Rect r = CardRect(i);
            if (Button(r, "", selected ? cardSelected : card)) game.SelectBuild(kind);
            Color previous = GUI.color;
            if (!affordable) GUI.color = new Color(1f, 1f, 1f, 0.45f);
            DrawIcon(new Rect(r.x + 12f, r.y + 14f, 88f, 88f), stats.Weapon);
            GUI.color = previous;
            GUI.Label(new Rect(r.x + 108f, r.y + 18f, r.width - 114f, 40f), stats.Name, nameStyle);
            GUIStyle style = affordable ? costStyle : poorStyle;
            GUI.DrawTexture(new Rect(r.x + 108f, r.y + 68f, 26f, 26f), coin);
            GUI.Label(new Rect(r.x + 140f, r.y + 60f, r.width - 146f, 40f), stats.Cost.ToString(), style);
            DrawBadge(new Rect(r.x + 6f, r.y + 6f, 30f, 30f), (i + 1).ToString());
            if (r.Contains(mouse))
            {
                tooltip = stats.Description + "  Zasięg " + stats.Range.ToString("0.0");
                tooltipAnchor = r;
            }
        }
        Rect m = CardRect(4);
        bool ready = game.MeteorReadyIn <= 0f;
        if (Button(m, "", game.MeteorArmed ? cardSelected : card)) game.ArmMeteor();
        Color before = GUI.color;
        if (!ready) GUI.color = new Color(1f, 1f, 1f, 0.35f);
        DrawIcon(new Rect(m.x + 18f, m.y + 20f, 76f, 76f), "weapon-ammo-boulder");
        GUI.color = before;
        GUI.Label(new Rect(m.x + 108f, m.y + 18f, m.width - 114f, 40f), "Meteor", nameStyle);
        GUIStyle stateStyle = Text(display, 24, TextAnchor.MiddleLeft, ready ? new Color(0.2f, 0.55f, 0.15f) : TextSoft);
        GUI.Label(new Rect(m.x + 108f, m.y + 60f, m.width - 114f, 40f), ready ? "Gotowy" : Mathf.CeilToInt(game.MeteorReadyIn) + " s", stateStyle);
        if (!ready)
        {
            float ratio = 1f - game.MeteorReadyIn / GameData.MeteorCooldown;
            Fill(new Rect(m.x + 108f, m.y + 98f, (m.width - 124f) * ratio, 6f), new Color(1f, 0.6f, 0.15f, 1f));
        }
        DrawBadge(new Rect(m.x + 6f, m.y + 6f, 30f, 30f), "R");
        if (m.Contains(mouse))
        {
            tooltip = "Kliknij na mapę. Meteor rani wszystkich w pobliżu.";
            tooltipAnchor = m;
        }
        if (tooltip != null)
        {
            GUIStyle tipStyle = Text(body, 24, TextAnchor.MiddleCenter, TextDark);
            float w = Mathf.Min(620f, tipStyle.CalcSize(new GUIContent(tooltip)).x + 48f);
            Rect t = new Rect(bar.xMax + 12f, tooltipAnchor.y + (tooltipAnchor.height - 56f) * 0.5f, w, 56f);
            GUI.Box(t, GUIContent.none, chip);
            GUI.Label(t, tooltip, tipStyle);
        }
    }

    void DrawWavePanel()
    {
        Rect r = WavePanelRect();
        GUI.Box(r, GUIContent.none, panel);
        if (!game.HasNextWave)
        {
            GUI.Label(new Rect(r.x, r.y + 20f, r.width, 50f), "Ostatnia fala!", Text(display, 34, TextAnchor.MiddleCenter, TextDark));
            GUI.Label(new Rect(r.x + 20f, r.y + 80f, r.width - 40f, 120f), "Pokonaj wszystkich wrogów.", bodyCenter);
            return;
        }
        int nextNumber = game.WaveIndex + 1;
        bool bossWave = WaveGenerator.IsBossWave(nextNumber);
        string title = bossWave ? "Fala " + nextNumber + "  BOSS!" : "Fala " + nextNumber;
        GUI.Label(new Rect(r.x, r.y + 12f, r.width, 40f), title, Text(display, 30, TextAnchor.MiddleCenter, bossWave ? new Color(0.8f, 0.2f, 0.25f) : TextDark));
        Dictionary<EnemyKind, int> counts = new Dictionary<EnemyKind, int>();
        List<EnemyKind> order = new List<EnemyKind>();
        foreach (SpawnGroup group in game.Level.Waves[game.WaveIndex].Groups)
        {
            if (!counts.ContainsKey(group.Kind))
            {
                counts[group.Kind] = 0;
                order.Add(group.Kind);
            }
            counts[group.Kind] += group.Count;
        }
        float slot = Mathf.Min(78f, (r.width - 30f) / Mathf.Max(1, order.Count));
        float x = r.x + (r.width - slot * order.Count) * 0.5f;
        GUIStyle countStyle = Text(display, 22, TextAnchor.MiddleCenter, TextDark);
        for (int i = 0; i < order.Count; i++)
        {
            EnemyStats stats = GameData.Enemies[order[i]];
            Rect iconRect = new Rect(x + i * slot + (slot - 52f) * 0.5f, r.y + 56f, 52f, 52f);
            GUI.color = Game.WaveTint(nextNumber);
            DrawIcon(iconRect, stats.Model);
            GUI.color = Color.white;
            GUI.Label(new Rect(x + i * slot, r.y + 108f, slot, 26f), "x" + counts[order[i]], countStyle);
            if (iconRect.Contains(Event.current.mousePosition))
            {
                Rect tip = new Rect(r.x, r.yMax + 8f, r.width, 52f);
                GUI.Box(tip, GUIContent.none, chip);
                GUI.Label(tip, stats.Name, Text(body, 24, TextAnchor.MiddleCenter, TextDark));
            }
        }
        Rect buttonRect = new Rect(r.x + 24f, r.y + r.height - 92f, r.width - 48f, 72f);
        if (game.WaveRunning)
        {
            if (Button(buttonRect, "Wezwij +" + game.EarlyWaveBonus, orangeButton)) game.StartNextWave();
        }
        else
        {
            if (Button(buttonRect, "Start fali", greenButton)) game.StartNextWave();
        }
    }

    void DrawTowerPanel(Tower tower)
    {
        Rect r = TowerPanelRect();
        GUI.Box(r, GUIContent.none, panel);
        DrawIcon(new Rect(r.x + 18f, r.y + 14f, 76f, 76f), tower.Stats.Weapon);
        GUI.Label(new Rect(r.x + 104f, r.y + 14f, r.width - 116f, 76f), tower.Stats.Name, Text(display, 40, TextAnchor.MiddleLeft, TextDark));
        string hint = "Wybierz 2 z 3 ulepszeń  (" + tower.UsedPaths + "/" + GameData.MaxSkillPaths + ")";
        GUI.Label(new Rect(r.x, r.y + 90f, r.width, 30f), hint, smallText);
        DrawSkillRow(tower, TowerSkill.Speed, "Szybkość", (1f / tower.Interval).ToString("0.0") + "/s", "Z", r.y + 124f);
        DrawSkillRow(tower, TowerSkill.Range, "Zasięg", tower.Range.ToString("0.0"), "C", r.y + 236f);
        DrawSkillRow(tower, TowerSkill.Damage, "Obrażenia", tower.Damage.ToString("0"), "V", r.y + 348f);
        if (Button(new Rect(r.x + 24f, r.yMax - 82f, r.width - 48f, 62f), "Sprzedaj  +" + tower.SellValue, redButton)) game.SellSelected();
    }

    void DrawSkillRow(Tower tower, TowerSkill skill, string label, string value, string key, float y)
    {
        Rect panelRect = TowerPanelRect();
        Rect row = new Rect(panelRect.x + 14f, y, panelRect.width - 28f, 104f);
        GUI.Box(row, GUIContent.none, chip);
        bool locked = tower.IsLocked(skill);
        Color labelColor = locked ? new Color(0.65f, 0.6f, 0.55f) : TextDark;
        GUI.Label(new Rect(row.x + 16f, row.y + 8f, 180f, 40f), label, Text(display, 26, TextAnchor.MiddleLeft, labelColor));
        GUI.Label(new Rect(row.x + 16f, row.y + 54f, 80f, 40f), value, Text(body, 24, TextAnchor.MiddleLeft, labelColor));
        int level = tower.SkillLevel(skill);
        for (int i = 0; i < GameData.MaxSkillLevel; i++)
        {
            GUI.DrawTexture(new Rect(row.x + 96f + i * 30f, row.y + 60f, 28f, 28f), i < level ? starFull : starEmpty);
        }
        Rect buttonRect = new Rect(row.xMax - 124f, row.y + 20f, 110f, 64f);
        if (tower.IsMaxed(skill))
        {
            GUI.Label(buttonRect, "MAX", Text(display, 30, TextAnchor.MiddleCenter, new Color(0.2f, 0.55f, 0.15f)));
            return;
        }
        if (locked)
        {
            GUI.Label(buttonRect, "Blokada", Text(display, 22, TextAnchor.MiddleCenter, new Color(0.65f, 0.6f, 0.55f)));
            return;
        }
        int cost = tower.UpgradeCost(skill);
        GUIStyle style = game.Gold >= cost ? greenButton : blueButton;
        if (Button(buttonRect, "+" + cost, style)) game.UpgradeSelected(skill);
        DrawBadge(new Rect(buttonRect.x - 10f, buttonRect.y - 10f, 28f, 28f), key);
    }

    void DrawHealthBars()
    {
        Camera cam = game.Rig != null ? game.Rig.Cam : null;
        if (cam == null) return;
        foreach (Enemy enemy in game.Enemies)
        {
            if (enemy == null || !enemy.Alive) continue;
            bool boss = enemy.Stats.Boss;
            if (!boss && enemy.Health >= enemy.MaxHealth) continue;
            Vector3 screen = cam.WorldToScreenPoint(enemy.transform.position + Vector3.up * enemy.BarHeight);
            if (screen.z < 0f) continue;
            float barWidth = boss ? 130f : 50f;
            float barHeight = boss ? 12f : 8f;
            float x = screen.x / scale - barWidth * 0.5f;
            float y = (Screen.height - screen.y) / scale;
            float ratio = Mathf.Clamp01(enemy.Health / enemy.MaxHealth);
            Fill(new Rect(x - 3f, y - 3f, barWidth + 6f, barHeight + 6f), new Color(0.2f, 0.12f, 0.08f, 0.85f));
            Fill(new Rect(x, y, barWidth * ratio, barHeight), Color.Lerp(new Color(0.95f, 0.3f, 0.25f), new Color(0.4f, 0.9f, 0.3f), ratio));
        }
    }

    void DrawHelp()
    {
        Dim();
        Rect r = Centered(720f, 690f);
        GUI.Box(r, GUIContent.none, panel);
        GUI.Label(new Rect(r.x, r.y + 20f, r.width, 60f), "Jak grać", headingText);
        string[] keys = { "1 2 3 4", "Lewy klik", "Prawy klik", "Shift", "Z  C  V", "R", "Spacja", "WASD", "Q  E", "Kółko", "Kryształy" };
        string[] actions = { "wybór wieży", "buduj lub wybierz", "anuluj", "buduj kilka wież", "ulepsz wieżę", "meteor", "następna fala", "ruch kamery", "obrót kamery", "przybliżenie", "kliknij po złoto" };
        GUIStyle keyStyle = Text(display, 28, TextAnchor.MiddleRight, new Color(0.85f, 0.5f, 0.1f));
        GUIStyle actionStyle = Text(body, 28, TextAnchor.MiddleLeft, TextDark);
        for (int i = 0; i < keys.Length; i++)
        {
            float y = r.y + 96f + i * 42f;
            GUI.Label(new Rect(r.x + 40f, y, 250f, 40f), keys[i], keyStyle);
            GUI.Label(new Rect(r.x + 320f, y, 380f, 40f), actions[i], actionStyle);
        }
        if (Button(new Rect(r.x + (r.width - 240f) * 0.5f, r.y + r.height - 96f, 240f, 70f), "OK", greenButton)) game.ShowHelp = false;
    }

    void DrawPause()
    {
        Rect r = Centered(480f, 440f);
        GUI.Box(r, GUIContent.none, panel);
        GUI.Label(new Rect(r.x, r.y + 24f, r.width, 64f), "Pauza", headingText);
        float x = r.x + 50f;
        if (Button(new Rect(x, r.y + 110f, 380f, 76f), "Wznów", greenButton)) game.Resume();
        if (Button(new Rect(x, r.y + 202f, 380f, 76f), "Od nowa", orangeButton)) game.RestartLevel();
        if (Button(new Rect(x, r.y + 294f, 380f, 76f), "Menu", blueButton)) game.ShowMenu();
    }

    void DrawWon()
    {
        Rect r = Centered(540f, 480f);
        GUI.Box(r, GUIContent.none, panel);
        Outlined(new Rect(r.x, r.y + 20f, r.width, 100f), "Zwycięstwo!", Text(display, 80, TextAnchor.MiddleCenter, Gold), Brown);
        DrawStars(new Rect(r.x, r.y + 130f, r.width, 90f), game.LastStars, 90f);
        bool last = game.LevelIndex + 1 >= GameData.Levels.Count;
        if (Button(new Rect(r.x + 80f, r.y + 260f, 380f, 80f), last ? "Zakończenie" : "Dalej", greenButton)) game.NextLevel();
        if (Button(new Rect(r.x + 80f, r.y + 360f, 380f, 80f), "Menu", blueButton)) game.ShowMenu();
    }

    void DrawLost()
    {
        Rect r = Centered(540f, 440f);
        GUI.Box(r, GUIContent.none, panel);
        Outlined(new Rect(r.x, r.y + 20f, r.width, 100f), "Porażka", Text(display, 80, TextAnchor.MiddleCenter, new Color(0.95f, 0.4f, 0.35f)), Brown);
        GUI.Label(new Rect(r.x, r.y + 130f, r.width, 50f), "Obcy zabrali Kryształ.", bodyCenter);
        if (Button(new Rect(r.x + 80f, r.y + 220f, 380f, 80f), "Jeszcze raz", greenButton)) game.RestartLevel();
        if (Button(new Rect(r.x + 80f, r.y + 320f, 380f, 80f), "Menu", blueButton)) game.ShowMenu();
    }

    void DrawEnding()
    {
        Outlined(new Rect(0f, 150f, width, 140f), "Kraina ocalona!", titleText, Brown);
        Rect r = Centered(760f, 300f, 80f);
        GUI.Box(r, GUIContent.none, panel);
        GUI.Label(new Rect(r.x + 50f, r.y + 30f, r.width - 100f, 130f), GameData.EndingText, bodyCenter);
        if (Button(new Rect(r.x + (r.width - 300f) * 0.5f, r.y + r.height - 108f, 300f, 80f), "Menu", greenButton)) game.ShowMenu();
    }

    void DrawToast()
    {
        if (string.IsNullOrEmpty(toast) || Time.unscaledTime > toastUntil) return;
        GUIStyle style = Text(display, 32, TextAnchor.MiddleCenter, TextDark);
        float w = style.CalcSize(new GUIContent(toast)).x + 60f;
        Rect r = new Rect((width - w) * 0.5f, 110f, w, 64f);
        GUI.Box(r, GUIContent.none, chip);
        GUI.Label(r, toast, style);
    }
}
