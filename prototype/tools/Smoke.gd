extends SceneTree

var failed := 0

func _initialize() -> void:
    call_deferred("_run")

func check(value: bool, what: String) -> void:
    print(("PASS " if value else "FAIL ") + what)
    if not value:
        failed += 1

func _run() -> void:
    if OS.get_environment("FDE_TEST_ISOLATED") != "1":
        push_error("Use an isolated Godot user profile and set FDE_TEST_ISOLATED=1.")
        quit(2)
        return
    var scene := load("res://Main.tscn") as PackedScene
    var node := scene.instantiate()
    root.add_child(node)
    await process_frame
    var page := node.find_child("Page", true, false)
    check(page != null, "Escena C# inicializada")
    if page == null:
        quit(1)
        return
    var status := page.get_node("Status") as Label
    var artifact := page.get_node("Artifact") as Button
    var finish := page.get_node("Finish") as Button
    var lab := page.get_node("Lab/Checks")
    var reset := page.get_node("HBoxContainer/Reset") as Button if page.has_node("HBoxContainer/Reset") else page.find_child("Reset", true, false) as Button
    reset.pressed.emit()
    check(status.text.begins_with("Prólogo") and not artifact.visible, "Prólogo sin pista anticipada")
    artifact.pressed.emit()
    check(status.text.begins_with("Prólogo"), "El artefacto tiene que encontrarse primero")
    var map := page.get_node("Crash") as Control
    var click := InputEventMouseButton.new()
    click.button_index = MOUSE_BUTTON_LEFT
    click.pressed = true
    click.position = map.size * Vector2(0.75, 0.73)
    map.call("_GuiInput", click)
    check(artifact.visible, "Piedra seleccionable")
    artifact.pressed.emit()
    check(status.text.begins_with("Fragmento 001"), "Lección completa visible")
    page.get_node("Lesson").pressed.emit()
    check(lab.is_visible_in_tree() and not finish.visible, "Laboratorio sin pista")
    var probe := lab.get_node("Probe") as Button
    probe.pressed.emit()
    for i in range(240):
        if not probe.disabled:
            break
        await create_timer(0.05).timeout
    var expect := OS.get_environment("FDE_EXPECT_STATES")
    var states := expect.split(",") if not expect.is_empty() else PackedStringArray(["1", "1", "1"])
    var assessed := lab.get_node("Assess") as Button
    check(assessed.visible and not probe.disabled, "Tres resultados reales del diagnóstico")
    if not assessed.visible:
        quit(1)
        return
    var raw := []
    for i in range(3):
        var result := lab.get_node("Result%d" % i) as Label
        raw.append(result.text)
        var values := {"1": ["SDK:", "SELECT devolvió 42", "Python 3"], "2": ["No se encontró", "No se encontró", "No se encontró"],
            "3": ["ningún SDK", "", ""], "4": ["Salida no válida", "Salida no válida", "Salida no válida"]}
        check(result.text.contains(values[states[i]][i]), "Resultado %s: %s" % [i, result.text])
        lab.get_node("Choice%d" % i).select(int(states[i]))
    if "--capture" in OS.get_cmdline_user_args():
        await RenderingServer.frame_post_draw
        var err := root.get_texture().get_image().save_png("user://fde-day1.png")
        check(err == OK, "Captura real del laboratorio")
        print("CAPTURA_REAL: ", ProjectSettings.globalize_path("user://fde-day1.png"))
    lab.get_node("Choice0").select(0)
    assessed.pressed.emit()
    check(not finish.visible, "Una conclusión sin justificar no desbloquea")
    lab.get_node("Choice0").select(int(states[0]))
    assessed.pressed.emit()
    check(not finish.visible, "Exige una explicación propia")
    lab.get_node("Notes").text = "La prueba mide disponibilidad local, no garantiza compatibilidad ni acceso remoto. Revisaré la instalación."
    assessed.pressed.emit()
    check(finish.visible and FileAccess.file_exists("user://diagnostics/README.md"), "Bitácora guardada antes de desbloquear")
    var evidence := FileAccess.get_file_as_string("user://diagnostics/README.md")
    check(evidence.contains("C# / .NET") and evidence.contains("SQL / SQLite") and evidence.contains("Python") and evidence.contains("sin revisión semántica"),
        "Evidencia de las tres comprobaciones y de la explicación")
    finish.pressed.emit()
    check(status.text.begins_with("Pista 002"), "Desbloquea solo la pista del día 2")
    node.free()
    var restored := scene.instantiate()
    root.add_child(restored)
    var restored_status := restored.find_child("Status", true, false) as Label
    check(restored_status.text.begins_with("Pista 002"), "Reanuda el progreso")
    restored.find_child("Reset", true, false).pressed.emit()
    check(restored_status.text.begins_with("Prólogo"), "Reinicio de partida")
    quit(0 if failed == 0 else 1)
