namespace Aurora.Engine.Input;

public interface IInputService
{
    void Update();
    bool Up();
    bool Down();
    bool Left();
    bool Right();
    bool UpPressed();
    bool DownPressed();
    bool LeftPressed();
    bool RightPressed();
    bool ExitRequested();
}
