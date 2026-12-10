#nullable enable
using Godot;
using System;

public partial class CrashScene : Control
{
    [Signal] public delegate void ObjectSelectedEventHandler(string objectId);
    private static readonly (string Id, Vector2 Position, float Radius)[] CrashPoints =
    {
        ("ship", new(.27f,.55f), .095f), ("terminal", new(.49f,.77f), .069f),
        ("stone", new(.75f,.68f), .095f), ("tree", new(.87f,.39f), .08f)
    };
    private static readonly (string Id, Vector2 Position, float Radius)[] EchoPoints =
    {
        ("ship", new(.27f,.55f), .095f), ("terminal", new(.49f,.77f), .069f),
        ("stone", new(.75f,.68f), .095f)
    };
    private readonly Texture2D?[] _textures = new Texture2D?[7];
    private int _day = 1;
    private double _clock;
    private string _hover = "";
    private bool _tagOpen = true;
    public string[] HotspotNames { get; set; } = Array.Empty<string>();
    public int WorldState { get; set; }
    public bool ActiveHotspots
    {
        get => _tagOpen;
        set { _tagOpen = value; MouseFilter = value ? MouseFilterEnum.Stop : MouseFilterEnum.Ignore; QueueRedraw(); }
    }
    public int Day
    {
        get => _day;
        set { _day = Math.Clamp(value, 1, 7); _hover = ""; QueueRedraw(); }
    }

    private (string Id, Vector2 Position, float Radius)[] Points => Day == 1 ? CrashPoints : EchoPoints;

    public override void _Ready()
    {
        for (int i = 0; i < _textures.Length; i++)
        {
            string path = $"res://art/day{i + 1:00}.svg";
            if (ResourceLoader.Exists(path)) _textures[i] = GD.Load<Texture2D>(path);
        }
        MouseExited += () => { _hover = ""; QueueRedraw(); };
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree()) return;
        _clock += delta;
        QueueRedraw();
    }

    public override void _GuiInput(InputEvent e)
    {
        if (!ActiveHotspots) return;
        if (e is InputEventMouseMotion motion)
        {
            _hover = Hit(motion.Position);
            MouseDefaultCursorShape = _hover.Length > 0 ? CursorShape.PointingHand : CursorShape.Arrow;
        }
        if (e is InputEventMouseButton click && click.Pressed && click.ButtonIndex == MouseButton.Left)
        {
            var id = Hit(click.Position);
            if (id.Length > 0) { EmitSignal(SignalName.ObjectSelected, id); AcceptEvent(); }
        }
        if (e is InputEventScreenTouch touch && touch.Pressed)
        {
            var id = Hit(touch.Position);
            if (id.Length > 0) { EmitSignal(SignalName.ObjectSelected, id); AcceptEvent(); }
        }
    }

    private string Hit(Vector2 pos)
    {
        var normalized = pos / new Vector2(Math.Max(Size.X, 1), Math.Max(Size.Y, 1));
        foreach (var h in Points) if (normalized.DistanceTo(h.Position) < h.Radius) return h.Id;
        return "";
    }

    public override void _Draw()
    {
        var bounds = new Rect2(Vector2.Zero, Size);
        var texture = _textures[Day - 1];
        if (texture != null) DrawTextureRect(texture, bounds, false);
        else DrawRect(bounds, new Color("#172a39"));
        DrawRect(new Rect2(1, 1, Math.Max(0, Size.X - 2), Math.Max(0, Size.Y - 2)), new Color("#527b78"), false, 2);
        DrawRect(new Rect2(18, 18, 202, 36), new Color("#081a22d8"));
        DrawString(ThemeDB.FallbackFont, new Vector2(30, 42), $"ZONA {Day:00}  ·  ESCÁNER ECO", HorizontalAlignment.Left, -1, 15, new Color("#d0eee4"));
        if (WorldState > 0) DrawRelay();
        if (!ActiveHotspots) return;
        foreach (var h in Points)
        {
            Vector2 point = Size * h.Position;
            bool primary = h.Id == "stone";
            bool over = h.Id == _hover;
            float radius = primary ? 21 : 12;
            Color color = over ? new Color("#f9d49a") : primary ? new Color("#97f4d0") : new Color("#d2ebde9b");
            DrawCircle(point, radius, new Color("#09252b68"));
            DrawArc(point, radius, 0, Mathf.Tau, 48, color, over ? 3 : 2, true);
            if (primary)
            {
                float phase = (float)(_clock % 2.4) / 2.4f;
                DrawArc(point, radius + phase * 14, 0, Mathf.Tau, 48, new Color(color, (1 - phase) * .63f), 1.5f, true);
                DrawCircle(point, 4, color);
            }
            if (!over) continue;
            string label = h.Id switch
            {
                "stone" => HotspotNames.Length > 2 ? HotspotNames[2] : "Artefacto",
                "ship" => HotspotNames.Length > 0 ? HotspotNames[0] : "Restos",
                "terminal" => HotspotNames.Length > 1 ? HotspotNames[1] : "Señal",
                _ => "Árbol caído"
            };
            var box = new Rect2(point + new Vector2(-117, -55), new Vector2(234, 29));
            DrawRect(box, new Color("#091c23ea"));
            DrawString(ThemeDB.FallbackFont, box.Position + new Vector2(0, 20), label, HorizontalAlignment.Center, 234, 15, color);
        }
    }
    private void DrawRelay()
    {
        var to = Size * new Vector2(.75f, .68f);
        var from = Size * new Vector2(.49f, .77f);
        var tint = WorldState == 3 ? new Color("#ffd782") : new Color("#96fbe0");
        var age = (float)(_clock % 1.8) / 1.8f;
        if (WorldState >= 2)
        {
            for (int i = 3; i >= 0; i--)
            {
                var shade = new Color(tint, .045f + (3 - i) * .026f);
                DrawCircle(to, 22 + i * 18, shade);
            }
            DrawLine(from, to, new Color(tint, .23f), 3, true);
            DrawCircle(from.Lerp(to, age), 5, tint);
            DrawArc(to, 26 + age * 26, 0, Mathf.Tau, 60, new Color(tint, 1 - age), 2, true);
        }
        else DrawArc(from, 25 + age * 12, 0, Mathf.Tau, 48, new Color(tint, 1 - age), 2, true);
        if (WorldState == 3)
        {
            var box = new Rect2(18, 61, 260, 34);
            DrawRect(box, new Color("#0c1f24ee"));
            DrawString(ThemeDB.FallbackFont, box.Position + new Vector2(10, 23), "✓  SUBSISTEMA RECUPERADO",
                HorizontalAlignment.Left, -1, 15, tint);
        }
    }
}
