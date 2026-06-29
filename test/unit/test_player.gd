extends GutTest

const PlayerScript = preload("res://player/player.gd")

func test_disabling_movement_zeroes_velocity():
    var p = PlayerScript.new()
    add_child_autofree(p)
    p.velocity = Vector2(50, 50)
    p.set_movement_enabled(false)
    assert_eq(p.velocity, Vector2.ZERO, "disabling movement should stop the player")
