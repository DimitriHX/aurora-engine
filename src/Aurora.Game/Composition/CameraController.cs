using Aurora.Engine.Camera;
using Microsoft.Xna.Framework;
using SysVector2 = System.Numerics.Vector2;

namespace Aurora.Game.Composition;

public class CameraController
{
    private readonly Camera2D _camera;
    private readonly ViewportConfig _viewport;

    public CameraController(Camera2D camera, ViewportConfig viewport)
    {
        _camera = camera;
        _viewport = viewport;
    }

    public void CenterOn(SysVector2 targetPosition)
    {
        Vector2 halfViewport = new(
            _viewport.Width * 0.5f,
            _viewport.Height * 0.5f
        );

        _camera.Position = (Vector2)targetPosition - halfViewport;
    }
}
