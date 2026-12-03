namespace Tessaria.Sdk.Contracts.Content;

/// <summary>Диагностика загрузки или проверки контента.</summary>
/// <param name="FilePath">Путь к файлу, к которому относится сообщение.</param>
/// <param name="Line">Номер строки (1-based); 0, если строка неизвестна.</param>
/// <param name="Message">Текст сообщения.</param>
public sealed record ContentDiagnostic(string FilePath, int Line, string Message)
{
    /// <inheritdoc />
    public override string ToString() => Line > 0 ? $"{FilePath}:{Line}: {Message}" : $"{FilePath}: {Message}";
}

/// <summary>Результат загрузки одной сущности контента.</summary>
/// <typeparam name="T">Тип определения контента.</typeparam>
/// <param name="Value">Загруженное определение или <see langword="null"/> при ошибках.</param>
/// <param name="Diagnostics">Список диагностических сообщений.</param>
public sealed record ContentLoadResult<T>(T? Value, IReadOnlyList<ContentDiagnostic> Diagnostics)
{
    /// <summary>Загрузка прошла без ошибок.</summary>
    public bool IsSuccess => Value is not null && Diagnostics.Count == 0;
}
