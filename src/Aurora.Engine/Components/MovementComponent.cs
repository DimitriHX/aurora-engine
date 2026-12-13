using Microsoft.Xna.Framework;

namespace Aurora.Engine.Components;

public class MovementComponent
{
    public Vector2 Velocity { get; set; }
    public Vector2 TargetPosition { get; set; }
    public float Speed { get; set; } = 128f;
    public bool IsMoving { get; set; }

    // Campos para giro in situ y retardo de movimiento
    public float PressDuration { get; set; }
    public float MovementDelayThreshold { get; set; } = 0.15f; // 150ms por defecto
    public Entities.Direction? LastInputDirection { get; set; }
}
