#nullable enable
using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FileAccess = Godot.FileAccess;

public partial class Main
{
    private static readonly string[] Titles = { "La piedra de diagnóstico", "Las raíces del camino", "La cámara aislada",
        "El registro que retrocede", "La vasija sellada", "La prueba del núcleo", "La puerta de los ecos" };
    private static readonly string[] Recaps = { "", "Repaso · Una ausencia en PATH no demuestra que la herramienta no esté instalada.",
        "Repaso · Una ruta relativa se interpreta desde el directorio actual.", "Repaso · Un entorno virtual separa dependencias, no cambia el código.",
        "Repaso · Inspecciona estado y diferencias antes de restaurar.", "Repaso · Los ejemplos documentan el formato, nunca contienen secretos reales.",
        "Repaso · Repetir una prueba en una copia limpia descubre dependencias que pasaban desapercibidas." };
    private string _runId = Guid.NewGuid().ToString("N");
    private int _day = 1, _hint;
    private bool _weekBusy, _weekLabDone;
    private ILab? _weekEngine;
    private readonly List<string> _history = new();
    private Label _dayIndicator = null!, _guide = null!;
    private Button _weekArtifact = null!, _weekLesson = null!, _weekAssess = null!, _weekNext = null!, _hintButton = null!,
        _voiceButton = null!, _pauseVoice = null!, _openFolder = null!;
    private VBoxContainer _weekPanel = null!;
    private RichTextLabel _weekStory = null!;
    private TextEdit _weekTerminal = null!, _weekNotes = null!;
    private LineEdit _weekInput = null!;
    private AudioStreamPlayer _voice = null!;
    private AcceptDialog _transcriptDialog = null!;
    private string EvidenceFor(int day) => $"user://pilot-runs/{_runId}/evidence/day-{day:00}.md";
    private string LabRoot() => ProjectSettings.GlobalizePath($"user://pilot-runs/{_runId}");
    private MissionSpec Spec => _day switch
    {
        2 => Day02.Spec, 3 => Day03.Spec, 4 => Day04.Spec, 5 => Day05.Spec, 6 => Day06.Spec, 7 => Day07.Spec,
        _ => throw new InvalidOperationException()
    };

    // Solo vista previa: no ejecuta laboratorios, no guarda progreso y no desbloquea pistas.
    // Utilizado por Capture.gd para documentar visualmente cada fase con Godot real.
    public void PreviewDayForScreenshot(int day)
    {
        if (day < 1 || day > 7) throw new ArgumentOutOfRangeException(nameof(day));
        _voice.Stop();
        CloseWeekLab();
        _day = day;
        _stage = Stage.Explore;
        _weekLabDone = false;
        _scene.Day = day;
        Render();
    }

    private void BuildWeekHeader(HBoxContainer header)
    {
        _dayIndicator = new Label { Name = "DayIndicator" };
        _dayIndicator.AddThemeColorOverride("font_color", new Color("#8ed9c1"));
        header.AddChild(_dayIndicator);
    }

