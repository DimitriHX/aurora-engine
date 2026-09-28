using Microsoft.Xna.Framework;
using SysVector2 = System.Numerics.Vector2;

namespace Aurora.Engine.Extensions;

public static class VectorExtensions
{
    public static SysVector2 ToNumerics(this Vector2 v) => new(v.X, v.Y);
    public static Vector2 ToXna(this SysVector2 v) => new(v.X, v.Y);
}
