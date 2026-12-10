extends RigidBody2D


# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	pass # Replace with function body.


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _physics_process(delta):
	if Input.is_action_pressed("move_up"):
		#print("Up input has been detected.")
		apply_force(Vector2(0, -1), Vector2(10000, 0))
		
	
