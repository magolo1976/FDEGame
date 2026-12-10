#nullable enable
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Main : Control
{
    private enum Stage { Explore, Lesson, Practice, Complete, Clue, Final }
    private const string SavePath = "user://fdegame_week_01.cfg";
    private string Evidence => $"user://pilot-runs/{_runId}/evidence/day-01.md";
    private readonly HashSet<string> _inspected = new();
    private readonly OptionButton[] _choices = new OptionButton[3];
    private readonly Label[] _results = new Label[3];
    private Diagnostics.Result[]? _readings;
    private Stage _stage;
    private bool _busy;
    private bool _exiting;
    private CrashScene _scene = null!;
    private Label _status = null!, _feedback = null!;
    private RichTextLabel _story = null!;
    private Button _reset = null!, _artifact = null!, _lesson = null!, _probe = null!, _assess = null!, _finish = null!;
    private ScrollContainer _lab = null!;
    private TextEdit _notes = null!;

    public override void _Ready()
    {
        AddBackdrop();
        Theme = BuildTheme();
        var margin = new MarginContainer();
        margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        foreach (var side in new[] {"left", "right", "top", "bottom"}) margin.AddThemeConstantOverride("margin_" + side, 22);
        AddChild(margin);
        var page = new VBoxContainer { Name = "Page" };
        page.AddThemeConstantOverride("separation", 10);
        margin.AddChild(page);
        var header = new HBoxContainer();
        page.AddChild(header);
        var heading = new Label { Text = "FDE GAME  /  EL DESPERTAR", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        heading.AddThemeFontSizeOverride("font_size", 24);
        heading.AddThemeColorOverride("font_color", new Color("#edf7f0"));
        BuildWeekHeader(header);
        header.AddChild(heading);
        _reset = ButtonAt(header, "Reset", "Reiniciar piloto", ResetPilot);
        _status = new Label { Name = "Status" };
        page.AddChild(_status);

        _scene = new CrashScene { Name = "Crash", CustomMinimumSize = new Vector2(0, 330), SizeFlagsVertical = SizeFlags.ExpandFill };
        _scene.ObjectSelected += InspectObject;
        page.AddChild(_scene);
        _story = new RichTextLabel { Name = "Story", CustomMinimumSize = new Vector2(0, 108), BbcodeEnabled = true, ScrollActive = true };
        page.AddChild(_story);
        _artifact = ButtonAt(page, "Artifact", "Extraer memoria de la piedra", () => Advance(Stage.Lesson));
        _lesson = ButtonAt(page, "Lesson", "Abrir el laboratorio", () => Advance(Stage.Practice));

        _lab = new ScrollContainer { Name = "Lab", SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        page.AddChild(_lab);
        var panel = new VBoxContainer { Name = "Checks", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        panel.AddThemeConstantOverride("separation", 8);
        _lab.AddChild(panel);
        _probe = ButtonAt(panel, "Probe", "Ejecutar comprobaciones locales de solo lectura", RunProbes);
        for (int i = 0; i < _choices.Length; i++)
        {
            _results[i] = new Label { Name = $"Result{i}", AutowrapMode = TextServer.AutowrapMode.WordSmart };
            panel.AddChild(_results[i]);
            _choices[i] = new OptionButton { Name = $"Choice{i}" };
            _choices[i].AddItem("Clasifica el resultado…", 0);
            _choices[i].AddItem("Operativo para esta prueba", (int)Diagnostics.State.Ready);
            _choices[i].AddItem("No encontrado en PATH (no sé si está instalado)", (int)Diagnostics.State.NotFound);
            _choices[i].AddItem("El ejecutable responde, pero falta un componente", (int)Diagnostics.State.Incomplete);
            _choices[i].AddItem("El ejecutable existe, pero la comprobación falló", (int)Diagnostics.State.Failed);
            panel.AddChild(_choices[i]);
        }
        _notes = new TextEdit { Name = "Notes", PlaceholderText = "Con tus palabras: ¿qué funciona, qué falta o qué no puedes concluir todavía? ¿Cuál sería tu siguiente acción?",
            CustomMinimumSize = new Vector2(0, 88), WrapMode = TextEdit.LineWrappingMode.Boundary };
        panel.AddChild(_notes);
        _assess = ButtonAt(panel, "Assess", "Comprobar conclusiones y guardar la bitácora", Assess);
        _feedback = new Label { Name = "Feedback", AutowrapMode = TextServer.AutowrapMode.WordSmart };
        page.AddChild(_feedback);
        _finish = ButtonAt(page, "Finish", "Revelar la pista del artefacto 002", () => Advance(Stage.Clue));
        BuildWeek(page);
        LoadProgress();
        Render();
    }

    private static Button ButtonAt(Node parent, string name, string text, Action onClick)
    {
        var button = new Button { Name = name, Text = text };
        button.Pressed += onClick;
        parent.AddChild(button);
        return button;
    }

    private void Advance(Stage stage)
    {
        bool valid = (_stage, stage) switch
        {
            (Stage.Explore, Stage.Lesson) => _inspected.Contains("stone"),
            (Stage.Lesson, Stage.Practice) => true,
            (Stage.Complete, Stage.Clue) => FileAccess.FileExists(Evidence),
            _ => false
        };
        if (!valid) return;
        _stage = stage;
        if (stage != Stage.Lesson) _voice.Stop();
        _feedback.Text = "";
        SaveProgress();
        Render();
    }

    private void InspectObject(string id)
    {
        if (_stage != Stage.Explore) return;
        if (_day > 1)
        {
            if (id == "stone") OpenWeekFragment();
            else _feedback.Text = "ECO: la señal más fuerte viene del objeto marcado con un anillo.";
            return;
        }
        _inspected.Add(id);
        _story.Text = id switch
        {
            "stone" => "[b]Piedra vitrificada[/b]\nECO: «Aquí está el fragmento 001. Antes de reparar el terminal, vamos a medir qué funciona».",
            "ship" => "[b]Fuselaje[/b]\nECO: «No cambies nada todavía. Un diagnóstico nos dirá qué podemos recuperar».",
            "terminal" => "[b]Terminal portátil[/b]\nTres subsistemas figuran en el registro: servicios, datos y automatización.",
            "tree" => "[b]Árbol caído[/b]\nSus raíces apuntan hacia el norte. Todavía no sabes adónde conducen.",
            _ => "No hay nada más que examinar."
        };
        _artifact.Visible = _inspected.Contains("stone");
        SaveProgress();
    }

    private async void RunProbes()
    {
        if (_stage != Stage.Practice || _busy) return;
        _busy = true;
        _readings = null;
        _feedback.Text = "ECO: comprobando el equipo. No se instalará nada ni se abrirá ninguna conexión externa.";
        Render();
        Diagnostics.Result[]? readings = null;
        try { readings = await Diagnostics.RunAsync(); }
        catch (Exception ex) { GD.PushWarning("Diagnóstico local interrumpido: " + ex.GetType().Name); }
        if (_exiting) return;
        _readings = readings;
        for (int i = 0; i < _choices.Length; i++) _choices[i].Select(0);
        _busy = false;
        _feedback.Text = readings is null ? "No se pudo completar la comprobación. Puedes reintentarlo." :
            "Las salidas están resumidas. Elige la conclusión que respaldan, no la que esperabas obtener.";
        Render();
    }

    private void Assess()
    {
        if (_stage != Stage.Practice || _readings is null || _busy) return;
        var mismatch = Enumerable.Range(0, _readings.Length)
            .Where(i => _choices[i].GetSelectedId() != (int)_readings[i].Status)
            .Select(i => _readings[i].Tool).ToArray();
        if (mismatch.Length != 0)
        {
            _feedback.Text = "ECO: vuelve a contrastar la salida y tu conclusión en " + string.Join(", ", mismatch) + ".";
            return;
        }
        var notes = _notes.Text.Trim();
        if (notes.Length < 30 || notes.Length > 3000)
        {
            _feedback.Text = "Añade una conclusión y un siguiente paso (entre 30 y 3000 caracteres). No incluyas contraseñas.";
            return;
        }
        if (DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath($"user://pilot-runs/{_runId}/evidence")) != Error.Ok)
        {
            _feedback.Text = "No se pudo crear la carpeta de la bitácora. La pista sigue bloqueada.";
            return;
        }
        using (var file = FileAccess.Open(Evidence, FileAccess.ModeFlags.Write))
        {
            if (file is null)
            {
                _feedback.Text = "No se pudo guardar la bitácora. La pista sigue bloqueada.";
                return;
            }
            file.StoreString("# Inventario del terminal · FDE Game · Día 1\n\n" +
                $"Observaciones locales del {DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm} UTC. Salida resumida; sin rutas de instalación.\n\n" +
                string.Join("\n", _readings.Select(r => $"## {r.Tool}\n\n- Comprobación: `{r.Command}`\n- Observación: {r.Output}\n- Qué haría después: {r.Next}\n")) +
                "\n## Conclusión del jugador (sin revisión semántica)\n\n" + notes + "\n");
            file.Flush();
            if (file.GetError() != Error.Ok)
            {
                _feedback.Text = "No se pudo escribir la bitácora completa. La pista sigue bloqueada.";
                return;
            }
        }
        // Preserve the familiar day-1 cumulative artifact within this run.
        var diag = System.IO.Path.Combine(LabRoot(), "diagnostics");
        try
        {
            System.IO.Directory.CreateDirectory(diag);
            System.IO.File.Copy(ProjectSettings.GlobalizePath(Evidence), System.IO.Path.Combine(diag, "README.md"), true);
        }
        catch (System.IO.IOException) { _feedback.Text = "No se pudo copiar la bitácora al laboratorio."; return; }
        catch (UnauthorizedAccessException) { _feedback.Text = "El laboratorio no tiene permiso de escritura."; return; }
        _stage = Stage.Complete;
        _feedback.Text = "";
        SaveProgress();
        Render();
    }

    private void Render()
    {
        RenderWeekChrome();
        _scene.Day = _day;
        _scene.ActiveHotspots = _stage == Stage.Explore;
        if (_day > 1)
        {
            _story.Hide(); _artifact.Hide(); _lesson.Hide(); _lab.Hide(); _finish.Hide();
            RenderWeekMission();
            return;
        }
        _story.Show();
        _status.Text = _stage switch
        {
            Stage.Explore => "Prólogo · Explora los objetos del escenario",
            Stage.Lesson => "Fragmento 001 · Diagnóstico de C#, SQL y Python",
            Stage.Practice => "Laboratorio 01 · Diagnostica el terminal y registra evidencias",
            Stage.Complete => "Fragmento 001 · Comprobaciones y clasificación completadas",
            _ => "Pista 002 desbloqueada · Sigue las raíces hacia la segunda misión"
        };
        _story.CustomMinimumSize = new Vector2(0, _stage == Stage.Practice ? 76 : 108);
        _story.SizeFlagsVertical = _stage == Stage.Lesson ? SizeFlags.ExpandFill : SizeFlags.Fill;
        _story.Text = _stage switch
        {
            Stage.Explore => "[b]La Tierra. Una época imposible.[/b]\nLa nave ha caído. ECO: «No recuerdo el camino de vuelta. Inspecciona los restos y busca la piedra negra».",
            Stage.Lesson => LessonText,
            Stage.Practice => "[b]ECO necesita un diagnóstico, no una instalación.[/b]\nEjecuta los comandos fijos en este equipo, clasifica las tres salidas y explica qué harías después. El texto se guarda solo en tu equipo.",
            Stage.Complete => "[b]Bitácora de diagnóstico guardada.[/b]\nArchivo: " + ProjectSettings.GlobalizePath(Evidence) +
                "\nSe verificó la clasificación de las tres salidas; tu explicación se conserva para revisión.",
            _ => "[b]ECO: «La piedra solo señala el camino».[/b]\nSigue las raíces del árbol caído junto al cráter. Allí aguarda el fragmento 002, cuyo contenido sigue oculto."
        };
        _scene.Visible = _stage == Stage.Explore;
        _reset.Disabled = _busy;
        _artifact.Visible = _stage == Stage.Explore && _inspected.Contains("stone");
        _lesson.Visible = _stage == Stage.Lesson;
        _lab.Visible = _stage == Stage.Practice;
        _probe.Disabled = _busy;
        _assess.Visible = _notes.Visible = _readings is not null;
        for (int i = 0; i < _choices.Length; i++)
        {
            _choices[i].Visible = _results[i].Visible = _readings is not null;
            if (_readings is not null) _results[i].Text = _readings[i].Tool + "  ·  " + _readings[i].Output;
        }
        _finish.Visible = _stage == Stage.Complete;
        _weekNext.Visible = _stage == Stage.Clue;
        _weekNext.Text = "Seguir las raíces · Día 2";
        _weekArtifact.Visible = _stage == Stage.Explore;
        _weekArtifact.Text = "Inspeccionar la piedra";
        RenderVoice();
    }

    private const string LessonText =
        "[b]La piedra de diagnóstico[/b]\nECO: «Tres subsistemas. Antes de reparar, identifica qué herramienta puede responder y qué demuestra esa respuesta».\n\n" +
        "[b]C# y .NET[/b] · C# es el lenguaje. Un runtime ejecuta un programa ya construido; el SDK permite compilarlo. `dotnet --list-sdks` lista los SDK. Una lista vacía con el comando funcionando no es lo mismo que «comando no encontrado».\n\n" +
        "[b]SQL y SQLite[/b] · SQL es el lenguaje de consulta, no el motor. Los clientes envían consultas a un motor. En este laboratorio, SQLite ejecuta un SELECT en memoria. Si responde 42, funciona esa consulta local, no una conexión a SQL Server.\n\n" +
        "[b]Python[/b] · El intérprete ejecuta los scripts. `python3 --version` o `py -3 --version` indica qué versión lanza esa terminal; no garantiza que estén instalados los paquetes del proyecto.\n\n" +
        "[b]Cómo distinguir fallos[/b] · Si el comando no se encuentra, revisa PATH o si falta la instalación. Si abre pero falta el SDK, no confundas un componente ausente con una ruta incorrecta. Si el comando arranca y falla, conserva el error y comprueba su código de salida. No instales nada antes de saber qué falta.";

    private void SaveProgress()
    {
        var cfg = new ConfigFile();
        cfg.SetValue("progress", "stage", (int)_stage);
        cfg.SetValue("progress", "day", _day);
        cfg.SetValue("progress", "run", _runId);
        cfg.SetValue("progress", "lab_done", _weekLabDone);
        cfg.SetValue("progress", "history", new Godot.Collections.Array<string>(_history));
        cfg.SetValue("progress", "inspected", new Godot.Collections.Array<string>(_inspected));
        if (cfg.Save(SavePath) != Error.Ok) _feedback.Text = "No se pudo guardar el progreso.";
    }

    private void LoadProgress()
    {
        var cfg = new ConfigFile();
        if (cfg.Load(SavePath) != Error.Ok) return;
        var stage = (int)cfg.GetValue("progress", "stage", 0);
        _day = Math.Clamp((int)cfg.GetValue("progress", "day", 1), 1, 7);
        var run = cfg.GetValue("progress", "run", "").AsString();
        if (Guid.TryParseExact(run, "N", out _)) _runId = run;
        _stage = (Stage)Math.Clamp(stage, 0, (int)(_day == 7 ? Stage.Final : Stage.Clue));
        _weekLabDone = _day > 1 && (bool)cfg.GetValue("progress", "lab_done", false);
        foreach (var line in cfg.GetValue("progress", "history", new Godot.Collections.Array<string>())
                     .AsGodotArray<string>().TakeLast(28))
            _history.Add(line[..Math.Min(2450, line.Length)]);
        for (int day = 1; day < _day; day++)
        {
            if (FileAccess.FileExists(EvidenceFor(day))) continue;
            _day = day; _stage = Stage.Practice; _weekLabDone = false; _history.Clear(); break;
        }
        if (_stage >= Stage.Complete && !FileAccess.FileExists(EvidenceFor(_day)))
        {
            _stage = Stage.Practice; _weekLabDone = false;
        }
        if (_day > 1 && _stage == Stage.Practice && !_weekLabDone) OpenWeekLab();
        foreach (var obj in cfg.GetValue("progress", "inspected", new Godot.Collections.Array<string>()).AsGodotArray<string>())
            _inspected.Add(obj);
    }

    private void ResetPilot()
    {
        if (_busy || _weekBusy) return;
        CloseWeekLab();
        _voice.Stop();
        _day = 1;
        _runId = Guid.NewGuid().ToString("N");
        _weekLabDone = false;
        _history.Clear();
        _weekTerminal.Clear();
        _weekNotes.Clear();
        _hint = 0;
        _stage = Stage.Explore;
        _inspected.Clear();
        _readings = null;
        _notes.Text = "";
        _feedback.Text = "";
        SaveProgress();
        Render();
    }

    public override void _ExitTree()
    {
        _exiting = true;
        if (!_weekBusy) CloseWeekLab();
    }
}
