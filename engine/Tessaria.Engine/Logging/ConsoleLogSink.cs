using System.Globalization;

namespace Tessaria.Engine.Logging;

/// <summary>Пишет записи журнала в <see cref="TextWriter"/> одной строкой на запись.</summary>
public sealed class ConsoleLogSink : ILogSink
{
    private readonly TextWriter _writer;

    /// <param name="writer">Поток вывода; по умолчанию стандартный вывод.</param>
    public ConsoleLogSink(TextWriter? writer = null)
    {
        _writer = writer ?? Console.Out;
    }

    /// <inheritdoc />
    public void Write(LogEntry entry)
    {
        _writer.WriteLine("[{0:HH:mm:ss}] [{1,-7}] [{2}] {3}{4}",
            entry.Timestamp.ToLocalTime(),
            entry.Level.ToString().ToUpperInvariant(),
            entry.Category,
            entry.Render(),
            RenderProperties(entry.Properties));
    }

    private static string RenderProperties(IReadOnlyList<KeyValuePair<string, string>> properties)
    {
        if (properties.Count == 0)
        {
            return string.Empty;
        }

        List<string> rendered = new(properties.Count);
        foreach (KeyValuePair<string, string> property in properties)
        {
            rendered.Add(string.Create(
                CultureInfo.InvariantCulture, $"{property.Key}={property.Value}"));
        }

        return " " + string.Join(' ', rendered);
    }
}
