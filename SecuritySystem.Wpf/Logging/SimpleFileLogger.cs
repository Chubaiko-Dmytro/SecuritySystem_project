using System;
using System.IO;
using Microsoft.Extensions.Logging;

namespace SecuritySystem.Wpf.Logging;

public class SimpleFileLogger : ILogger
{
    private readonly string _categoryName;
    private readonly string _filePath;
    private static readonly object LockObj = new();

    public SimpleFileLogger(string categoryName, string filePath)
    {
        _categoryName = categoryName;
        _filePath = filePath;
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel)) return;

        string message = formatter(state, exception);
        string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{logLevel.ToString().ToUpperInvariant()}] [{_categoryName}] {message}";

        if (exception != null)
            line += $"{Environment.NewLine}{exception}";

        lock (LockObj)
        {
            try
            {
                string? dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                File.AppendAllText(_filePath, line + Environment.NewLine);
            }
            catch
            {
                // Запобігаємо збою додатка, якщо файл тимчасово зайнятий іншим процесом
            }
        }
    }
}

public class SimpleFileLoggerProvider : ILoggerProvider
{
    private readonly string _filePath;

    public SimpleFileLoggerProvider(string filePath)
    {
        _filePath = filePath;
    }

    public ILogger CreateLogger(string categoryName) =>
        new SimpleFileLogger(categoryName, _filePath);

    public void Dispose() { }
}

public static class SimpleFileLoggerExtensions
{
    public static ILoggingBuilder AddFile(this ILoggingBuilder builder, string filePath)
    {
        builder.AddProvider(new SimpleFileLoggerProvider(filePath));
        return builder;
    }
}
