using Aurora.Core.Physics;
using Aurora.Engine.Assets;
using Aurora.Engine.Components;
using Aurora.Engine.Entities;
using Microsoft.Xna.Framework;
using BoundingBox = Aurora.Core.Physics.BoundingBox;

namespace Aurora.Game.Composition;

public class PlayerFactory
{
    private readonly AssetManager _assets;

    public PlayerFactory(AssetManager assets)
    {
        _assets = assets;
    }

    public SpriteEntity Create(PlayerConfig config, int tileSize)
    {
        SpriteEntity player = new()
        {
            Texture = _assets.LoadTexture(config.Texture)
        };

        player.Transform.SetPosition(config.Spawn[0], config.Spawn[1]);
        player.BoundingBox = new BoundingBox(tileSize, tileSize);
        player.AddComponent(new MovementComponent());
        player.AddComponent(
            new AnimationComponent
            {
                FrameWidth = config.FrameWidth,
                FrameHeight = config.FrameHeight,
                FrameCount = config.FrameCount,
                SourceRectangle = new Rectangle(0, 0, config.FrameWidth, config.FrameHeight)
            }
        );

        return player;
    }
}
