namespace Aurora.Core.Results;

public readonly struct Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public GameError Error { get; }

    private Result(bool isSuccess, GameError error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, GameError.None);
    public static Result Failure(GameError error) => new(false, error);
    public static Result Failure(string message) => new(false, GameError.InvalidData(message));
}

public readonly struct Result<T>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T Value { get; }
    public GameError Error { get; }

    private Result(T value)
    {
        IsSuccess = true;
        Value = value;
        Error = GameError.None;
    }

    private Result(GameError error)
    {
        IsSuccess = false;
        Value = default!;
        Error = error;
    }

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(GameError error) => new(error);
    public static Result<T> Failure(string message) => new(GameError.InvalidData(message));

    public static implicit operator Result<T>(T value) => Success(value);
}
