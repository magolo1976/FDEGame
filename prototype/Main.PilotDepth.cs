#nullable enable
using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public partial class Main
{
    private bool _worldSourceSeen, _worldItemHeld, _worldSelected, _worldReady;
    private VBoxContainer _worldPanel = null!, _masteryPanel = null!;
    private Button _worldSource = null!, _worldCollect = null!, _worldInventory = null!, _worldUse = null!, _portfolioReview = null!;
    private Label _worldCaption = null!, _masteryPrompt = null!, _masteryFeedback = null!;
    private OptionButton _masteryChoice = null!;
    private Button _masterySubmit = null!;
    private AcceptDialog _portfolio = null!;
    private TextEdit _spanish = null!, _english = null!;
    private LineEdit _portfolioLink = null!;
    private Label _portfolioStatus = null!;
    private int _masteryVariant;
    private readonly HashSet<int> _masteryPassed = new();
    private const int MasteryRequired = 2;
    private bool WorldRestored => _worldReady && _stage >= Stage.Complete;
    private WorldSpec World => WorldPuzzle.For(_day);

    private void BuildPilotDepth(VBoxContainer page)
    {
        _worldPanel = new VBoxContainer { Name = "WorldPanel" };
        page.AddChild(_worldPanel);
        var actions = new HFlowContainer { Alignment = FlowContainer.AlignmentMode.Center };
        _worldPanel.AddChild(actions);
        _worldSource = ButtonAt(actions, "WorldSource", "Investigar", () => ExploreWorld("ship"));
        _worldCollect = ButtonAt(actions, "WorldCollect", "Recoger", () => ExploreWorld("terminal"));
        _worldInventory = ButtonAt(actions, "WorldInventory", "Inventario", ToggleWorldItem);
        _worldUse = ButtonAt(actions, "WorldUse", "Aplicar", () => ExploreWorld("stone"));
        _worldCaption = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        _worldCaption.AddThemeColorOverride("font_color", new Color("#a5c9cc"));
        _worldPanel.AddChild(_worldCaption);

        _masteryPanel = new VBoxContainer { Name = "MasteryPanel" };
        page.AddChild(_masteryPanel);
        _masteryPrompt = new Label { Name = "MasteryPrompt", AutowrapMode = TextServer.AutowrapMode.WordSmart };
        _masteryPrompt.AddThemeColorOverride("font_color", new Color("#f0c589"));
        _masteryPanel.AddChild(_masteryPrompt);
        _masteryChoice = new OptionButton { Name = "MasteryChoice", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _masteryPanel.AddChild(_masteryChoice);
        _masterySubmit = ButtonAt(_masteryPanel, "MasterySubmit", "Contrastar mi decisión", SubmitMastery);
        _masteryFeedback = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        _masteryPanel.AddChild(_masteryFeedback);

        _portfolioReview = ButtonAt(page, "PortfolioReview", "Preparar portfolio y LinkedIn · ciclo 01", OpenPortfolio);
        _portfolio = new AcceptDialog { Name = "PortfolioDialog", Title = "Portfolio profesional · Ciclo 01", OkButtonText = "Cerrar",
            MinSize = new Vector2I(760, 420), Exclusive = true };
        AddChild(_portfolio);
        var scroller = new ScrollContainer { CustomMinimumSize = new Vector2(730, 390),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        _portfolio.AddChild(scroller);
        var editor = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        scroller.AddChild(editor);
        editor.AddChild(new Label { Text = "Borradores locales. Incluye solo contenido que quieras compartir. El juego no publica ni verifica el enlace.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart });
        var tabs = new TabContainer { CustomMinimumSize = new Vector2(0, 320) };
        editor.AddChild(tabs);
        _spanish = new TextEdit { Name = "PortfolioSpanish", WrapMode = TextEdit.LineWrappingMode.Boundary };
        _english = new TextEdit { Name = "PortfolioEnglish", WrapMode = TextEdit.LineWrappingMode.Boundary };
        tabs.AddChild(_spanish); tabs.AddChild(_english);
        tabs.SetTabTitle(0, "Castellano"); tabs.SetTabTitle(1, "English");
        _portfolioLink = new LineEdit { Name = "PortfolioLink", PlaceholderText = "Enlace real de LinkedIn (opcional, solo si ya lo publicaste)", MaxLength = 400 };
        editor.AddChild(_portfolioLink);
        ButtonAt(editor, "PortfolioSave", "Guardar los dos borradores en la carpeta local", SavePortfolio);
        _portfolioStatus = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        editor.AddChild(_portfolioStatus);
        editor.MoveChild(tabs, -1);
    }

    private void RenderAdventure()
    {
        bool explore = _stage == Stage.Explore;
        _worldPanel.Visible = explore;
        _scene.WorldState = WorldRestored ? 3 : _worldReady ? 2 : _worldSelected ? 1 : 0;
        _scene.HotspotNames = new[] { World.SourceName, World.Item, World.TargetName };
        if (!explore) return;
        _worldSource.Text = "Examinar · " + World.SourceName;
        _worldCollect.Text = _worldItemHeld ? "Ya recogido" : "Recoger · " + World.Item;
        _worldCollect.Disabled = _worldItemHeld || _worldReady;
        _worldInventory.Text = !_worldItemHeld ? "Inventario vacío" : _worldSelected ? "En mano · " + World.Item : "Seleccionar · " + World.Item;
        _worldInventory.Disabled = !_worldItemHeld || _worldReady;
        _worldUse.Text = "Probar en · " + World.TargetName;
        _worldUse.Disabled = _worldReady;
        _worldCaption.Text = _worldReady ? "✓ Fragmento recuperado. Abre la memoria para estudiar la lección." :
            _worldSelected ? "Objeto en mano. Decide dónde aplicarlo." :
            _worldItemHeld ? World.ItemDescription : "Investiga lo que está ocurriendo y recupera una pieza útil.";
    }

    private void ExploreWorld(string target)
    {
        if (_stage != Stage.Explore) return;
        if (_worldReady)
        {
            _feedback.Text = World.ResolvedDialogue;
            return;
        }
        switch (target)
        {
            case "ship":
                _worldSourceSeen = true;
                _feedback.Text = World.SourceDialogue;
                break;
            case "terminal":
                if (_worldSelected)
                {
                    _feedback.Text = "ECO: esa es la ubicación de origen. Busca el punto donde la pieza puede cambiar algo.";
                    break;
                }
                _worldItemHeld = true;
                _feedback.Text = World.ItemDescription;
                break;
            case "stone":
                if (!_worldSourceSeen || !_worldSelected)
                {
                    _feedback.Text = World.LockedDialogue;
                    break;
                }
                _worldReady = true;
                if (_day == 1) _inspected.Add("stone");
                _feedback.Text = World.ResolvedDialogue;
                break;
            case "tree":
                _feedback.Text = "El horizonte todavía no responde. ECO: «Antes de marcharnos queda una señal sin descifrar»."; break;
        }
        SaveProgress();
        Render();
    }

    private void ToggleWorldItem()
    {
        if (_stage != Stage.Explore || !_worldItemHeld || _worldReady) return;
        _worldSelected = !_worldSelected;
        _feedback.Text = _worldSelected ? World.ItemDescription : "Pieza guardada en el inventario.";
        SaveProgress();
        Render();
    }

    private bool ReadyForMastery => _stage == Stage.Practice && (_day == 1 ? _readings is not null : _weekLabDone);

    private void RenderMastery()
    {
        _masteryPanel.Visible = ReadyForMastery;
        if (!ReadyForMastery) return;
        var done = _masteryPassed.Count >= MasteryRequired;
        _masteryPrompt.Text = done ? "✓ Comprensión comprobada en dos situaciones distintas." :
            $"TRANSFERENCIA  {_masteryPassed.Count}/{MasteryRequired} · " + MasteryBank.Get(_day, _masteryVariant).Scenario +
            "\n" + MasteryBank.Get(_day, _masteryVariant).Question;
        _masteryChoice.Visible = _masterySubmit.Visible = !done;
        if (done) return;
        var variant = MasteryBank.Get(_day, _masteryVariant);
        _masteryChoice.Clear();
        _masteryChoice.AddItem("Elige la decisión mejor justificada…");
        foreach (var choice in variant.Choices) _masteryChoice.AddItem(choice);
        _masteryChoice.Select(0);
        _masterySubmit.Disabled = _busy || _weekBusy;
    }

    private void SubmitMastery()
    {
        if (!ReadyForMastery || _masteryPassed.Count >= MasteryRequired || _masteryChoice.Selected <= 0) return;
        var variant = MasteryBank.Get(_day, _masteryVariant);
        bool correct = _masteryChoice.Selected - 1 == variant.Correct;
        if (correct) _masteryPassed.Add(_masteryVariant);
        _masteryFeedback.Text = (correct ? "ECO: decisión correcta. " : "ECO: todavía no. ") + variant.Explain +
            (_masteryPassed.Count < MasteryRequired ? " Ahora compruébalo en otra situación." : "");
        for (int i = 1; i <= 3; i++)
        {
            int upcoming = (_masteryVariant + i) % 3;
            if (!_masteryPassed.Contains(upcoming)) { _masteryVariant = upcoming; break; }
        }
        SaveProgress();
        Render();
    }

    private bool MasteryGate()
    {
        if (_masteryPassed.Count >= MasteryRequired) return true;
        _feedback.Text = "Antes de cerrar la misión, justifica una decisión correcta en dos situaciones distintas.";
        return false;
    }

    private string MasteryEvidence() => "## Comprobación de comprensión\n\n" +
        string.Join("\n", _masteryPassed.Order().Select(i => "- Caso " + (i + 1) + ": " + MasteryBank.Get(_day, i).EvidenceLabel)) + "\n\n";

    private void ResetPilotDepth()
    {
        _worldSourceSeen = _worldItemHeld = _worldSelected = _worldReady = false;
        _masteryPassed.Clear();
        _masteryVariant = 0;
        _masteryFeedback.Text = "";
    }

    private void SavePilotDepth(ConfigFile cfg)
    {
        cfg.SetValue("challenge", "world", (_worldSourceSeen ? 1 : 0) | (_worldItemHeld ? 2 : 0) |
            (_worldSelected ? 4 : 0) | (_worldReady ? 8 : 0));
        cfg.SetValue("challenge", "variant", _masteryVariant);
        cfg.SetValue("challenge", "passed", new Godot.Collections.Array<int>(_masteryPassed));
    }

    private void LoadPilotDepth(ConfigFile cfg)
    {
        int flags = (int)cfg.GetValue("challenge", "world", 0);
        _worldSourceSeen = (flags & 1) != 0;
        _worldItemHeld = (flags & 2) != 0;
        _worldSelected = _worldItemHeld && (flags & 4) != 0;
        _worldReady = _worldSourceSeen && _worldItemHeld && (flags & 8) != 0;
        _masteryVariant = Math.Clamp((int)cfg.GetValue("challenge", "variant", 0), 0, 2);
        foreach (var i in cfg.GetValue("challenge", "passed", new Godot.Collections.Array<int>()).AsGodotArray<int>())
            if (i is >= 0 and <= 2 && _masteryPassed.Count < MasteryRequired) _masteryPassed.Add(i);
        if (_masteryPassed.Count < MasteryRequired && _masteryPassed.Contains(_masteryVariant))
            _masteryVariant = Enumerable.Range(0, 3).First(i => !_masteryPassed.Contains(i));
    }

    private bool HasFullCycleEvidence() => _day == 7 && _stage == Stage.Final &&
        Enumerable.Range(1, 7).All(day => Godot.FileAccess.FileExists(EvidenceFor(day)));

    private void OpenPortfolio()
    {
        if (!HasFullCycleEvidence()) return;
        var dir = Path.Combine(LabRoot(), "portfolio");
        _spanish.Text = DraftOrTemplate(Path.Combine(dir, "semana-01-es.md"), "es");
        _english.Text = DraftOrTemplate(Path.Combine(dir, "semana-01-en.md"), "en");
        _portfolioLink.Text = "";
        _portfolioStatus.Text = "No se incluyen tus archivos, salidas ni notas de la bitácora privada.";
        _portfolio.PopupCentered(new Vector2I(920, 550));
    }

    private static string DraftOrTemplate(string path, string language)
    {
        try
        {
            if (File.Exists(path) && new FileInfo(path).Length < 48000) return File.ReadAllText(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return PortfolioDraft.Build(language);
    }

    private void SavePortfolio()
    {
        if (!HasFullCycleEvidence()) return;
        _ = PortfolioDraft.Save(LabRoot(), _spanish.Text, _english.Text, _portfolioLink.Text, out string message);
        _portfolioStatus.Text = message;
    }
}
