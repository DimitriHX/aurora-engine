using System;
using System.IO;
using Aurora.Engine.Scenes;
using Aurora.Game.Composition;
using Aurora.Game.Scenes;
using Microsoft.Xna.Framework;

namespace Aurora.Game;

public class GameRoot : Microsoft.Xna.Framework.Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly SceneManager _sceneManager;
    private readonly GameConfig _config;
    private ServiceRegistry? _services;

    public GameRoot()
    {
        _graphics = new GraphicsDeviceManager(this);
        _sceneManager = new SceneManager();

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = "Aurora Engine";

        string configPath = Path.Combine(AppContext.BaseDirectory, "Content", "game.json");
        _config = File.Exists(configPath)
            ? GameConfig.Load(configPath)
            : File.Exists("Content/game.json")
                ? GameConfig.Load("Content/game.json")
                : new GameConfig();

        _graphics.PreferredBackBufferWidth = _config.Viewport.Width;
        _graphics.PreferredBackBufferHeight = _config.Viewport.Height;

        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1d / 60d);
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
