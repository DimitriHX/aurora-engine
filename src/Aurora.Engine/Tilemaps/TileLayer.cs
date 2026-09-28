using System;

namespace Aurora.Engine.Tilemaps;

public class TileLayer
{
    private readonly int[] _tiles;
    private readonly int _width;
    private readonly int _height;

    public int[] Tiles => _tiles;
    public bool Visible { get; set; } = true;
    public string Name { get; }
    public int Width => _width;
    public int Height => _height;

    public TileLayer(string name, int width, int height)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Width must be greater than zero.");
        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Height must be greater than zero.");

        Name = name;
        _width = width;
        _height = height;
        _tiles = new int[width * height];
    }

    public int GetTile(int x, int y)
    {
        if (x < 0 || x >= _width)
            throw new ArgumentOutOfRangeException(nameof(x), $"Coordinate X ({x}) is out of bounds [0, {_width}).");
        if (y < 0 || y >= _height)
            throw new ArgumentOutOfRangeException(nameof(y), $"Coordinate Y ({y}) is out of bounds [0, {_height}).");

        return _tiles[x + y * _width];
    }

    public int GetTiles(int x, int y) => GetTile(x, y);

    public void SetTile(int x, int y, int value)
    {
        if (x < 0 || x >= _width)
            throw new ArgumentOutOfRangeException(nameof(x), $"Coordinate X ({x}) is out of bounds [0, {_width}).");
        if (y < 0 || y >= _height)
            throw new ArgumentOutOfRangeException(nameof(y), $"Coordinate Y ({y}) is out of bounds [0, {_height}).");

        _tiles[x + y * _width] = value;
    }
}