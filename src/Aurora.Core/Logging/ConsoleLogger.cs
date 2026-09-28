namespace Aurora.Core.Logging;

public class ConsoleLogger : ILogger
{
    public void Log(LogLevel level, string message, Exception? exception = null)
    {
        string formatted = $"[{DateTime.UtcNow:HH:mm:ss}] [{level}] {message}";
        if (exception != null)
        {
            formatted += $" Exception: {exception}";
        }

        if (level == LogLevel.Error)
        {
            Console.Error.WriteLine(formatted);
        }
        else
        {
            Console.WriteLine(formatted);
        }
    }

    public void LogDebug(string message) => Log(LogLevel.Debug, message);
    public void LogInfo(string message) => Log(LogLevel.Info, message);
    public void LogWarning(string message) => Log(LogLevel.Warning, message);
    public void LogError(string message, Exception? exception = null) => Log(LogLevel.Error, message, exception);
}
