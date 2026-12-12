extends SceneTree

func _initialize() -> void:
    call_deferred("_run")

func _run() -> void:
    var scene := load("res://tools/LabSmoke.tscn") as PackedScene
    if scene == null:
        push_error("No se pudo cargar LabSmoke.tscn")
        quit(2)
        return
    var node := scene.instantiate()
    root.add_child(node)
    var ok: bool = node.call("RunAll")
    print("LAB_SMOKE_RESULT: ", "OK" if ok else "FAILED")
    quit(0 if ok else 1)
