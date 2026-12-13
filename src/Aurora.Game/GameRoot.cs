using System;
using System.IO;
using Aurora.Engine.Scenes;
using Aurora.Game.Composition;
using Aurora.Game.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Aurora.Game;

public class GameRoot : Microsoft.Xna.Framework.Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly SceneManager _sceneManager;
    private readonly GameConfig _config;
    private ServiceRegistry? _services;
    private int _targetFps = 30;

    public GameRoot()
    {
        _graphics = new GraphicsDeviceManager(this);
        _sceneManager = new SceneManager();

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = "Aurora Engine [30 FPS]";

        string configPath = Path.Combine(AppContext.BaseDirectory, "Content", "game.json");
        _config = File.Exists(configPath)
            ? GameConfig.Load(configPath)
            : File.Exists("Content/game.json")
                ? GameConfig.Load("Content/game.json")
                : new GameConfig();

        _graphics.PreferredBackBufferWidth = _config.Viewport.Width;
        _graphics.PreferredBackBufferHeight = _config.Viewport.Height;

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
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _services = new ServiceRegistry(Content, GraphicsDevice, _config);
        _sceneManager.ChangeScene(new WorldScene(_services));
    }

    protected override void Update(GameTime gameTime)
    {
        if (_services != null)
        {
            _services.Input.Update();

            if (_services.Input.ExitRequested())
            {
                Exit();
            }
            // Teclas para cambiar el límite de fotogramas (FPS) en tiempo real
            if (_services.Input.KeyPressed(Keys.F1))
            {
                SetTargetFps(30);
            }
            else if (_services.Input.KeyPressed(Keys.F2))
            {
                SetTargetFps(60);
            }
            else if (_services.Input.KeyPressed(Keys.F3))
            {
                SetTargetFps(0); // Ilimitados / Desbloqueado
            }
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
