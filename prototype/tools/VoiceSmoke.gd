extends SceneTree

func _initialize() -> void:
    call_deferred("_check")

func _check() -> void:
    var player := AudioStreamPlayer.new()
    root.add_child(player)
    for day in range(1, 8):
        var path := "res://audio/day%02d.ogg" % day
        var clip := load(path) as AudioStreamOggVorbis
        if clip == null or clip.get_length() < 15.0 or clip.get_length() > 40.0:
            push_error("Missing or unusable ECO recording: " + path)
            quit(1)
            return
        if clip.loop:
            push_error("ECO recording unexpectedly loops: " + path)
            quit(1)
            return
        player.stream = clip
        player.play()
        await process_frame
        if not player.playing:
            push_error("Could not start ECO recording: " + path)
            quit(1)
            return
        player.stop()
        print("PASS voice %02d %.2fs: import, start, stop" % [day, clip.get_length()])
    quit(0)
