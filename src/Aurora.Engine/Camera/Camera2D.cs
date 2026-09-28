using Microsoft.Xna.Framework;

namespace Aurora.Engine.Camera;

public class Camera2D
{
    private float _zoom = 1f;

    public Vector2 Position { get; set; } = Vector2.Zero;
    public Vector2 ViewportSize { get; set; } = Vector2.Zero;

    public float Zoom
    {
        get => _zoom;
        set => _zoom = value <= 0f ? 0.001f : value;
    }

    public Matrix Transform =>
        Matrix.CreateTranslation(
            -(int)Position.X,
            -(int)Position.Y,
            0f
        ) * Matrix.CreateScale(Zoom, Zoom, 1f);

    public Camera2D(Vector2? viewportSize = null, float zoom = 1f)
    {
        ViewportSize = viewportSize ?? Vector2.Zero;
        Zoom = zoom;
    }
}