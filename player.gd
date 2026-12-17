extends RigidBody2D

@export var thrust := 15.0
@export var turn_speed := 5500.0
# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	apply_central_impulse(Vector2.RIGHT * 100)


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _physics_process(_delta):
	if Input.is_action_pressed("move_up"):
		var direction = self.rotation
		apply_central_force(Vector2.UP.rotated(direction) * thrust)
		
	if Input.is_action_pressed("rotate_left"):
		apply_torque(-turn_speed)
	if Input.is_action_pressed("rotate_right"):
		apply_torque(turn_speed)
