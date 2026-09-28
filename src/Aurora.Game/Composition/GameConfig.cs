using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aurora.Game.Composition;

public class GameConfig
{
    [JsonPropertyName("map")]
    public MapConfig Map { get; set; } = new();

    [JsonPropertyName("tilesets")]
    public Dictionary<string, string> Tilesets { get; set; } = [];

    [JsonPropertyName("layers")]
    public List<string> Layers { get; set; } = [];

    [JsonPropertyName("player")]
    public PlayerConfig Player { get; set; } = new();

    [JsonPropertyName("viewport")]
    public ViewportConfig Viewport { get; set; } = new();

    public static GameConfig Load(string jsonPath)
    {
        string json = System.IO.File.ReadAllText(jsonPath);
        JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<GameConfig>(json, options)
               ?? throw new System.IO.InvalidDataException($"Failed to deserialize config from {jsonPath}");
    }
}

public class MapConfig
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("path")]
    public string Path { get; set; } = string.Empty;

    [JsonPropertyName("collisionLayer")]
    public string CollisionLayer { get; set; } = string.Empty;
}

public class PlayerConfig
{
    [JsonPropertyName("spawn")]
    public int[] Spawn { get; set; } = [0, 0];

    [JsonPropertyName("frameWidth")]
    public int FrameWidth { get; set; } = 32;

    [JsonPropertyName("frameHeight")]
    public int FrameHeight { get; set; } = 32;

    [JsonPropertyName("frameCount")]
    public int FrameCount { get; set; } = 1;

    [JsonPropertyName("texture")]
    public string Texture { get; set; } = string.Empty;
}

public class ViewportConfig
{
    [JsonPropertyName("width")]
    public int Width { get; set; } = 1280;

    [JsonPropertyName("height")]
    public int Height { get; set; } = 720;
}
