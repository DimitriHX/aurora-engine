using System.Collections.Generic;
using Aurora.Core;
using Aurora.Engine.Components;
using Aurora.Engine.Entities;
using Aurora.Engine.Scenes;
using Aurora.Engine.Tilemaps;
using Aurora.Game.Composition;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Aurora.Game.Scenes;

public class WorldScene : Scene
{
    private readonly ServiceRegistry _services;
    private readonly List<SpriteEntity> _entities = [];
    private readonly List<TileLayer> _layers = [];

    private TileMapResource _world = null!;
    private SpriteEntity _player = null!;

    public WorldScene(ServiceRegistry services)
    {
        _services = services;
    }

    public override void Load()
    {
        _world = _services.MapBootstrap.Load();

        TileMap map = _world.Map;
        foreach (string layerName in _services.Config.Layers)
        {
            TileLayer? layer = map.GetLayer(layerName);
            if (layer != null)
            {
                _layers.Add(layer);
            }
        }

        _player = _services.PlayerFactory.Create(
            _services.Config.Player,
            map.TileSize
        );
        _entities.Add(_player);

        _services.CameraController.CenterOn(_player.Transform.Position);
    }

    public override void Update(GameTime gameTime)
    {
        _services.MovementSystem.Update(_player, gameTime);

        MovementComponent? movement = _player.GetComponent<MovementComponent>();
        AnimationComponent? animation = _player.GetComponent<AnimationComponent>();

        if (movement != null && !movement.IsMoving &&
            _services.PlayerController.TryGetMovementDirection(out Direction direction))
        {
            if (animation != null)
            {
                animation.Direction = direction;
            }

            _services.MovementSystem.TryStartMove(_player, _world.Map, direction);
        }

        if (animation != null && movement != null)
        {
            animation.IsMoving = movement.IsMoving;
        }

        if (animation != null)
        {
            _services.AnimationSystem.Update(_player, gameTime);
        }

        _services.CameraController.CenterOn(_player.Transform.Position);
    }

    public override void Draw(GameTime gameTime)
    {
        _services.SpriteBatch.Begin(
            samplerState: SamplerState.PointClamp,
            transformMatrix: _services.Camera.Transform
        );

        // Draw layers before entities
        for (int i = 0; i < _layers.Count - 1; i++)
        {
            _services.TileRenderer.DrawLayer(_world, _layers[i]);
        }

        _services.EntityRenderer.Draw(
            _entities,
            new Vector2(_world.Map.TileSize)
        );

        // Draw top layer
        if (_layers.Count > 0)
        {
            _services.TileRenderer.DrawLayer(_world, _layers[^1]);
        }

        _services.SpriteBatch.End();
    }
}
