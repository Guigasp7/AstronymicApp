using Godot;
using System;

public partial class Star : Node3D, IDraggable
{
	public Guid Id { get; private set; } = Guid.NewGuid();

	public const float Diameter = 1.0f;

	private bool _isDragging = false;
	private Vector3 _dragPlanePoint;
	private Vector3 _dragPlaneNormal;
	private Vector3 _dragOffset;

	public bool IsHighlighted { get; private set; } = false;

	private void GetCameraRay(Camera3D camera, Vector2 screenPosition, out Vector3 rayOrigin, out Vector3 rayDirection)
	{
		rayOrigin = camera.ProjectRayOrigin(screenPosition);
		rayDirection = camera.ProjectRayNormal(screenPosition);
	}

	public void BeginDrag(Camera3D camera, Vector2 screenPosition)
	{
		_dragPlanePoint = GlobalPosition;
		_dragPlaneNormal = camera.GlobalTransform.Basis.Z.Normalized();

		GetCameraRay(camera, screenPosition, out Vector3 rayOrigin, out Vector3 rayDirection);

		if (!TryGetPlaneIntersection(rayOrigin, rayDirection, out Vector3 intersection))
		{
			return;
		}

		_dragOffset = GlobalPosition - intersection;
		_isDragging = true;
	}

	public void UpdateDrag(Camera3D camera, Vector2 screenPosition)
	{
		if (!_isDragging)
			return;

		GetCameraRay(camera, screenPosition, out Vector3 rayOrigin, out Vector3 rayDirection);

		if (!TryGetPlaneIntersection(rayOrigin, rayDirection, out Vector3 intersection))
		{
			return;
		}

		GlobalPosition = intersection + _dragOffset;
	}

	public void EndDrag()
	{
		_isDragging = false;
	}

	private bool TryGetPlaneIntersection(Vector3 rayOrigin, Vector3 rayDirection, out Vector3 intersection)
	{
		float denominator = _dragPlaneNormal.Dot(rayDirection);

		if (Mathf.Abs(denominator) < 0.0001f)
		{
			intersection = Vector3.Zero;
			return false;
		}

		float distance = _dragPlaneNormal.Dot(_dragPlanePoint - rayOrigin) / denominator;

		intersection = rayOrigin + rayDirection * distance;

		return true;
	}

	public void SetHighlighted(bool highlighted)
	{
		IsHighlighted = highlighted;

		if (highlighted)
			GD.Print($"Star selected: {Name}");
		else
			GD.Print($"Star deselected: {Name}");
	}
}
