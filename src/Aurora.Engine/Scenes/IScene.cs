using Microsoft.Xna.Framework;

namespace Aurora.Engine.Scenes;

public interface IScene
{
    void Initialize();
    void Load();
    void Unload();
    void Update(GameTime gameTime);
    void Draw(GameTime gameTime);
}
