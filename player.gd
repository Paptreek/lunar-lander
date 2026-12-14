extends RigidBody2D

@export var thrust := 150.0

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	pass # Replace with function body.


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _physics_process(_delta):
	if Input.is_action_pressed("move_up"):
		var direction = self.rotation
		apply_central_force(Vector2.UP.rotated(direction) * thrust)
		
	if Input.is_action_pressed("rotate_left"):
		apply_torque(-6000)
	if Input.is_action_pressed("rotate_right"):
		apply_torque(6000)
