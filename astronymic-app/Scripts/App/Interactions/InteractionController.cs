using Godot;
using System;
using System.Collections.Generic;

public partial class InteractionController : Node
{
	[Export] public float DragThreshold = 10.0f;

	private Camera3D _camera = null!;

	// Event notifying subscribers that the camera should orbit.
	public event Action<Vector2>? OrbitDragged;
	public event Action<Vector2>? PanDragged;
	public event Action<float>? ZoomRequested;

	public event Action<Node3D>? ObjectClicked;
	public event Action<Node3D>? ObjectDragStarted;

	// Mouse state
	private bool _isPanDragging = false;
	private bool _isLeftButtonHeld = false;
	private bool _mouseDragStarted = false;

	private Vector2 _mouseStartPosition;
	private Node3D? _mouseTarget;

	// Touch state
	private class TouchState
	{
		public Vector2 StartPosition;
		public Vector2 LastPosition;
		public Node3D? Target;
		public bool DragStarted;
		public bool WasMultiTouch;
	}

	private readonly Dictionary<int, TouchState> _activeTouches = new();

	private bool _touchGestureBlocked = false;

	public override void _Ready()
	{
		_camera = GetNode<Camera3D>("../CameraPivot/Camera3D");
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		HandleMouseInput(@event);
		HandleTouchInput(@event);
	}

	// -------------------------
	// Mouse input
	// -------------------------

