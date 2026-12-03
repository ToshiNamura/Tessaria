namespace Tessaria.Engine.Logging;

/// <summary>
/// Одна запись журнала. Значения свойств с ключами, похожими на секреты,
/// уже замаскированы.
/// </summary>
/// <param name="Timestamp">Момент записи.</param>
/// <param name="Level">Уровень значимости.</param>
/// <param name="Category">Источник сообщения (например, имя компонента).</param>
/// <param name="Message">Шаблон сообщения с плейсхолдерами вида <c>{Key}</c>.</param>
/// <param name="Properties">Именованные свойства, подставляемые в плейсхолдеры.</param>
public sealed record LogEntry(
    DateTimeOffset Timestamp,
    LogLevel Level,
    string Category,
    string Message,
    IReadOnlyList<KeyValuePair<string, string>> Properties)
{
    /// <summary>Сообщение с подставленными свойствами и маскированными секретами.</summary>
    public string Render()
    {
        string rendered = Message;
        foreach (KeyValuePair<string, string> property in Properties)
        {
            rendered = rendered.Replace("{" + property.Key + "}", property.Value, StringComparison.Ordinal);
        }

        return rendered;
    }
}
