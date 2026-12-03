namespace Tessaria.Engine.Logging;

/// <summary>
/// Структурированный журнал: сообщение с плейсхолдерами и именованными свойствами.
/// Секретные значения маскируются до передачи в приёмник.
/// </summary>
public sealed class GameLogger
{
    private readonly ILogSink _sink;
    private readonly TimeProvider _timeProvider;
    private readonly LogLevel _minimumLevel;

    /// <param name="sink">Приёмник записей.</param>
    /// <param name="timeProvider">Источник времени; по умолчанию системный.</param>
    /// <param name="minimumLevel">Записи ниже этого уровня отбрасываются.</param>
    public GameLogger(ILogSink sink, TimeProvider? timeProvider = null, LogLevel minimumLevel = LogLevel.Debug)
    {
        _sink = sink;
        _timeProvider = timeProvider ?? TimeProvider.System;
        _minimumLevel = minimumLevel;
    }

    public void Debug(string category, string message, params (string Key, string Value)[] properties) =>
        Write(LogLevel.Debug, category, message, properties);

    public void Info(string category, string message, params (string Key, string Value)[] properties) =>
        Write(LogLevel.Info, category, message, properties);

    public void Warning(string category, string message, params (string Key, string Value)[] properties) =>
        Write(LogLevel.Warning, category, message, properties);

    public void Error(string category, string message, params (string Key, string Value)[] properties) =>
        Write(LogLevel.Error, category, message, properties);

    private void Write(
        LogLevel level, string category, string message, (string Key, string Value)[] properties)
    {
        if (level < _minimumLevel)
        {
            return;
        }

        KeyValuePair<string, string>[] masked = new KeyValuePair<string, string>[properties.Length];
        for (int index = 0; index < properties.Length; index++)
        {
            (string key, string value) = properties[index];
            masked[index] = new KeyValuePair<string, string>(key, LogRedactor.Mask(key, value));
        }

        _sink.Write(new LogEntry(_timeProvider.GetUtcNow(), level, category, message, masked));
    }
}
