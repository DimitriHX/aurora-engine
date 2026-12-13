using Aurora.Engine.Assets;
using Aurora.Engine.Camera;
using Aurora.Engine.Input;
using Aurora.Engine.Physics;
using Aurora.Engine.Rendering;
using Aurora.Engine.Systems;
using Aurora.Engine.Tilemaps;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Aurora.Game.Composition;

public class ServiceRegistry
{
    public GameConfig Config { get; }
    public AssetManager Assets { get; }
    public InputManager Input { get; }
    public Camera2D Camera { get; }
    public CameraController CameraController { get; }
    public CollisionSystem CollisionSystem { get; }
    public MovementSystem MovementSystem { get; }
    public AnimationSystem AnimationSystem { get; }
    public PlayerControllerSystem PlayerController { get; }
    public TileRenderer TileRenderer { get; }
    public EntityRenderer EntityRenderer { get; }
    public MapBootstrap MapBootstrap { get; }
    public PlayerFactory PlayerFactory { get; }
    public SpriteBatch SpriteBatch { get; }

    public ServiceRegistry(
        ContentManager content,
        GraphicsDevice graphicsDevice,
        GameConfig config)
    {
        Config = config;
        SpriteBatch = new SpriteBatch(graphicsDevice);
        Assets = new AssetManager(content);
        Input = new InputManager();
        Camera = new Camera2D(new Vector2(config.Viewport.Width, config.Viewport.Height));
        CameraController = new CameraController(Camera, config.Viewport);
        CollisionSystem = new CollisionSystem();
        MovementSystem = new MovementSystem(CollisionSystem);
        AnimationSystem = new AnimationSystem();
        PlayerController = new PlayerControllerSystem(Input);
        TileRenderer = new TileRenderer(SpriteBatch);
        EntityRenderer = new EntityRenderer(SpriteBatch);
        MapBootstrap = new MapBootstrap(Assets, config);
        PlayerFactory = new PlayerFactory(Assets);
    }
}
