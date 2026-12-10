extends SceneTree

# Run with Godot .NET (graphical rendering available):
# godot --path prototype --script res://tools/Capture.gd
# This script loads the actual Main.tscn and captures its rendered viewport.
# Do NOT use --headless: screenshot requires a rendering backend.
func _initialize() -> void:
    call_deferred("_capture")

func _capture() -> void:
    var scene := load("res://Main.tscn") as PackedScene
    if scene == null:
        push_error("No se pudo cargar Main.tscn")
        quit(1)
        return
    var main := scene.instantiate()
    root.add_child(main)
    current_scene = main
    await process_frame
    await process_frame
    await process_frame
    var img := root.get_texture().get_image()
    var path := "user://captura_fase_05.png"
    var err := img.save_png(path)
    if err != OK:
        push_error("Error guardando captura: " + str(err))
        quit(1)
        return
    print("CAPTURA_REAL: ", ProjectSettings.globalize_path(path))
    quit()
