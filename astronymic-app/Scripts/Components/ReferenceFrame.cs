using Godot;
using System;

public partial class ReferenceFrame
{
	public Quaternion Rotation { get; private set; } = Quaternion.Identity;
	public Vector3 Right => Rotation * Vector3.Right;
	public Vector3 Up => Rotation * Vector3.Up;
	public Vector3 Forward => Rotation * Vector3.Forward;

	public void SetRotation(Quaternion rotation)
	{
		Rotation = rotation.Normalized();
	}
}
