using System;
using Microsoft.Xna.Framework;

namespace Aurora.Engine.Camera;

public class Camera2D
{
    private float _zoom = 1f;

    public Vector2 Position { get; set; } = Vector2.Zero;
    public Vector2 ViewportSize { get; set; } = new(1280f, 720f);

    public float ViewportWidth
    {
        get => ViewportSize.X;
        set => ViewportSize = new Vector2(value, ViewportSize.Y);
    }

    public float ViewportHeight
    {
        get => ViewportSize.Y;
        set => ViewportSize = new Vector2(ViewportSize.X, value);
    }

    public float Zoom
    {
        get => _zoom;
        set => _zoom = value <= 0f ? 0.001f : value;
    }

    public Matrix Transform
    {
        get
        {
            float cx = (float)Math.Round(-Position.X * Zoom + ViewportSize.X / 2f);
            float cy = (float)Math.Round(-Position.Y * Zoom + ViewportSize.Y / 2f);

            return Matrix.CreateScale(Zoom, Zoom, 1f) *
                   Matrix.CreateTranslation(cx, cy, 0f);
        }
    }

    public Camera2D(Vector2? viewportSize = null, float zoom = 1f)
    {
        if (viewportSize.HasValue)
        {
            ViewportSize = viewportSize.Value;
        }
        Zoom = zoom;
    }

    public void ConfigureView(int tilesX, int tilesY, int tileSize)
    {
        float scaleX = ViewportSize.X / (tilesX * tileSize);
        float scaleY = ViewportSize.Y / (tilesY * tileSize);
        Zoom = Math.Min(scaleX, scaleY);
    }
}