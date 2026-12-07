using Godot;
using System;
using System.Linq;

[Tool]
public partial class LevelBuilder : Line2D
{
	[ExportToolButton("Generate Terrain")]
	private Callable GenerateTerrainButton => Callable.From(GenerateTerrain);
	[ExportToolButton("Clear Points")]
	private Callable ClearPointsButton => Callable.From(ClearPoints);

	[ExportCategory("Critical Nodes")]
	[Export] private Polygon2D _fillNode;
	[Export] private StaticBody2D _collisionBodyNode;
	[Export] private CollisionPolygon2D _collisionShapeBody;
	
	[ExportCategory("Variables")]
	[Export] private bool _visibleCollision;
	[Export] private bool _useTextures;
	[Export] private bool _closedTerrain;
	
	[ExportCategory("Textures")]
	[Export] private Texture2D _edgeTexture;
	[Export] private Texture2D _bodyTexture;
	
	[ExportCategory("Colors")]
	[Export] private Color _edgeColor;
	[Export] private Color _bodyColor;

	private Collidable2DShape _shapeBody;
	private bool _loggedNullWarning;
	
	public struct Collidable2DShape
	{
		public Polygon2D Shape;
		public StaticBody2D CollisionBody;
		public CollisionPolygon2D CollisionShape;
		public Line2D Outline;
	}
	
	// Called when the node enters the scene tree for the first time.
	// Because [Tool] is added at the top of the class file _Ready is called every frame.
	public override void _Ready()
	{
		PrepareBody();
		GenerateTerrain();
	}

	private void PrepareBody()
	{
		_shapeBody = new Collidable2DShape
		{
			Shape = _fillNode,
			Outline = this,
			CollisionBody = _collisionBodyNode,
			CollisionShape = _collisionShapeBody
		};

		if (_shapeBody.Shape == null || _shapeBody.CollisionShape == null || _shapeBody.CollisionBody == null)
		{
			if (!_loggedNullWarning)
			{
				GD.PrintErr("TerrainBuilder: One of the critical Nodes is null!");
				_loggedNullWarning = true;
			}
			return;
		}


		
		// Body Setup
		_shapeBody.Shape.TextureRepeat = TextureRepeatEnum.Enabled;
		if (_useTextures && _bodyTexture != null)
		{
			_shapeBody.Shape.Texture = _bodyTexture;
			_shapeBody.Shape.Color = Colors.White;
		}
		else
		{
			_shapeBody.Shape.Texture = null;
			_shapeBody.Shape.Color = _bodyColor;
		}

		// OutLine Setup
		_shapeBody.Outline.TextureRepeat = TextureRepeatEnum.Enabled;
		_shapeBody.Outline.TextureMode = LineTextureMode.Tile;
		_shapeBody.Outline.Closed = _closedTerrain;
		if (_useTextures && _edgeTexture != null)
		{
			_shapeBody.Outline.Texture = _edgeTexture;
			_shapeBody.Outline.DefaultColor = Colors.White;
		}
		else
		{
			_shapeBody.Outline.Texture = null;
			_shapeBody.Outline.DefaultColor = _edgeColor;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (!Engine.IsEditorHint())
		{
			return;
		}
		GenerateTerrain();
	}

	private void ClearPoints()
	{
		_shapeBody.Shape.Polygon = [];
		_shapeBody.CollisionShape.Polygon = [];
		_shapeBody.Outline.Points = [];
	}

	private void GenerateTerrain()
	{
		PrepareBody();

		if (_shapeBody.Shape == null || _shapeBody.Outline == null || _shapeBody.CollisionShape == null)
			return;

		if (Points == null || Points.Length < 3)
		{
			_shapeBody.Shape.Polygon = [];
			_shapeBody.CollisionShape.Polygon = [];
			return;
		}
		
		_shapeBody.Shape.Polygon = Points;
		_shapeBody.CollisionShape.Polygon = Points;
		_shapeBody.CollisionShape.Visible = _visibleCollision;
	}
}
