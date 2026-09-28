using Aurora.Engine.Assets;
using Aurora.Engine.Tilemaps;

namespace Aurora.Game.Composition;

public class MapBootstrap
{
    private readonly TileMapManager _tileMapManager;
    private readonly GameConfig _config;

    public MapBootstrap(AssetManager assets, GameConfig config)
    {
        _tileMapManager = new TileMapManager(assets);
        _config = config;
    }

    public TileMapResource Load()
    {
        TileMapDefinition definition = new(
            _config.Map.Path,
            _config.Tilesets
        )
        {
            CollisionLayer = _config.Map.CollisionLayer
        };

        return _tileMapManager.Add(_config.Map.Name, definition);
    }
}
