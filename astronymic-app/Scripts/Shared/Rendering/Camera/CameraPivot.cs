using Godot;
using System;

public partial class CameraPivot : Node3D
{
	[Export] public float OrbitSensitivity = 0.005f;
	[Export] public float PanSensitivity = 0.002f;
	[Export] public float ZoomSensitivity = 0.01f;

	[Export] public float MinZoom = 2.0f;
	[Export] public float MaxZoom = 100.0f;

	[Export] public bool PreventCameraFlip = true;

	[Export] public float FocusTransitionDuration = 2.0f;

	private Vector3 _focusStartPosition;
	private Vector3 _focusTargetPosition;
	private float _focusElapsedTime = 0.0f;
	private bool _isFocusing = false;

	private Camera3D _camera = null!;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_camera = GetNode<Camera3D>("Camera3D");
	}

	// -------------------------
	// Orbit
	// -------------------------

	public void Orbit(Vector2 delta)
	{
		Vector3 rotation = Rotation;
		rotation.Y -= delta.X * OrbitSensitivity;
		rotation.X -= delta.Y * OrbitSensitivity;

		// Prevent the camera from flipping upside down.
		if (PreventCameraFlip)
		{
			rotation.X = Mathf.Clamp(rotation.X, -Mathf.Pi / 2f + 0.05f, Mathf.Pi / 2f - 0.05f);
		}
		Rotation = rotation;
	}

	// -------------------------
	// Pan
	// -------------------------

	public void Pan(Vector2 delta)
	{
		float distance = _camera.Position.Length();
		float sensitivity = distance * PanSensitivity;
		Vector3 right = _camera.GlobalBasis.X;
		Vector3 up = _camera.GlobalBasis.Y;
		GlobalPosition += -right * delta.X * sensitivity + up * delta.Y * sensitivity;
	}

	// -------------------------
	// Zoom
	// -------------------------

	public void Zoom(float amount)
	{
		// Mouse wheel sends small values (+1 or -1).
		// Pinch gestures send pixel-distance changes.
		float zoomAmount = Mathf.Abs(amount) <= 1f ? amount * 0.5f : amount * ZoomSensitivity;

		Vector3 cameraPosition = _camera.Position;
		cameraPosition.Z -= zoomAmount;
		cameraPosition.Z = Mathf.Clamp(cameraPosition.Z, MinZoom, MaxZoom);
		_camera.Position = cameraPosition;
	}

	// -------------------------
	// Focus
	// -------------------------

	public void FocusOn(Node3D target)
	{
		_focusStartPosition = GlobalPosition;
		_focusTargetPosition = target.GlobalPosition;
		_focusElapsedTime = 0.0f;
		_isFocusing = true;
	}

	private void UpdateFocusTransition(float delta)
	{
		_focusElapsedTime += delta;

		float progress = Mathf.Clamp(
			_focusElapsedTime / FocusTransitionDuration,
			0.0f,
			1.0f
		);

		float easedProgress = CalculateEasedProgress(progress);

		GlobalPosition = _focusStartPosition.Lerp(
			_focusTargetPosition,
			easedProgress
		);

		if (progress >= 1.0f)
			CompleteFocusTransition();
	}

	private float CalculateEasedProgress(float progress)
	{
		if (progress < 0.5f)
			return 4.0f * progress * progress * progress;

		float inverseProgress = -2.0f * progress + 2.0f;

		return 1.0f -
			(inverseProgress * inverseProgress * inverseProgress) / 2.0f;
	}

	private void CompleteFocusTransition()
	{
		GlobalPosition = _focusTargetPosition;
		_isFocusing = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (!_isFocusing)
			return;

		UpdateFocusTransition((float)delta);
	}
}
