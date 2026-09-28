using System;
using System.Collections.Generic;
using System.Linq;

namespace Aurora.Engine.Tilemaps;

public class TileMap
{
    private readonly bool[] _collisions;

    public int Width { get; }
    public int Height { get; }
    public int TileSize { get; }
    public List<TileLayer> Layers { get; } = [];

    public IReadOnlyList<bool> Collisions => _collisions;

    public TileMap(int width, int height, int tileSize)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Width must be greater than zero.");
        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Height must be greater than zero.");
        if (tileSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(tileSize), "TileSize must be greater than zero.");

        Width = width;
        Height = height;
        TileSize = tileSize;
        _collisions = new bool[width * height];
    }

    public void AddLayer(TileLayer layer)
    {
        ArgumentNullException.ThrowIfNull(layer);
        Layers.Add(layer);
    }

    /// <summary>
    /// Determines whether the cell at (x, y) is solid.
    /// Out-of-bounds coordinates return true by design to treat map borders as solid walls.
    /// </summary>
    public bool IsSolid(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
            return true;

        return _collisions[y * Width + x];
    }

    public void SetCollision(int x, int y, bool solid)
    {
        if (x < 0 || x >= Width)
            throw new ArgumentOutOfRangeException(nameof(x), $"Coordinate X ({x}) is out of bounds [0, {Width}).");
        if (y < 0 || y >= Height)
            throw new ArgumentOutOfRangeException(nameof(y), $"Coordinate Y ({y}) is out of bounds [0, {Height}).");

        _collisions[y * Width + x] = solid;
    }

    public TileLayer? GetLayer(string name)
    {
        return Layers.FirstOrDefault(l => l != null && l.Name == name);
    }
}