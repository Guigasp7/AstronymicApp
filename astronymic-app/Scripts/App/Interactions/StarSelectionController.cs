using Godot;

public partial class StarSelectionController : Node
{
	private InteractionController _interactionController = null!;
	private CameraPivot _cameraPivot = null!;

	private Star? _selectedStar = null;

	public override void _Ready()
	{
		_interactionController =
			GetNode<InteractionController>("../InteractionController");

		_cameraPivot =
			GetNode<CameraPivot>("../CameraPivot");

		_interactionController.ObjectClicked += OnObjectClicked;
		_interactionController.ObjectDragStarted += OnObjectDragStarted;
	}

	private void OnObjectClicked(Node3D target)
	{
		if (target is not Star star)
			return;

		SelectStar(star);
		_cameraPivot.FocusOn(star);
	}

	private void OnObjectDragStarted(Node3D target)
	{
		if (target is not Star star)
			return;

		SelectStar(star);
	}

	private void SelectStar(Star star)
	{
		if (_selectedStar == star)
			return;

		_selectedStar?.SetHighlighted(false);
		_selectedStar = star;
		_selectedStar.SetHighlighted(true);
	}

	public override void _ExitTree()
	{
		_interactionController.ObjectClicked -= OnObjectClicked;
		_interactionController.ObjectDragStarted -= OnObjectDragStarted;
	}
}
