using Microsoft.Xna.Framework.Input;

namespace Aurora.Engine.Input;

public interface IInputState
{
    bool IsKeyDown(Keys key);
}

public interface IInputSource
{
    IInputState GetCurrentState();
}

public class DefaultKeyboardSource : IInputSource
{
    public IInputState GetCurrentState() => new MonoGameKeyboardState(Keyboard.GetState());
}

public readonly struct MonoGameKeyboardState : IInputState
{
    private readonly KeyboardState _state;

    public MonoGameKeyboardState(KeyboardState state)
    {
        _state = state;
    }

    public bool IsKeyDown(Keys key) => _state.IsKeyDown(key);
}
