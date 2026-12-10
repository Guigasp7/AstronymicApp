using Godot;
using System;

public partial class CameraInputBridge : Node
{
	private InteractionController _interactionController = null!;
	private CameraPivot _cameraPivot = null!;

	public override void _Ready()
	{
		_interactionController = GetNode<InteractionController>("../InteractionController");

		_cameraPivot = GetNode<CameraPivot>("../CameraPivot");

		// Connect input events to camera methods.
		_interactionController.OrbitDragged += OnOrbitDragged;
		_interactionController.PanDragged += OnPanDragged;
		_interactionController.ZoomRequested += OnZoomRequested;
	}

	private void OnOrbitDragged(Vector2 delta)
	{
		_cameraPivot.Orbit(delta);
	}

	private void OnPanDragged(Vector2 delta)
	{
		_cameraPivot.Pan(delta);
	}

	private void OnZoomRequested(float amount)
	{
		_cameraPivot.Zoom(amount);
	}

	public override void _ExitTree()
	{
		// Unsubscribe when the bridge leaves the scene.
		_interactionController.OrbitDragged -= OnOrbitDragged;
		_interactionController.PanDragged -= OnPanDragged;
		_interactionController.ZoomRequested -= OnZoomRequested;
	}
}
