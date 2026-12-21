using Microsoft.Extensions.Logging;

namespace Renoir.Application.Tests.TestDoubles;

public sealed record LogEntry(
    LogLevel Level,
    string Message
);

public sealed class RecordingLogger<T> : ILogger<T>
{
    public List<LogEntry> Entries { get; } = new();

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
    {
        return null;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return true;
    }

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        string message = formatter(state, exception);

        Entries.Add(
            new LogEntry(logLevel, message)
        );
    }
}