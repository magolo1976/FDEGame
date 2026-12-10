extends SceneTree
## Drives the player-visible Godot UI from the crash site to the final credits.
## Never run this script against a real save. See PilotQA.md.

const HARNESS_ANSWER := "He contrastado los resultados del laboratorio con la evidencia guardada, sin tocar archivos de fuera del piloto. He comprobado qué funciona y volvería a medir antes de modificar el entorno."
const NOTES := {
    2: "La ruta absoluta parte de la raíz y la relativa depende del directorio actual. Identifiqué el proceso del laboratorio por su PID y comprobé de nuevo que podía leer el archivo de telemetría.",
    3: "El intérprete del entorno virtual no es el global. Comparé sus rutas y reconstruí el mismo entorno en otra carpeta para verificar que no dependía de paquetes globales.",
    4: "El diff muestra qué línea del diagnóstico cambió. Tras verificar el fallo, recuperé el archivo autorizado desde el historial sin perder el registro de los cambios ni tocar otros repositorios.",
    5: "Documenté las variables de configuración con valores vacíos o ficticios y verifiqué que el archivo local no entra en el repositorio. Un secreto real no debería salir en los registros.",
    6: "Reproduje el subsistema en una copia limpia siguiendo el README, ejecuté las pruebas y guardé la evidencia. La copia no depende de la carpeta de trabajo original.",
    7: "Observé primero el fallo, recuperé la configuración faltante y confirmé la reparación con pruebas en la copia. Registré el resultado y sus límites antes de declarar el terminal recuperado."
}
const ROUTES := {
    2: ["encontrar telemetria.log", ["cat /fuselaje/sensores/telemetria.log", "está ocupado", false],
        "ps", "liberar eco-telemetria", "cat /fuselaje/sensores/telemetria.log", "cd /cabina",
        "cat ../fuselaje/sensores/telemetria.log", ["registrar ALBA-624", "Telemetría recuperada"]],
    3: ["python --version", ["crear replica", "Primero ejecuta", false], "crear base",
        ["ejecutar base", "verifica", false], "verificar base", "ejecutar base", "crear replica",
        "verificar replica", "ejecutar replica", ["registrar 624 sin-globales", "entornos.md"]],
    4: [["git commit", "Comando no disponible", false], "git status", "editar limite 12",
        "git diff", "git add telemetria.txt", "git commit", "git log", "simular fallo",
        ["probar", "PRUEBA FALLIDA", false], "git diff",
        ["git restore telemetria.txt", "Comando no disponible", false], ["causa limite=10", "Comando no disponible", false],
        "causa limite=0", "git restore telemetria.txt", ["probar", "PRUEBA APROBADA"]],
    5: [["arrancar", "no disponible", false], "inventario", "separar modo", "mover clave a .env", "crear .env.example",
        "ignorar .env", ["verificar git", ".env ignorado"], "arrancar", ["rotar", "Valor ficticio rotado"]],
    6: [["cerrar", "Falta la evidencia", false], "estado", ["perfil demo", "Primero confirma", false],
        "versiones", "perfil demo", "documentar", ["reproducir", "prueba primero", false],
        "probar", "reproducir", "registrar", ["cerrar", "Núcleo reproducible 0.1"]],
    7: ["estado", ["restaurar perfil", "síntoma inicial", false], ["probar", "Fallo real registrado", false],
        "restaurar perfil", ["pruebas", "Verifica la recuperación", false], "probar", "pruebas", "documentar",
        "registrar", ["cerrar", "Evaluación técnica terminada"]]
}

var checks := 0
var failures := 0
var scene: PackedScene
var game: Node
var capture_enabled := false
var captures: Dictionary = {}

func _initialize() -> void:
    call_deferred("_run")

func require(ok: bool, description: String) -> bool:
    checks += 1
    print(("PASS " if ok else "FAIL ") + description)
    if not ok:
        failures += 1
    return ok

func snapshot() -> Dictionary:
    if is_instance_valid(game) and game.has_method("PilotSnapshot"):
        var state = game.call("PilotSnapshot")
        if state is Dictionary:
            return state
    return {}

func at(day: int, state: String) -> bool:
    var s := snapshot()
    return int(s.get("day", 0)) == day and str(s.get("stage", "")) == state

