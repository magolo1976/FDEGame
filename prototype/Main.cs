using Godot;
using System;

public partial class Main : Control
{
    private enum Stage { Explore, Lesson, Practice, Complete }
    private Stage _stage = Stage.Explore;
    private Label _status = null!;
    private RichTextLabel _story = null!;
    private Button _artifact = null!;
    private Button _lesson = null!;
    private Button _practice = null!;
    private Button _finish = null!;
    private LineEdit _answer = null!;

    public override void _Ready()
    {
        var root = new VBoxContainer();
        root.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        root.AddThemeConstantOverride("separation", 18);
        AddChild(root);

        var heading = new Label { Text = "FDE GAME  /  EL DESPERTAR" };
        heading.AddThemeFontSizeOverride("font_size", 32);
        root.AddChild(heading);

        _status = new Label();
        root.AddChild(_status);

        _story = new RichTextLabel { CustomMinimumSize = new Vector2(0, 360), BbcodeEnabled = true, ScrollActive = true };
        _story.SizeFlagsVertical = SizeFlags.ExpandFill;
        root.AddChild(_story);

        _artifact = new Button { Text = "Examinar piedra negra" };
        _artifact.Pressed += OnArtifact;
        root.AddChild(_artifact);

        _lesson = new Button { Text = "He leído la explicación" };
        _lesson.Pressed += OnLesson;
        root.AddChild(_lesson);

        _answer = new LineEdit { PlaceholderText = "Escribe el comando para consultar la versión de Python" };
        root.AddChild(_answer);

        _practice = new Button { Text = "Comprobar respuesta" };
        _practice.Pressed += OnPractice;
        root.AddChild(_practice);

        _finish = new Button { Text = "Mostrar pista siguiente" };
        _finish.Pressed += OnFinish;
        root.AddChild(_finish);

        Render();
    }

    private void OnArtifact() { _stage = Stage.Lesson; Render(); }
    private void OnLesson() { _stage = Stage.Practice; Render(); }
    private void OnPractice()
    {
        var a = _answer.Text.Trim().ToLowerInvariant();
        if (a == "python --version" || a == "python3 --version" || a == "py --version")
        {
            _stage = Stage.Complete;
            Render();
        }
        else
        {
            _status.Text = "Todavía no. Pista: consulta la opción --version del intérprete.";
        }
    }
    private void OnFinish()
    {
        _story.Text = "[b]PISTA DESBLOQUEADA[/b]\nSigue las raíces del árbol caído junto al cráter. Allí aguarda el segundo fragmento.\n\nLa misión 2 todavía no está implementada.";
        _finish.Disabled = true;
    }

    private void Render()
    {
        _artifact.Visible = _stage == Stage.Explore;
        _lesson.Visible = _stage == Stage.Lesson;
        _answer.Visible = _stage == Stage.Practice;
        _practice.Visible = _stage == Stage.Practice;
        _finish.Visible = _stage == Stage.Complete;
        _status.Text = _stage switch
        {
            Stage.Explore => "Prólogo: busca el primer artefacto",
            Stage.Lesson => "Módulo 1: diagnóstico de C#, SQL y Python — demostración resumida",
            Stage.Practice => "Comprueba un concepto (no es evaluación completa)",
            _ => "Pregunta de demostración superada — no acredita el módulo completo"
        };
        _story.Text = _stage switch
        {
            Stage.Explore => "[b]Año 2180. Una anomalía atraviesa la nave.[/b]\nDespiertas en una llanura prehistórica. El terminal ha sobrevivido. Entre los restos brilla una piedra negra.\n\nECO: «Primero averigüemos qué funciona».",
            Stage.Lesson => "[b]Fragmento 001: Diagnóstico de C#, SQL y Python[/b]\nC# y .NET permiten crear aplicaciones y servicios; SQL sirve para consultar datos; Python permite ejecutar programas y experimentos.\n\nEjemplos de diagnóstico: dotnet --info; python --version; comprobar la disponibilidad de un cliente SQL.\n\nEsta es una muestra de interfaz, NO la lección completa.",
            Stage.Practice => "Escribe una orden válida para consultar la versión de Python. En el juego completo también tendrás que ejecutarla en tu PC, diagnosticar C# y SQL y explicar resultados.",
            _ => "Has contestado una pregunta de demostración. En el producto final, la pista solo se liberará tras validar el aprendizaje completo. Aquí se permite avanzar para probar la interfaz."
        };
    }
}
