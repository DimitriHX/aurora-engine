using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Aurora.Engine.Input;
using Aurora.Engine.Camera;
using System;
using Aurora.Engine.Scenes;
using Aurora.Game.Scenes;
using Aurora.Engine.Assets;

using Microsoft.Xna.Framework.Input;

namespace Aurora.Game;

// debido a problemas de compatibilidad asignar la ruta completa de tip Game
public class GameRoot : Microsoft.Xna.Framework.Game
{
    private readonly GraphicsDeviceManager _graphics;
    
    private SpriteBatch _spriteBatch = null;
    private InputManager _input = null;
    private Camera2D _camera = null;
    private SceneManager _sceneManager = null;
    private AssetManager _assets = null!;
    private int _targetFps = 30;

    public GameRoot()
    {
        _graphics = new GraphicsDeviceManager(this);

        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;

        // Configurar 30 FPS iniciales directamente sin aplicar cambios al dispositivo antes de su creación
        IsFixedTimeStep = true;
        _graphics.SynchronizeWithVerticalRetrace = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1d / 30d);
    }

    public void SetTargetFps(int fps)
    {
        _targetFps = fps;
        if (fps <= 0)
        {
            IsFixedTimeStep = false;
            _graphics.SynchronizeWithVerticalRetrace = false;
            if (GraphicsDevice != null)
                _graphics.ApplyChanges();
            Window.Title = "Aurora Engine [Unlocked FPS]";
        }
        else
        {
            IsFixedTimeStep = true;
            _graphics.SynchronizeWithVerticalRetrace = true;
            TargetElapsedTime = TimeSpan.FromSeconds(1d / fps);
            if (GraphicsDevice != null)
                _graphics.ApplyChanges();
            Window.Title = $"Aurora Engine [{fps} FPS]";
        }
    }

    protected override void Initialize()
    {
        _input = new InputManager();

        _camera = new Camera2D();

        _sceneManager = new SceneManager();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _assets = new AssetManager(Content);

        _sceneManager.ChangeScene(
            new WorldScene(
                _spriteBatch,
                _input,
                _camera,
                _assets
            )
        );
    }


    protected override void Update(GameTime gameTime)
    {
        _input.Update();

        if (_input.ExitRequested())
            Exit();

        // Teclas para cambiar el límite de fotogramas (FPS) en tiempo real
        if (_input.KeyPressed(Keys.F1))
        {
            SetTargetFps(30);
        }
        else if (_input.KeyPressed(Keys.F2))
        {
            SetTargetFps(60);
        }
        else if (_input.KeyPressed(Keys.F3))
        {
            SetTargetFps(0); // Ilimitados / Desbloqueado
        }

        _sceneManager.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(20, 20, 30));

        _sceneManager.Draw(gameTime);

        base.Draw(gameTime);
    }
}