func expect(day: int, state: String, description: String) -> bool:
    return require(at(day, state), "%s [día %s, etapa %s]" % [description, snapshot().get("day", "?"), snapshot().get("stage", "?")])

func control(name: String) -> Node:
    return game.find_child(name, true, false)

func press(name: String) -> bool:
    var button := control(name) as BaseButton
    if button == null:
        require(false, "Existe botón " + name)
        return false
    button.pressed.emit()
    return true

func fresh_scene() -> void:
    if is_instance_valid(game):
        game.free()
    game = scene.instantiate()
    root.add_child(game)

func evidence_file(day: int) -> String:
    var base := str(snapshot().get("evidence_root", ""))
    if not base.is_absolute_path():
        return ""
    var relative := "day-%02d.md" % day
    if FileAccess.file_exists(base.path_join(relative)):
        return base.path_join(relative)
    return base.path_join("evidence").path_join(relative)

func evidence_is_valid(day: int) -> bool:
    var path := evidence_file(day)
    if path.is_empty() or not FileAccess.file_exists(path):
        return false
    var body := FileAccess.get_file_as_string(path)
    return body.length() >= 80

func allow_isolated_profile() -> bool:
    if OS.get_environment("FDE_TEST_ISOLATED") != "1":
        return false
    if OS.get_name() == "Linux":
        var isolate := OS.get_environment("XDG_DATA_HOME").simplify_path().trim_suffix("/")
        var user := OS.get_user_data_dir().simplify_path()
        return isolate.is_absolute_path() and not isolate.is_empty() and user.begins_with(isolate + "/")
    return true

func resources() -> bool:
    var ready := true
    for day in range(1, 8):
        var svg := "res://art/day%02d.svg" % day
        var png := "res://art/day%02d.png" % day
        var voice := "res://audio/day%02d.ogg" % day
        var art := svg if ResourceLoader.exists(svg) else png
        var image = ResourceLoader.load(art) if ResourceLoader.exists(art) else null
        var audio = ResourceLoader.load(voice) if ResourceLoader.exists(voice) else null
        ready = require(image is Texture2D and image.get_width() >= 1000 and image.get_height() >= 400,
            "Día %d tiene arte real importado" % day) and ready
        ready = require(audio is AudioStream and audio.get_length() > 2.0,
            "Día %d tiene narración ECO reproducible" % day) and ready
    return ready

func screenshot(day: int) -> void:
    if not capture_enabled:
        return
    await process_frame
    await RenderingServer.frame_post_draw
    var frame := root.get_texture().get_image()
    var path := "user://fde-week/day%02d.png" % day
    if not require(frame != null and not frame.is_empty(), "Godot renderiza el día %d" % day):
        return
    if not require(frame.save_png(path) == OK, "Guarda PNG del día %d" % day):
        return
    var digest := FileAccess.get_sha256(path)
    require(not captures.has(digest), "Composición diferenciada del día %d" % day)
    captures[digest] = day
    print("CAPTURA_REAL: ", ProjectSettings.globalize_path(path))

