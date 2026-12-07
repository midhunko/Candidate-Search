using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace CandidateSearch.IntegrationTests;

/// <summary>
/// Captures EF Core SQL command logs during integration tests so we can assert
/// that filtering, sorting, counting, and pagination happen in a single PostgreSQL query.
/// </summary>
public sealed class SqlCaptureLoggerProvider : ILoggerProvider
{
    public ConcurrentQueue<string> CapturedCommands { get; } = new();

    public void Clear()
    {
        while (CapturedCommands.TryDequeue(out _))
        {
        }
    }

    public ILogger CreateLogger(string categoryName)
    {
        return categoryName == "Microsoft.EntityFrameworkCore.Database.Command"
            ? new SqlCommandLogger(CapturedCommands)
            : NullLogger.Instance;
    }

    public void Dispose()
    {
    }

    private sealed class SqlCommandLogger(ConcurrentQueue<string> commands) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (eventId.Name == "Microsoft.EntityFrameworkCore.Database.Command.CommandExecuted")
            {
                commands.Enqueue(formatter(state, exception));
            }
        }
    }

    private sealed class NullLogger : ILogger
    {
        public static readonly NullLogger Instance = new();
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => false;
        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
        }
    }
}
