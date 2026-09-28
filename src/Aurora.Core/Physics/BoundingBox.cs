using System.Numerics;
using Aurora.Core.Math;

namespace Aurora.Core.Physics;

public readonly struct BoundingBox : IEquatable<BoundingBox>
{
    public int Width { get; }
    public int Height { get; }

    public BoundingBox(int width, int height)
    {
        if (width < 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Width cannot be negative.");
        if (height < 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Height cannot be negative.");

        Width = width;
        Height = height;
    }

    public RectInt GetBounds(float positionX, float positionY)
    {
        return new RectInt((int)positionX, (int)positionY, Width, Height);
    }

    public RectInt GetBounds(Vector2 position)
    {
        return new RectInt((int)position.X, (int)position.Y, Width, Height);
    }

    public bool Equals(BoundingBox other) => Width == other.Width && Height == other.Height;
    public override bool Equals(object? obj) => obj is BoundingBox other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Width, Height);
    public static bool operator ==(BoundingBox left, BoundingBox right) => left.Equals(right);
    public static bool operator !=(BoundingBox left, BoundingBox right) => !left.Equals(right);
}