func day_one() -> bool:
    if not expect(1, "Explore", "Arranque en el prólogo sin progreso anterior"):
        return false
    await screenshot(1)
    var artifact := control("Artifact") as BaseButton
    var map := control("Crash") as Control
    if not require(artifact != null and map != null, "Prólogo ofrece controles de exploración"):
        return false
    require(not artifact.is_visible_in_tree() or artifact.disabled, "Piedra no disponible antes de inspeccionarla")
    var click := InputEventMouseButton.new()
    click.button_index = MOUSE_BUTTON_LEFT
    click.pressed = true
    click.position = map.size * Vector2(0.75, 0.68)
    map.call("_GuiInput", click)
    await process_frame
    if not artifact.is_visible_in_tree() or artifact.disabled:
        click.position = map.size * Vector2(0.75, 0.73)
        map.call("_GuiInput", click)
        await process_frame
    if not require(artifact.is_visible_in_tree() and not artifact.disabled, "Inspeccionar la piedra habilita la lección"):
        return false
    artifact.pressed.emit()
    await process_frame
    if not expect(1, "Lesson", "Inspección de la piedra revela fragmento 001"):
        return false
    if not press("Lesson"):
        return false
    await process_frame
    if not expect(1, "Practice", "Acceso al laboratorio 001"):
        return false
    var probe := control("Probe") as BaseButton
    if not require(probe != null, "Existe comprobador de .NET, SQLite y Python"):
        return false
    probe.pressed.emit()
    await settle_lab(probe)
    var state_values := OS.get_environment("FDE_EXPECT_STATES")
    var states := state_values.split(",") if not state_values.is_empty() else PackedStringArray(["1", "1", "1"])
    if not require(states.size() == 3, "QA de diagnóstico recibe tres estados esperados"):
        return false
    var patterns := {"1": ["SDK:", "SELECT devolvió 42", "Python 3"], "2": ["No se encontró", "No se encontró", "No se encontró"],
        "3": ["ningún SDK", "", ""], "4": ["Salida no válida", "Salida no válida", "Salida no válida"]}
    for index in range(3):
        var selection := control("Choice%d" % index) as OptionButton
        var output := control("Result%d" % index) as Label
        if not require(selection != null and output != null and patterns.has(states[index]), "Control de diagnóstico %d" % index):
            return false
        require(output.is_visible_in_tree() and output.text.contains(patterns[states[index]][index]),
            "Comprobación real 001.%d: %s" % [index + 1, output.text])
        selection.select(int(states[index]))
    var reason := control("Notes") as TextEdit
    if not require(reason != null, "Día 1 solicita conclusión del jugador"):
        return false
    # Guard the progression rather than relying solely on hidden buttons.
    if not press("Assess"):
        return false
    await process_frame
    require(at(1, "Practice"), "Día 1 no acepta la clasificación sin explicación")
    reason.text = HARNESS_ANSWER
    if not press("Assess"):
        return false
    await process_frame
    if not expect(1, "Complete", "Clasificación y conclusión correctas finalizan la práctica 001"):
        return false
    var inventory := FileAccess.get_file_as_string(evidence_file(1).get_base_dir().get_base_dir().path_join("diagnostics/README.md"))
    require(inventory.contains("C# / .NET") and inventory.contains("SQL / SQLite") and inventory.contains("Python"),
        "Día 1 escribe una bitácora de diagnóstico real")
    require(evidence_is_valid(1), "Día 1 deja evidencia para la integración semanal")
    if not press("Finish"):
        return false
    await process_frame
    if not expect(1, "Clue", "Día 1 revela la pista 002 sin saltar al laboratorio"):
        return false
    fresh_scene()
    await process_frame
    if not expect(1, "Clue", "La pista y el progreso sobreviven a recargar la escena"):
        return false
    if not press("WeekNext"):
        return false
    await process_frame
    return expect(2, "Explore", "Sigue la pista hasta el día 2")

func settle_lab(blocking: BaseButton = null) -> void:
    await process_frame
    for frame_index in range(1500):
        if not bool(snapshot().get("lab_busy", false)) and (blocking == null or not blocking.disabled):
            return
        await create_timer(0.05).timeout
    require(false, "El laboratorio termina en un tiempo acotado")

func command(input: LineEdit, text: String) -> String:
    input.text = text
    input.text_submitted.emit(text)
    await settle_lab()
    return str(snapshot().get("lab_output", ""))

