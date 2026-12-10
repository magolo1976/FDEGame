using Godot;
using System;

public partial class CrashScene : Control
{
    [Signal] public delegate void ObjectSelectedEventHandler(string objectId);

    private readonly (string Id, Vector2 Position, float Radius)[] _hotspots =
    {
        ("ship", new Vector2(0.28f, 0.62f), 0.13f),
        ("terminal", new Vector2(0.53f, 0.79f), 0.075f),
        ("stone", new Vector2(0.75f, 0.73f), 0.075f),
        ("tree", new Vector2(0.88f, 0.43f), 0.10f)
    };
    private string _hover = "";

    public override void _GuiInput(InputEvent e)
    {
        if (e is InputEventMouseMotion motion)
        {
            _hover = Hit(motion.Position);
            MouseDefaultCursorShape = _hover.Length > 0 ? CursorShape.PointingHand : CursorShape.Arrow;
            QueueRedraw();
        }
        if (e is InputEventMouseButton click && click.Pressed && click.ButtonIndex == MouseButton.Left)
        {
            var id = Hit(click.Position);
            if (id.Length > 0) EmitSignal(SignalName.ObjectSelected, id);
        }
    }

    private string Hit(Vector2 pos)
    {
        var normalized = new Vector2(pos.X / Math.Max(Size.X, 1), pos.Y / Math.Max(Size.Y, 1));
        foreach (var h in _hotspots)
            if (normalized.DistanceTo(h.Position) < h.Radius) return h.Id;
        return "";
    }

    public override void _Draw()
    {
        var s = Size;
        DrawRect(new Rect2(Vector2.Zero, s), new Color("#172a39"));
        DrawRect(new Rect2(0, s.Y * 0.64f, s.X, s.Y * 0.36f), new Color("#344b43"));
        DrawCircle(new Vector2(s.X * 0.80f, s.Y * 0.19f), s.Y * 0.09f, new Color("#e8bf7b"));
        DrawLine(new Vector2(0, s.Y * 0.64f), new Vector2(s.X, s.Y * 0.64f), new Color("#678477"), 3);

        // Silueta de la nave, terminal y artefacto; arte temporal vectorial.
        DrawColoredPolygon(new Vector2[] {
            new(s.X * 0.10f, s.Y * 0.66f), new(s.X * 0.26f, s.Y * 0.39f),
            new(s.X * 0.41f, s.Y * 0.64f), new(s.X * 0.32f, s.Y * 0.75f)
        }, new Color("#8599a5"));
        DrawLine(new Vector2(s.X * 0.22f, s.Y * 0.45f), new Vector2(s.X * 0.36f, s.Y * 0.66f), new Color("#e9a364"), 6);
        DrawRect(new Rect2(s.X * 0.49f, s.Y * 0.72f, s.X * 0.085f, s.Y * 0.10f), new Color("#b5c5ce"));
        DrawRect(new Rect2(s.X * 0.50f, s.Y * 0.735f, s.X * 0.065f, s.Y * 0.055f), new Color("#48b9b2"));
        DrawColoredPolygon(new Vector2[] {
            new(s.X * 0.72f, s.Y * 0.80f), new(s.X * 0.73f, s.Y * 0.68f),
            new(s.X * 0.78f, s.Y * 0.65f), new(s.X * 0.80f, s.Y * 0.79f)
        }, new Color("#4c3f64"));
        DrawCircle(new Vector2(s.X * 0.76f, s.Y * 0.72f), s.Y * 0.022f, new Color("#6fe4d2"));
        DrawLine(new Vector2(s.X * 0.88f, s.Y * 0.63f), new Vector2(s.X * 0.88f, s.Y * 0.18f), new Color("#675544"), 13);
        DrawCircle(new Vector2(s.X * 0.88f, s.Y * 0.24f), s.Y * 0.14f, new Color("#35594b"));

        foreach (var h in _hotspots)
        {
            var p = new Vector2(h.Position.X * s.X, h.Position.Y * s.Y);
            DrawArc(p, 14, 0, Mathf.Tau, 28, h.Id == _hover ? new Color("#f7d58b") : new Color("#9fe4d7"), 2);
            if (h.Id == _hover)
                DrawString(ThemeDB.FallbackFont, p + new Vector2(20, -14), h.Id, HorizontalAlignment.Left, -1, 16, Colors.White);
        }
    }
}
