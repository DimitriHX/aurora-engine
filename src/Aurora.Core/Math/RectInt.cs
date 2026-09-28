namespace Aurora.Core.Math;

public readonly record struct RectInt(int X, int Y, int Width, int Height)
{
    public static readonly RectInt Empty = new(0, 0, 0, 0);

    public int Left => X;
    public int Top => Y;
    public int Right => X + Width;
    public int Bottom => Y + Height;

    public bool Contains(int px, int py) =>
        px >= Left && px < Right && py >= Top && py < Bottom;

    public bool Intersects(RectInt other) =>
        other.Left < Right && Left < other.Right &&
        other.Top < Bottom && Top < other.Bottom;
}
