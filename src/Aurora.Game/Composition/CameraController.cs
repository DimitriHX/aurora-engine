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

    public void CenterOn(SysVector2 targetPosition, float tileSize = 0f)
    {
        float px = (int)targetPosition.X;
        float py = (int)targetPosition.Y;

        _camera.Position = new Vector2(px, py) + new Vector2(tileSize * 0.5f);
    }
}
