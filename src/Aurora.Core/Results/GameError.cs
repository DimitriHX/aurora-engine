namespace Aurora.Core.Results;

public readonly record struct GameError(string Code, string Message)
{
    public static readonly GameError None = new(string.Empty, string.Empty);

    public static GameError NotFound(string message) => new("NOT_FOUND", message);
    public static GameError InvalidData(string message) => new("INVALID_DATA", message);
    public static GameError NotSupported(string message) => new("NOT_SUPPORTED", message);
}
