using Microsoft.Xna.Framework;

namespace Aurora.Engine.Components;

public class MovementComponent
{
    public Vector2 Velocity;
    public Vector2 TargetPosition;
    public float Speed = 128f;
    public bool IsMoving;

    // Campos para giro in situ y retardo de movimiento
    public float PressDuration;
    public float MovementDelayThreshold = 0.15f; // 150ms por defecto
    public Entities.Direction? LastInputDirection;
}
