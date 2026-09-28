using System;
using Aurora.Core;
using Aurora.Engine.Input;

namespace Aurora.Engine.Systems;

public class PlayerControllerSystem
{
    private readonly IInputService _input;

    private static readonly (Func<IInputService, bool> IsPressed, Func<IInputService, bool> IsDown, Direction Direction)[] Bindings =
    [
        (i => i.LeftPressed(), i => i.Left(), Direction.Left),
        (i => i.RightPressed(), i => i.Right(), Direction.Right),
        (i => i.UpPressed(), i => i.Up(), Direction.Up),
        (i => i.DownPressed(), i => i.Down(), Direction.Down),
    ];

    public PlayerControllerSystem(IInputService input)
    {
        _input = input;
    }

    public bool TryGetMovementDirection(out Direction direction)
    {
        // Priority 1: Newly pressed keys
        foreach (var (isPressed, _, dir) in Bindings)
        {
            if (isPressed(_input))
            {
                direction = dir;
                return true;
            }
        }

        // Priority 2: Keys held down
        foreach (var (_, isDown, dir) in Bindings)
        {
            if (isDown(_input))
            {
                direction = dir;
                return true;
            }
        }

        direction = Direction.Down;
        return false;
    }
}
