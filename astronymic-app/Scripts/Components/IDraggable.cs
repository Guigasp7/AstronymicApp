using Godot;

public interface IDraggable
{
    void BeginDrag(Camera3D camera, Vector2 screenPosition);

    void UpdateDrag(Camera3D camera, Vector2 screenPosition);

    void EndDrag();
}