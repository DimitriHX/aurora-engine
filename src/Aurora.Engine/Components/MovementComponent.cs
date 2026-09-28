using Microsoft.Xna.Framework;

namespace Aurora.Engine.Components;

public class MovementComponent
{
    public Vector2 Velocity { get; set; }
    public Vector2 TargetPosition { get; set; }
    public float Speed { get; set; } = 128f;
    public bool IsMoving { get; set; }
}
