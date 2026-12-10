using Godot;
using System;
using System.Collections.Generic;

public partial class Main : Control
{
    private enum Stage { Explore, Lesson, Practice, Complete, Clue }
    private Stage _stage = Stage.Explore;
    private Label _status = null!;
    private RichTextLabel _story = null!;
    private Button _artifact = null!;
    private Button _lesson = null!;
    private Button _practice = null!;
    private Button _finish = null!;
    private LineEdit _answer = null!;
    private CrashScene _scene = null!;
    private readonly HashSet<string> _inspected = new();
    private const string SavePath = "user://fdegame_prototype.cfg";

    public override void _Ready()
    {
        var root = new VBoxContainer();
        root.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        root.AddThemeConstantOverride("separation", 10);
        AddChild(root);

        var header = new HBoxContainer();
        root.AddChild(header);
        var heading = new Label { Text = "FDE GAME  /  EL DESPERTAR" };
        heading.AddThemeFontSizeOverride("font_size", 25);
        heading.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        header.AddChild(heading);
        var reset = new Button { Text = "Reiniciar demo" };
        reset.Pressed += ResetDemo;
        header.AddChild(reset);

        _status = new Label();
        root.AddChild(_status);

        _scene = new CrashScene { CustomMinimumSize = new Vector2(0, 330), SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        _scene.ObjectSelected += InspectObject;
        root.AddChild(_scene);

        _story = new RichTextLabel { CustomMinimumSize = new Vector2(0, 120), BbcodeEnabled = true, ScrollActive = true };
        root.AddChild(_story);

        _artifact = new Button { Text = "Extraer memoria de la piedra" };
        _artifact.Pressed += () => { _stage = Stage.Lesson; Save(); Render(); };
        root.AddChild(_artifact);

        _lesson = new Button { Text = "Continuar al ejercicio de demostración" };
        _lesson.Pressed += () => { _stage = Stage.Practice; Save(); Render(); };
        root.AddChild(_lesson);

        _answer = new LineEdit { PlaceholderText = "Comando para consultar la versión de Python" };
        root.AddChild(_answer);

        _practice = new Button { Text = "Comprobar respuesta" };
        _practice.Pressed += OnPractice;
        root.AddChild(_practice);

        _finish = new Button { Text = "Revelar pista siguiente (solo demo)" };
        _finish.Pressed += () => { _stage = Stage.Clue; Save(); Render(); };
        root.AddChild(_finish);

        Load();
        Render();
    }

    private void InspectObject(string id)
    {
        _inspected.Add(id);
        if (id == "stone" && _stage == Stage.Explore)
        {
            _story.Text = "[b]Piedra vitrificada[/b]\nUn patrón imposible recorre su superficie. ECO: «Puedo extraer el fragmento 001. Contiene únicamente su propia lección y referencias a los fragmentos adyacentes».";
        }
        else
        {
            _story.Text = id switch
            {
                "ship" => "[b]Fuselaje[/b]\nEl casco conserva restos de sistemas de navegación. ECO: «Sin un diagnóstico no sabremos qué puede recuperarse».",
                "terminal" => "[b]Terminal portátil[/b]\nLa pantalla parpadea. Conserva un intérprete y un entorno de laboratorio, pero su configuración está dañada.",
                "tree" => "[b]Árbol caído[/b]\nSus raíces apuntan hacia el norte. Por ahora no sabes qué significan.",
                "stone" => "[b]Piedra vitrificada[/b]\nEl fragmento ya ha sido leído. Su siguiente pista sigue bloqueada hasta superar la misión.",
                _ => "No hay nada más que examinar."
            };
        }
        Save();
        RenderButtons();
    }

    private void OnPractice()
    {
        var a = _answer.Text.Trim().ToLowerInvariant();
        if (a == "python --version" || a == "python3 --version" || a == "py --version")
        {
            _stage = Stage.Complete;
            Save();
            Render();
        }
        else
        {
            _status.Text = "Prueba de interfaz: respuesta incorrecta. Pista: prueba la opción --version.";
        }
    }

    private void Render()
    {
        _scene.QueueRedraw();
        _status.Text = _stage switch
        {
            Stage.Explore => "Prólogo · Explora los objetos del escenario",
            Stage.Lesson => "Fragmento 001 · Diagnóstico de C#, SQL y Python (muestra)",
            Stage.Practice => "Laboratorio · Pregunta de interfaz (no evaluación real)",
            Stage.Complete => "Pregunta acertada · El dominio completo NO está certificado",
            _ => "Pista de demostración desbloqueada · Misión 002 pendiente"
        };
        _story.Text = _stage switch
        {
            Stage.Explore => "[b]La Tierra. Una época imposible.[/b]\nLa nave ha caído. ECO: «No recuerdo el camino de vuelta. Inspecciona los restos y busca la piedra negra».",
            Stage.Lesson => "[b]Lección de muestra[/b]\nC# y .NET permiten crear servicios y aplicaciones. SQL permite consultar datos. Python permite ejecutar programas y experimentos.\n\nEjemplos: dotnet --info, python --version y diagnóstico de disponibilidad de un cliente SQL.\n\n[b]Esta muestra no sustituye la lección completa del roadmap.[/b]",
            Stage.Practice => "Escribe un comando válido para consultar la versión de Python. La versión completa requerirá ejecutar comandos, diagnosticar C#, SQL y Python y justificar resultados.",
            Stage.Complete => "Has contestado una pregunta de demostración. En el producto final no se desbloqueará la siguiente pista sin acreditar el dominio del módulo completo.",
            _ => "[b]Pista al siguiente artefacto[/b]\nSigue las raíces del árbol caído junto al cráter. Allí aguarda el fragmento 002. El contenido de ese fragmento permanece oculto."
        };
        RenderButtons();
    }

    private void RenderButtons()
    {
        _artifact.Visible = _stage == Stage.Explore && _inspected.Contains("stone");
        _lesson.Visible = _stage == Stage.Lesson;
        _answer.Visible = _stage == Stage.Practice;
        _practice.Visible = _stage == Stage.Practice;
        _finish.Visible = _stage == Stage.Complete;
    }

    private void Save()
    {
        var cfg = new ConfigFile();
        cfg.SetValue("progress", "stage", (int)_stage);
        cfg.SetValue("progress", "inspected", new Godot.Collections.Array<string>(_inspected));
        cfg.Save(SavePath);
    }

    private void Load()
    {
        var cfg = new ConfigFile();
        if (cfg.Load(SavePath) != Error.Ok) return;
        var stage = (int)cfg.GetValue("progress", "stage", 0);
        _stage = (Stage)Math.Clamp(stage, 0, (int)Stage.Clue);
        var objects = cfg.GetValue("progress", "inspected", new Godot.Collections.Array<string>()).AsGodotArray<string>();
        foreach (var obj in objects) _inspected.Add(obj);
    }

    private void ResetDemo()
    {
        _stage = Stage.Explore;
        _inspected.Clear();
        _answer.Text = "";
        Save();
        Render();
    }
}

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
