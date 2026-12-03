using Tessaria.Engine.Logging;
using Xunit;

namespace Tessaria.Engine.Tests.Logging;

public sealed class GameLoggerTests
{
    private readonly CollectingSink _sink = new();
    private readonly FixedTimeProvider _time = new(new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero));

    [Fact]
    public void Info_ValidEntry_WritesEntryWithLevelAndProperties()
    {
        GameLogger logger = new(_sink, _time);

        logger.Info("server", "Игрок {Name} подключился", ("Name", "tester"));

        LogEntry entry = Assert.Single(_sink.Entries);
        Assert.Equal(LogLevel.Info, entry.Level);
        Assert.Equal("server", entry.Category);
        Assert.Equal("Игрок tester подключился", entry.Render());
        Assert.Equal(_time.Now, entry.Timestamp);
    }

    [Fact]
    public void Info_SecretValue_IsMasked()
    {
        GameLogger logger = new(_sink, _time);

        logger.Info("server", "Авторизация {UserToken}", ("UserToken", "supersecret"));

        LogEntry entry = Assert.Single(_sink.Entries);
        Assert.DoesNotContain("supersecret", entry.Render(), StringComparison.Ordinal);
        Assert.Contains("***", entry.Render(), StringComparison.Ordinal);
    }

    [Fact]
    public void Debug_LevelBelowMinimum_IsDropped()
    {
        GameLogger logger = new(_sink, _time, LogLevel.Info);

        logger.Debug("server", "деталь");

        Assert.Empty(_sink.Entries);
    }

    [Fact]
    public void Error_ValidEntry_HasErrorLevel()
    {
        GameLogger logger = new(_sink, _time);

        logger.Error("server", "Ошибка {Code}", ("Code", "42"));

        LogEntry entry = Assert.Single(_sink.Entries);
        Assert.Equal(LogLevel.Error, entry.Level);
        Assert.Equal("Ошибка 42", entry.Render());
    }

    private sealed class CollectingSink : ILogSink
    {
        public List<LogEntry> Entries { get; } = new();

        public void Write(LogEntry entry) => Entries.Add(entry);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; } = now;

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
