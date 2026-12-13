using System.Collections.Generic;
using Aurora.Core;
using Aurora.Engine.Components;
using Aurora.Engine.Entities;
using Aurora.Engine.Scenes;
using Aurora.Engine.Tilemaps;
using Aurora.Game.Composition;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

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

        // Configuración por defecto: ver 16x16 tiles en pantalla
        _services.Camera.ConfigureView(16, 16, map.TileSize);
        _services.CameraController.CenterOn(_player.Transform.Position, map.TileSize);
    }

    public override void Update(GameTime gameTime)
    {
        _services.MovementSystem.Update(_player, gameTime);

        MovementComponent? movement = _player.GetComponent<MovementComponent>();
        AnimationComponent? animation = _player.GetComponent<AnimationComponent>();

        if (movement != null)
        {
            if (_services.PlayerController.TryGetMovementDirection(out Direction direction))
            {
                if (!movement.IsMoving)
                {
                    if (movement.LastInputDirection != direction)
                    {
                        // Giro in situ inmediato al cambiar la entrada estando quieto
                        if (animation != null)
                        {
                            animation.Direction = direction;
                        }
                        movement.PressDuration = 0f;
                        movement.LastInputDirection = direction;
                    }
                    else
                    {
                        // Acumular tiempo de pulsación para la misma dirección
                        movement.PressDuration += (float)gameTime.ElapsedGameTime.TotalSeconds;

                        if (movement.PressDuration >= movement.MovementDelayThreshold &&
                            _services.MovementSystem.TryStartMove(_player, _world.Map, direction) &&
                            animation != null)
                        {
                            animation.Direction = direction;
                        }
                    }
                }
                else
                {
                    // Si el personaje se está moviendo, registramos la entrada y acumulamos tiempo
                    if (movement.LastInputDirection != direction)
                    {
                        movement.LastInputDirection = direction;
                        movement.PressDuration = 0f;
                    }
                    movement.PressDuration += (float)gameTime.ElapsedGameTime.TotalSeconds;
                }
            }
            else
            {
                // Soltar la tecla resetea el temporizador de retardo
                movement.PressDuration = 0f;
                movement.LastInputDirection = null;
            }
        }

        if (animation != null && movement != null)
        {
            animation.IsMoving = movement.IsMoving;
        }

        if (animation != null)
        {
            _services.AnimationSystem.Update(_player, gameTime);
        }

        // Cambiar dinámicamente el tamaño de la rejilla visible
        if (_services.Input.KeyPressed(Keys.D1))
        {
            _services.Camera.ConfigureView(16, 16, _world.Map.TileSize);
        }
        else if (_services.Input.KeyPressed(Keys.D2))
        {
            _services.Camera.ConfigureView(32, 32, _world.Map.TileSize);
        }
        else if (_services.Input.KeyPressed(Keys.D3))
        {
            _services.Camera.ConfigureView(16, 32, _world.Map.TileSize);
        }

        _services.CameraController.CenterOn(_player.Transform.Position, _world.Map.TileSize);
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