    private void BuildWeek(VBoxContainer page)
    {
        _guide = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        _guide.AddThemeColorOverride("font_color", new Color("#a5c9cc"));
        page.AddChild(_guide);
        _weekArtifact = ButtonAt(page, "WeekArtifact", "Examinar el artefacto", () =>
        {
            if (_day == 1) InspectObject("stone"); else OpenWeekFragment();
        });
        _weekPanel = new VBoxContainer { Name = "WeekPanel", SizeFlagsVertical = SizeFlags.ExpandFill };
        _weekPanel.AddThemeConstantOverride("separation", 9);
        page.AddChild(_weekPanel);
        _weekStory = new RichTextLabel { Name = "WeekStory", BbcodeEnabled = false, ScrollActive = true, SizeFlagsVertical = SizeFlags.ExpandFill };
        _weekPanel.AddChild(_weekStory);
        _weekLesson = ButtonAt(_weekPanel, "WeekLesson", "Abrir laboratorio", OpenWeekPractice);
        _weekTerminal = new TextEdit { Name = "WeekTerminal", Editable = false, CustomMinimumSize = new Vector2(0, 130),
            SizeFlagsVertical = SizeFlags.ExpandFill, WrapMode = TextEdit.LineWrappingMode.Boundary };
        _weekPanel.AddChild(_weekTerminal);
        _weekInput = new LineEdit { Name = "WeekInput", PlaceholderText = "Escribe un comando del laboratorio. Usa help para consultar los disponibles.", MaxLength = 180 };
        _weekInput.TextSubmitted += RunWeekCommand;
        _weekPanel.AddChild(_weekInput);
        _weekNotes = new TextEdit { Name = "WeekNotes", PlaceholderText = "Bitácora propia: ¿qué ocurrió, qué verificaste y por qué? No incluyas datos privados.",
            CustomMinimumSize = new Vector2(0, 72), WrapMode = TextEdit.LineWrappingMode.Boundary };
        _weekPanel.AddChild(_weekNotes);
        _weekAssess = ButtonAt(_weekPanel, "WeekAssess", "Verificar práctica y guardar bitácora", AssessWeek);
        var controls = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        page.AddChild(controls);
        _hintButton = ButtonAt(controls, "WeekHint", "Pista de ECO", ShowHint);
        _voiceButton = ButtonAt(controls, "EcoPlay", "Escuchar a ECO", PlayVoice);
        ButtonAt(controls, "EcoTranscript", "Leer narración", ShowTranscript);
        _pauseVoice = ButtonAt(controls, "EcoStop", "Detener voz", () => { _voice.Stop(); RenderVoice(); });
        _openFolder = ButtonAt(controls, "WeekFolder", "Abrir carpeta del laboratorio", OpenFolder);
        _weekNext = ButtonAt(page, "WeekNext", "Continuar", WeekNext);
        _voice = new AudioStreamPlayer { Name = "Eco" };
        _voice.Finished += RenderVoice;
        AddChild(_voice);
        _transcriptDialog = new AcceptDialog { Title = "ECO · Transcripción de la narración" };
        AddChild(_transcriptDialog);
    }

    private void RenderWeekChrome()
    {
        _dayIndicator.Text = $"FRAGMENTO {_day:00} / 07  ·  {ChapterOneCatalog.Get(_day).Room}";
        _reset.Disabled = _busy || _weekBusy;
        _guide.Text = _stage == Stage.Explore && _day > 1 ? Recaps[_day - 1] : "";
        _guide.Visible = _guide.Text.Length != 0;
        _weekPanel.Visible = _day > 1;
        _hintButton.Visible = _day > 1 && _stage == Stage.Practice;
        _openFolder.Visible = _stage is Stage.Practice or Stage.Complete or Stage.Clue or Stage.Final;
        _weekNext.Hide();
        RenderVoice();
    }

