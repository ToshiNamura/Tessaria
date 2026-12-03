using Tessaria.Engine.Logging;
using Xunit;

namespace Tessaria.Engine.Tests.Logging;

public sealed class ConsoleLogSinkTests
{
    [Fact]
    public void Write_InfoEntry_RendersTimestampLevelCategoryAndMessage()
    {
        using StringWriter writer = new();
        ConsoleLogSink sink = new(writer);
        LogEntry entry = new(
            new DateTimeOffset(2026, 12, 3, 10, 0, 0, TimeSpan.FromHours(5)),
            LogLevel.Info,
            "server",
            "Загружено чанков: {Count}",
            [new KeyValuePair<string, string>("Count", "12")]);

        sink.Write(entry);

        string line = writer.ToString().Trim();
        Assert.Contains("[INFO   ]", line, StringComparison.Ordinal);
        Assert.Contains("[server]", line, StringComparison.Ordinal);
        Assert.Contains("Загружено чанков: 12", line, StringComparison.Ordinal);
        Assert.Contains("Count=12", line, StringComparison.Ordinal);
    }

    [Fact]
    public void Write_EntryWithoutProperties_RendersNoTrailingSpace()
    {
        using StringWriter writer = new();
        ConsoleLogSink sink = new(writer);
        LogEntry entry = new(
            new DateTimeOffset(2026, 12, 3, 10, 0, 0, TimeSpan.Zero),
            LogLevel.Warning,
            "engine",
            "Пусто",
            []);

        sink.Write(entry);

        string line = writer.ToString().TrimEnd('\r', '\n');
        Assert.Equal("Пусто", line[^"Пусто".Length..]);
    }

    [Fact]
    public void Write_ErrorEntry_RendersErrorLevel()
    {
        using StringWriter writer = new();
        ConsoleLogSink sink = new(writer);
        LogEntry entry = new(
            new DateTimeOffset(2026, 12, 3, 10, 0, 0, TimeSpan.Zero),
            LogLevel.Error,
            "engine",
            "Сбой",
            []);

        sink.Write(entry);

        Assert.Contains("[ERROR  ]", writer.ToString(), StringComparison.Ordinal);
    }
}
