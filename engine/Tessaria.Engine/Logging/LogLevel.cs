namespace Tessaria.Engine.Logging;

/// <summary>Уровень значимости сообщения.</summary>
public enum LogLevel
{
    /// <summary>Отладочная информация, недоступная в релизе по умолчанию.</summary>
    Debug,

    /// <summary>Штатные события.</summary>
    Info,

    /// <summary>Подозрительные, но не фатальные ситуации.</summary>
    Warning,

    /// <summary>Ошибки, требующие внимания.</summary>
    Error,
}