    private void RenderWeekMission()
    {
        var narrative = ChapterOneCatalog.Get(_day);
        _status.Text = _stage == Stage.Final ? "SEMANA 1 COMPLETADA · EL TERMINAL DE LOS ECOS" : $"DÍA {_day:00}  /  {narrative.Mission}";
        _scene.Visible = _stage is Stage.Explore or Stage.Complete or Stage.Final;
        _weekArtifact.Visible = _stage == Stage.Explore && _worldReady;
        _weekArtifact.Text = "Examinar: " + narrative.Artifact;
        _weekStory.Visible = _stage != Stage.Practice;
        _weekStory.SizeFlagsVertical = _stage is Stage.Explore or Stage.Complete or Stage.Final ? SizeFlags.Fill : SizeFlags.ExpandFill;
        _weekStory.CustomMinimumSize = new Vector2(0, _stage == Stage.Final ? 102 : 68);
        _weekStory.Text = _stage switch
        {
            Stage.Explore => "PREHISTORIA · " + narrative.Room + "\nObjeto-ancla: " + narrative.Artifact + "\n\n" + Spec.Intro,
            Stage.Lesson => narrative.RoadmapTitle + "\n\n" + Spec.Objective + "\n\n" + Spec.Lesson,
            Stage.Complete => World.RestoredDialogue +
                "\n\nBitácora: evidence/day-" + _day.ToString("00") + ".md",
            Stage.Clue => narrative.NextClue,
            Stage.Final => "Los siete fragmentos han devuelto al terminal su capacidad de diagnóstico.\n\n" +
                narrative.NextClue + "\n\nFin del piloto. La octava misión no está disponible.",
            _ => ""
        };
        _weekLesson.Visible = _stage == Stage.Lesson;
        bool practice = _stage == Stage.Practice;
        _weekTerminal.Visible = _weekInput.Visible = _weekNotes.Visible = _weekAssess.Visible = practice;
        _weekInput.Editable = !_weekBusy && !_weekLabDone;
        _weekNotes.PlaceholderText = _day == 7
            ? "Informe final: síntoma, evidencia/código, causa, intervención, verificación y límites."
            : "Bitácora propia: ¿qué ocurrió, qué verificaste y por qué? No incluyas datos privados.";
        _weekAssess.Disabled = _weekBusy;
        _weekNext.Visible = _stage is Stage.Complete or Stage.Clue;
        _weekNext.Text = _stage == Stage.Complete ? "Leer la pista grabada" :
            _day == 7 ? "Cerrar la primera semana" : $"Viajar al fragmento {_day + 1:00}";
        if (practice && _weekTerminal.Text.Length == 0) DisplayTerminal();
    }

    private void ShowTranscript()
    {
        string path = $"res://audio/day{_day:00}.txt";
        if (!FileAccess.FileExists(path))
        {
            _feedback.Text = "No se encuentra la transcripción de ECO.";
            return;
        }
        _transcriptDialog.DialogText = FileAccess.GetFileAsString(path);
        _transcriptDialog.PopupCentered(new Vector2I(760, 420));
    }

    private void PlayVoice()
    {
        string path = $"res://audio/day{_day:00}.ogg";
        if (!ResourceLoader.Exists(path)) return;
        _voice.Stream = GD.Load<AudioStream>(path);
        if (_voice.Stream is null) return;
        _voice.Play();
        RenderVoice();
    }

    private void RenderVoice()
    {
        _voiceButton.Visible = _stage is Stage.Explore or Stage.Lesson or Stage.Practice;
        _pauseVoice.Visible = _voice.Playing;
    }

    private void ShowHint()
    {
        if (_day < 2 || _stage != Stage.Practice) return;
        if (_day == 7) { _feedback.Text = "ECO: la evaluación final no tiene solución guiada. Usa ayuda para consultar los comandos, no las respuestas."; return; }
        string[] hints = Spec.Hints;
        _feedback.Text = hints.Length == 0 ? "ECO: revisa la bitácora del laboratorio." :
            "ECO: " + hints[Math.Min(_hint++, hints.Length - 1)];
    }

