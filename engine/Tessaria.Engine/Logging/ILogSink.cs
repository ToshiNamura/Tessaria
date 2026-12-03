namespace Tessaria.Engine.Logging;

/// <summary>Получатель журнальных записей.</summary>
public interface ILogSink
{
    /// <summary>Записывает одну запись журнала.</summary>
    void Write(LogEntry entry);
}
