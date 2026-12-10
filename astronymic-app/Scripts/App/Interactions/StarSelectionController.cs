using Godot;
using System;

public partial class StarSelectionController : Node
{
	private InteractionController _interactionController = null!;
	private CameraPivot _cameraPivot = null!;

	public override void _Ready()
	{
		_interactionController = GetNode<InteractionController>("../InteractionController");
		_cameraPivot = GetNode<CameraPivot>("../CameraPivot");
		_interactionController.ObjectClicked += OnObjectClicked;
	}

	private void OnObjectClicked(Node3D target)
	{
		_cameraPivot.FocusOn(target);
	}

	public override void _ExitTree()
	{
		_interactionController.ObjectClicked -= OnObjectClicked;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