	private void HandleMouseInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseButton)
		{
			// Left click: select or drag an object, or orbit.
			if (mouseButton.ButtonIndex == MouseButton.Left)
			{
				if (mouseButton.Pressed)
				{
					_isLeftButtonHeld = true;
					_mouseDragStarted = false;
					_mouseStartPosition = mouseButton.Position;
					_mouseTarget = GetObjectAtPosition(mouseButton.Position);
				}
				else
				{
					if (_isLeftButtonHeld && _mouseDragStarted && _mouseTarget is IDraggable draggable)
					{
						draggable.EndDrag();
					}

					if (_isLeftButtonHeld && !_mouseDragStarted && _mouseTarget != null)
					{
						ObjectClicked?.Invoke(_mouseTarget);
					}

					_isLeftButtonHeld = false;
					_mouseDragStarted = false;
					_mouseTarget = null;
				}
			}

			// Right click: pan.
			if (mouseButton.ButtonIndex == MouseButton.Right)
			{
				_isPanDragging = mouseButton.Pressed;
			}

			// Scroll wheel: zoom.
			if (mouseButton.Pressed)
			{
				if (mouseButton.ButtonIndex == MouseButton.WheelUp)
					ZoomRequested?.Invoke(1f);

				if (mouseButton.ButtonIndex == MouseButton.WheelDown)
					ZoomRequested?.Invoke(-1f);
			}
		}

		if (@event is InputEventMouseMotion motion)
		{
			if (_isLeftButtonHeld)
			{
				float distance = _mouseStartPosition.DistanceTo(motion.Position);

				if (!_mouseDragStarted && distance >= DragThreshold)
				{
					_mouseDragStarted = true;

					if (_mouseTarget is IDraggable draggable)
					{
						ObjectDragStarted?.Invoke(_mouseTarget);
						draggable.BeginDrag(_camera, motion.Position);
					}
				}

				if (_mouseDragStarted)
				{
					if (_mouseTarget is IDraggable draggable)
						draggable.UpdateDrag(_camera, motion.Position);
					else if (_mouseTarget == null)
						OrbitDragged?.Invoke(motion.Relative);
				}
			}

			if (_isPanDragging)
				PanDragged?.Invoke(motion.Relative);
		}
	}

	// -------------------------
	// Touch input
	// -------------------------

	private void HandleTouchInput(InputEvent @event)
	{
		if (@event is InputEventScreenTouch touch)
		{
			if (touch.Pressed)
			{
				TouchState newTouch = new TouchState
					{
						StartPosition = touch.Position,
						LastPosition = touch.Position,
						Target = GetObjectAtPosition(touch.Position),
						DragStarted = false
					};

				_activeTouches[touch.Index] = newTouch;

				// When a second finger is added, transition to multi-touch.
				if (_activeTouches.Count == 2)
				{
					_touchGestureBlocked = false;

					foreach (TouchState activeTouch in _activeTouches.Values)
					{
						activeTouch.WasMultiTouch = true;

						if (activeTouch.Target != null)
							_touchGestureBlocked = true;

						// End any active star drag.
						if (activeTouch.DragStarted && activeTouch.Target is IDraggable draggable)
						{
							draggable.EndDrag();
						}

						// Cancel the previous one-finger interaction.
						activeTouch.DragStarted = false;
						activeTouch.Target = null;
					}
				}
			}
			else
			{
				if (_activeTouches.TryGetValue(touch.Index, out TouchState? releasedTouch))
				{
					// End a drag on a draggable object.
					if (releasedTouch.DragStarted && releasedTouch.Target is IDraggable draggable)
					{
						draggable.EndDrag();
					}

					// A single-finger tap on an object.
					if (_activeTouches.Count == 1 && !_touchGestureBlocked && !releasedTouch.DragStarted && !releasedTouch.WasMultiTouch && releasedTouch.Target != null)
					{
						ObjectClicked?.Invoke(releasedTouch.Target);
					}
				}

				_activeTouches.Remove(touch.Index);

				// Re-establish the gesture baseline when one finger remains.
				if (_activeTouches.Count == 1)
				{
					foreach (TouchState remainingTouch in _activeTouches.Values)
					{
						remainingTouch.StartPosition = remainingTouch.LastPosition;
						remainingTouch.DragStarted = false;
					}

					_touchGestureBlocked = false;
				}
				else if (_activeTouches.Count == 0)
				{
					_touchGestureBlocked = false;
				}
			}
		}

		if (@event is InputEventScreenDrag drag)
		{
			if (!_activeTouches.TryGetValue(drag.Index, out TouchState? movingTouch))
				return;

			if (_touchGestureBlocked)
			{
				movingTouch.LastPosition = drag.Position;
				return;
			}

			// One-finger gesture.
			if (_activeTouches.Count == 1)
			{
				float distance = movingTouch.StartPosition.DistanceTo(drag.Position);

				if (!movingTouch.DragStarted && distance >= DragThreshold)
				{
					movingTouch.DragStarted = true;

					if (movingTouch.Target is IDraggable draggable)
					{
						ObjectDragStarted?.Invoke(movingTouch.Target);
						draggable.BeginDrag(_camera, drag.Position);
					}
				}

				if (movingTouch.DragStarted)
				{
					if (movingTouch.Target is IDraggable draggable)
						draggable.UpdateDrag(_camera, drag.Position);
					else if (movingTouch.Target == null)
						OrbitDragged?.Invoke(drag.Relative);
				}

				movingTouch.LastPosition = drag.Position;
			}

			// Two-finger gesture: pan and zoom.
			else if (_activeTouches.Count == 2)
			{
				Vector2 oldPosition1 = Vector2.Zero;
				Vector2 oldPosition2 = Vector2.Zero;

				int index = 0;

				foreach (TouchState activeTouch in _activeTouches.Values)
				{
					if (index == 0)
						oldPosition1 = activeTouch.LastPosition;
					else
						oldPosition2 = activeTouch.LastPosition;

					index++;
				}

				movingTouch.LastPosition = drag.Position;

				Vector2 newPosition1 = Vector2.Zero;
				Vector2 newPosition2 = Vector2.Zero;

				index = 0;

				foreach (TouchState activeTouch in _activeTouches.Values)
				{
					if (index == 0)
						newPosition1 = activeTouch.LastPosition;
					else
						newPosition2 = activeTouch.LastPosition;

					index++;
				}

				// Pan: movement of the midpoint.
				Vector2 oldCenter = (oldPosition1 + oldPosition2) / 2f;

				Vector2 newCenter = (newPosition1 + newPosition2) / 2f;

				Vector2 panDelta = newCenter - oldCenter;

				if (panDelta.LengthSquared() > 0f)
					PanDragged?.Invoke(panDelta);

				// Zoom: change in distance between the fingers.
				float oldDistance = oldPosition1.DistanceTo(oldPosition2);

				float newDistance = newPosition1.DistanceTo(newPosition2);

				float zoomDelta = newDistance - oldDistance;

				if (Mathf.Abs(zoomDelta) > 0.01f)
					ZoomRequested?.Invoke(zoomDelta);
			}
		}
	}

	// -------------------------
	// Object detection
	// -------------------------

	private Node3D? GetObjectAtPosition(Vector2 screenPosition)
	{
		Vector3 rayOrigin = _camera.ProjectRayOrigin(screenPosition);

		Vector3 rayDirection = _camera.ProjectRayNormal(screenPosition);

		Godot.PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(rayOrigin, rayOrigin + rayDirection * 1000f);

		Godot.Collections.Dictionary result = _camera.GetWorld3D().DirectSpaceState.IntersectRay(query);

		if (result.Count == 0)
			return null;

		Node? collider = result["collider"].AsGodotObject() as Node;

		while (collider != null)
		{
			if (collider is Node3D node3D && collider.IsInGroup("stars"))
			{
				return node3D;
			}
			collider = collider.GetParent();
		}

		return null;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
