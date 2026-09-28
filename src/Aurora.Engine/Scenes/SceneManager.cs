using Microsoft.Xna.Framework;

namespace Aurora.Engine.Scenes;

public class SceneManager
{
    public IScene? ActiveScene { get; private set; }

    public void ChangeScene(IScene newScene)
    {
        ActiveScene?.Unload();

        ActiveScene = newScene;

        ActiveScene.Initialize();
        ActiveScene.Load();
    }

    public void Update(GameTime gameTime)
    {
        ActiveScene?.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        ActiveScene?.Draw(gameTime);
    }
}