func day_n(day: int) -> bool:
    if not expect(day, "Explore", "Se puede explorar en orden el día %d" % day):
        return false
    if day < 7:
        require(not bool(game.call("PilotOpenDay", day + 1)) and at(day, "Explore"), "No se puede saltar al día %d" % (day + 1))
    await screenshot(day)
    if not press("WeekArtifact"):
        return false
    await process_frame
    if not expect(day, "Lesson", "El artefacto abre únicamente su propia lección"):
        return false
    if not press("WeekLesson"):
        return false
    await process_frame
    if not expect(day, "Practice", "Abre el laboratorio curricular"):
        return false
    var input := control("WeekInput") as LineEdit
    var notes := control("WeekNotes") as TextEdit
    if not require(input != null and notes != null and ROUTES.has(day), "Controles y ruta de QA del laboratorio %d" % day):
        return false
    await command(input, "comando_qatest_no_admitido")
    require(not bool(snapshot().get("lab_done", false)), "Un comando no admitido no acredita la misión")
    require(at(day, "Practice"), "Un intento erróneo permite reintentar sin salir")
    notes.text = NOTES[day]
    if not press("WeekAssess"):
        return false
    await process_frame
    require(at(day, "Practice"), "Una conclusión sin práctica no acredita la misión")
    notes.text = ""
    var route: Array = ROUTES[day]
    for index in range(route.size()):
        var item = route[index]
        var line := str(item[0]) if item is Array else str(item)
        var answer := await command(input, line)
        print("LAB día %d :: %s => %s" % [day, line, answer.replace("\n", " | ").left(300)])
        if item is Array and item.size() > 1:
            require(answer.to_lower().contains(str(item[1]).to_lower()), "Respuesta esperada para " + line)
        if item is Array and item.size() > 2 and item[2] == false:
            require(not bool(snapshot().get("lab_done", false)), "Paso deliberadamente incompleto no acredita")
    require(bool(snapshot().get("lab_done", false)), "Se completan las operaciones reales del día %d" % day)
    if not press("WeekAssess"):
        return false
    await process_frame
    require(at(day, "Practice"), "La práctica sin conclusión no desbloquea el fragmento")
    notes.text = NOTES[day]
    if not press("WeekAssess"):
        return false
    await process_frame
    if not expect(day, "Complete", "El trabajo y la justificación completan el día %d" % day):
        return false
    require(evidence_is_valid(day), "Se conserva evidencia del día %d" % day)
    if not press("WeekNext"):
        return false
    await process_frame
    if day == 7 and at(day, "Final"):
        return true
    if not expect(day, "Clue", "El cierre del día %d solo revela la siguiente pista" % day):
        return false
    if day == 4:
        fresh_scene()
        await process_frame
        if not expect(day, "Clue", "La mitad del recorrido sobrevive a recargar la escena"):
            return false
    if not press("WeekNext"):
        return false
    await process_frame
    return expect(day + 1 if day < 7 else day, "Explore" if day < 7 else "Final",
        "Avanza al siguiente escenario" if day < 7 else "Cierra el piloto sin abrir el día 8")

func _run() -> void:
    if not allow_isolated_profile():
        push_error("Use a new isolated Godot data profile with FDE_TEST_ISOLATED=1 and a dedicated XDG_DATA_HOME on Linux.")
        quit(2)
        return
    capture_enabled = "--capture" in OS.get_cmdline_user_args()
    if capture_enabled and DisplayServer.get_name() == "headless":
        push_error("Real captures require a graphical renderer. Omit --headless for --capture.")
        quit(2)
        return
    if capture_enabled and DirAccess.make_dir_recursive_absolute(ProjectSettings.globalize_path("user://fde-week")) != OK:
        push_error("Cannot create isolated screenshot directory.")
        quit(2)
        return
    await process_frame
    scene = load("res://Main.tscn") as PackedScene
    if not require(scene != null, "Main.tscn carga en Godot"):
        quit(1)
        return
    fresh_scene()
    await process_frame
    if not require(game.has_method("PilotSnapshot") and game.has_method("PilotOpenDay"), "Interfaz de prueba del piloto"):
        quit(1)
        return
    resources()
    require(not bool(game.call("PilotOpenDay", 7)) and at(1, "Explore"), "Día 7 inicialmente bloqueado")
    require(not bool(game.call("PilotOpenDay", 0)) and at(1, "Explore"), "Índice de día inválido no altera el estado")
    if not await day_one():
        finish()
        return
    for day in range(2, 8):
        if not await day_n(day):
            finish()
            return
    require(at(7, "Final"), "Semana completada en el día 7")
    require(not bool(game.call("PilotOpenDay", 8)) and at(7, "Final"), "El día 8 queda fuera del piloto")
    for day in range(1, 8):
        require(evidence_is_valid(day), "Artefacto curricular %d disponible al terminar" % day)
    fresh_scene()
    await process_frame
    require(at(7, "Final"), "El cierre semanal se conserva al volver a abrir")
    if capture_enabled:
        require(captures.size() == 7, "Siete capturas reales diferentes")
    finish()

func finish() -> void:
    print("PILOT_QA_TOTAL=%d PASS=%d FAIL=%d" % [checks, checks - failures, failures])
    quit(0 if failures == 0 else 1)
