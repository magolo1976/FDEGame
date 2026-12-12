extends SceneTree

# Captura auténtica del viewport de Main.tscn.
# Godot .NET debe compilar el proyecto C# antes de ejecutar este script.
# godot --path prototype --script res://tools/Capture.gd -- --day=1 --output=/tmp/fde-day01.png

func _initialize() -> void:
    call_deferred("_capture")

func _capture() -> void:
    var day := 1
    var output := "user://captura_fde.png"
    for arg in OS.get_cmdline_user_args():
        if arg.begins_with("--day="):
            day = int(arg.trim_prefix("--day="))
        elif arg.begins_with("--output="):
            output = arg.trim_prefix("--output=")
    if day < 1 or day > 7:
        push_error("El día debe estar entre 1 y 7")
        quit(2)
        return
    var scene := load("res://Main.tscn") as PackedScene
    if scene == null:
        push_error("No se pudo cargar Main.tscn")
        quit(2)
        return
    var main := scene.instantiate()
    root.add_child(main)
    current_scene = main
    main.call("PreviewDayForScreenshot", day)
    await process_frame
    await process_frame
    await RenderingServer.frame_post_draw
    var img := root.get_texture().get_image()
    var err := img.save_png(output)
    if err != OK:
        push_error("Error guardando captura: " + str(err))
        quit(3)
        return
    print("CAPTURA_REAL_DIA_%02d: %s" % [day, ProjectSettings.globalize_path(output)])
    quit(0)