    private void OpenFolder()
    {
        try
        {
            Directory.CreateDirectory(LabRoot());
            var result = OS.ShellOpen(LabRoot());
            if (result != Error.Ok) _feedback.Text = LabRoot();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { _feedback.Text = "No se puede abrir la carpeta local."; }
    }

    private void OpenWeekFragment()
    {
        if (_day < 2 || _stage != Stage.Explore || !_worldReady) return;
        _stage = Stage.Lesson;
        _feedback.Text = "";
        SaveProgress();
        Render();
    }

    private void OpenWeekPractice()
    {
        if (_day < 2 || _stage != Stage.Lesson) return;
        _voice.Stop();
        _stage = Stage.Practice;
        _feedback.Text = "";
        OpenWeekLab();
        SaveProgress();
        Render();
        _weekInput.GrabFocus();
    }

    private void OpenWeekLab()
    {
        try
        {
            Directory.CreateDirectory(LabRoot());
            _weekEngine = _day switch
            {
                2 => Day02.Open(LabRoot()), 3 => Day03.Open(LabRoot()),
                4 => Day04.Open(LabRoot()), 5 => Day05.Open(LabRoot()),
                6 => Day06.Open(LabRoot()), 7 => Day07.Open(LabRoot()), _ => null
            };
        }
        catch (Exception ex)
        {
            GD.PushWarning("FDE no pudo abrir el laboratorio: " + ex.GetType().Name);
            _feedback.Text = "No se pudo preparar el laboratorio. Revisa permisos o vuelve a intentar con el botón Reiniciar.";
        }
    }

    private void CloseWeekLab()
    {
        (_weekEngine as IDisposable)?.Dispose();
        _weekEngine = null;
    }

    private async void RunWeekCommand(string input)
    {
        if (_day < 2 || _stage != Stage.Practice || _weekBusy || _weekLabDone) return;
        string command = input.Trim();
        if (command.Length == 0 || command.Length > 180) return;
        _weekInput.Clear();
        if (_weekEngine is null) OpenWeekLab();
        var engine = _weekEngine;
        if (engine is null) return;
        _weekBusy = true;
        _feedback.Text = "El terminal está trabajando…";
        Render();
        LabResult result;
        try { result = await Task.Run(() => engine.Execute(command)); }
        catch (Exception ex)
        {
            GD.PushWarning("FDE no pudo completar una comprobación: " + ex.GetType().Name);
            result = new(false, "El comando no terminó. Comprueba los requisitos y reintenta.", false);
        }
        if (_exiting) { (engine as IDisposable)?.Dispose(); return; }
        _weekBusy = false;
        // Never echo raw input or expose notes from an unrelated environment.
        var verb = command.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
        if (verb.Length > 22 || verb.Any(c => !char.IsLetterOrDigit(c) && c is not '-' and not '_')) verb = "comando";
        string output = result.Output ?? "";
        _history.Add($"> {verb}\n" + output[..Math.Min(output.Length, 2400)]);
        if (_history.Count > 28) _history.RemoveAt(0);
        _weekLabDone = result.Done && result.Accepted;
        _feedback.Text = _weekLabDone ? "Práctica verificada. Añade tu explicación antes de continuar." :
            result.Accepted ? "" : "La comprobación no se ha superado. El progreso anterior se conserva.";
        DisplayTerminal();
        SaveProgress();
        Render();
        if (!_weekLabDone) _weekInput.GrabFocus(); else _weekNotes.GrabFocus();
    }

    private void DisplayTerminal()
    {
        _weekTerminal.Text = Spec.Prompt + (_history.Count == 0 ? "" : "\n\n" + string.Join("\n\n", _history));
        _weekTerminal.SetCaretLine(Math.Max(0, _weekTerminal.GetLineCount() - 1));
    }

    private void AssessWeek()
    {
        if (_day < 2 || _stage != Stage.Practice || _weekBusy) return;
        if (!_weekLabDone) { _feedback.Text = "Resuelve la práctica antes de guardar la bitácora."; return; }
        if (!MasteryGate()) return;
        string own = _weekNotes.Text.Trim();
        if (own.Length < 30 || own.Length > 3000)
        {
            _feedback.Text = "Explica con tus palabras qué verificaste y por qué (30 a 3000 caracteres).";
            return;
        }
        if (DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath($"user://pilot-runs/{_runId}/evidence")) != Error.Ok)
        { _feedback.Text = "No se pudo preparar la carpeta de evidencias."; return; }
        try
        {
            string path = ProjectSettings.GlobalizePath(EvidenceFor(_day));
            string temp = path + ".tmp";
            System.IO.File.WriteAllText(temp, $"# Día {_day}: {Spec.Title}\n\n{Spec.Objective}\n\nPráctica verificada por el laboratorio.\n\n" +
                MasteryEvidence() + "## Salidas del laboratorio\n\n" + string.Join("\n\n", _history) +
                "\n\n## Explicación del jugador (sin revisión semántica)\n\n" + own + "\n");
            System.IO.File.Move(temp, path, true);
            _stage = Stage.Complete;
            _feedback.Text = "";
            _voice.Stop();
            SaveProgress();
            Render();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { _feedback.Text = "No se pudo guardar la bitácora."; }
    }

    private void WeekNext()
    {
        if (_weekBusy || _busy) return;
        if (_day > 1 && _stage == Stage.Complete && FileAccess.FileExists(EvidenceFor(_day)))
        {
            _stage = Stage.Clue;
            _feedback.Text = "";
            SaveProgress();
            Render();
        }
        else if (_stage == Stage.Clue && _day < 7) PilotOpenDay(_day + 1);
        else if (_stage == Stage.Clue && _day == 7 && FileAccess.FileExists(EvidenceFor(7)))
        {
            _stage = Stage.Final;
            _feedback.Text = "";
            SaveProgress();
            Render();
        }
    }

    public bool PilotOpenDay(int day)
    {
        if (_weekBusy || _busy || day < 2 || day > 7 || day != _day + 1 || _stage != Stage.Clue ||
            !FileAccess.FileExists(EvidenceFor(_day))) return false;
        CloseWeekLab();
        _voice.Stop();
        _day = day;
        _stage = Stage.Explore;
        _weekLabDone = false;
        _hint = 0;
        _history.Clear();
        _weekTerminal.Clear();
        _weekNotes.Clear();
        _weekInput.Clear();
        _feedback.Text = "";
        ResetPilotDepth();
        SaveProgress();
        Render();
        return true;
    }

    public Godot.Collections.Dictionary PilotSnapshot() => new()
    {
        { "day", _day }, { "stage", _stage.ToString() },
        { "lab_done", _day == 1 ? _stage >= Stage.Complete : _weekLabDone },
        { "busy", _weekBusy || _busy }, { "lab_busy", _weekBusy || _busy },
        { "world_ready", _worldReady }, { "world_restored", WorldRestored },
        { "mastery_variant", _masteryVariant }, { "mastery_passed", _masteryPassed.Count },
        { "lab_output", _history.Count == 0 ? "" : _history[^1] }, { "evidence_root", System.IO.Path.Combine(LabRoot(), "evidence") }
    };

    private void AddBackdrop()
    {
        var back = new ColorRect { Color = new Color("#101d23"), MouseFilter = MouseFilterEnum.Ignore };
        back.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(back);
    }

    private static StyleBoxFlat Surface(string color, string border, int radius = 6)
    {
        var box = new StyleBoxFlat { BgColor = new Color(color), BorderColor = new Color(border),
            ContentMarginLeft = 13, ContentMarginRight = 13, ContentMarginTop = 7, ContentMarginBottom = 7 };
        box.SetCornerRadiusAll(radius);
        box.SetBorderWidthAll(1);
        return box;
    }

    private static Theme BuildTheme()
    {
        var theme = new Theme { DefaultFontSize = 17 };
        theme.SetColor("font_color", "Label", new Color("#dce8df"));
        theme.SetColor("default_color", "RichTextLabel", new Color("#dce8df"));
        foreach (string type in new[] {"Button", "OptionButton"})
        {
            theme.SetStylebox("normal", type, Surface("#1a393a", "#366364"));
            theme.SetStylebox("hover", type, Surface("#28504c", "#8ddac0"));
            theme.SetStylebox("pressed", type, Surface("#366258", "#a9e3cb"));
            theme.SetStylebox("disabled", type, Surface("#1b272d", "#26363a"));
            var focus = Surface("#1a393a", "#efbd75");
            focus.DrawCenter = false; focus.SetBorderWidthAll(2);
            theme.SetStylebox("focus", type, focus);
            theme.SetColor("font_color", type, new Color("#e4f2e7"));
        }
        theme.SetStylebox("normal", "LineEdit", Surface("#0e1b21", "#365251"));
        theme.SetStylebox("normal", "TextEdit", Surface("#0c171c", "#344d51"));
        return theme;
    }
}
