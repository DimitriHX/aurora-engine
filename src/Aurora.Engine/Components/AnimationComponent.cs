using Aurora.Core;
using Microsoft.Xna.Framework;

namespace Aurora.Engine.Components;

public class AnimationComponent
{
    public int FrameWidth { get; set; }
    public int FrameHeight { get; set; }
    public int CurrentFrame { get; set; }
    public int FrameCount { get; set; }
    public float FrameTime { get; set; } = 0.15f;
    public float Timer { get; set; }
    public Rectangle SourceRectangle { get; set; }
    public Direction Direction { get; set; } = Direction.Down;
    public bool IsMoving { get; set; }
}