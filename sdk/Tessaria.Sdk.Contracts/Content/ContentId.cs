namespace Tessaria.Sdk.Contracts.Content;

/// <summary>
/// Строгий идентификатор контента в формате <c>namespace:path</c>, например
/// <c>tessaria:biome/meadow</c>. Сегменты допускают только строчные латинские буквы,
/// цифры, <c>_</c>, <c>-</c> и <c>.</c>.
/// </summary>
public readonly record struct ContentId : IComparable<ContentId>
{
    /// <summary>Пространство имён контента, поставляемого вместе с игрой.</summary>
    public const string CoreNamespace = "tessaria";

    /// <summary>Максимально допустимая длина идентификатора.</summary>
    public const int MaxLength = 128;

    private const char NamespaceSeparator = ':';
    private const char SegmentSeparator = '/';

    private readonly string? _namespace;
    private readonly string? _path;

    private ContentId(string namespaceName, string path)
    {
        _namespace = namespaceName;
        _path = path;
    }

    /// <summary>Пространство имён (часть до двоеточия).</summary>
    public string Namespace => _namespace ?? string.Empty;

    /// <summary>Путь внутри пространства имён; сегменты разделены косой чертой.</summary>
    public string Path => _path ?? string.Empty;

    /// <summary>Признак значения по умолчанию, которое не является допустимым идентификатором.</summary>
    public bool IsEmpty => string.IsNullOrEmpty(_namespace);

    /// <summary>Разбирает идентификатор и создаёт новый экземпляр.</summary>
    /// <param name="value">Строковое представление идентификатора.</param>
    /// <returns>Разобранный идентификатор.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> равно <see langword="null"/>.</exception>
    /// <exception cref="FormatException">Значение не соответствует формату идентификатора.</exception>
    public static ContentId Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!TryParse(value, out ContentId id))
        {
            throw new FormatException(
                $"Недопустимый идентификатор контента '{value}'. Ожидается формат 'namespace:path'.");
        }

        return id;
    }

    /// <summary>Пробует разобрать идентификатор без выброса исключения.</summary>
    /// <param name="value">Строковое представление идентификатора.</param>
    /// <param name="id">Разобранный идентификатор или значение по умолчанию.</param>
    /// <returns><see langword="true"/>, если значение корректно.</returns>
    public static bool TryParse(string? value, out ContentId id)
    {
        id = default;

        if (string.IsNullOrEmpty(value) || value.Length > MaxLength)
        {
            return false;
        }

        int namespaceEnd = value.IndexOf(NamespaceSeparator, StringComparison.Ordinal);
        if (namespaceEnd <= 0 || namespaceEnd == value.Length - 1)
        {
            return false;
        }

        ReadOnlySpan<char> namespaceSpan = value.AsSpan(0, namespaceEnd);
        ReadOnlySpan<char> pathSpan = value.AsSpan(namespaceEnd + 1);

        if (!IsValidSegment(namespaceSpan))
        {
            return false;
        }

        int segmentStart = 0;
        for (int index = 0; index <= pathSpan.Length; index++)
        {
            bool isBoundary = index == pathSpan.Length || pathSpan[index] == SegmentSeparator;
            if (!isBoundary)
            {
                continue;
            }

            if (!IsValidSegment(pathSpan[segmentStart..index]))
            {
                return false;
            }

            segmentStart = index + 1;
        }

        id = new ContentId(namespaceSpan.ToString(), pathSpan.ToString());
        return true;
    }

    /// <inheritdoc />
    public int CompareTo(ContentId other) => string.CompareOrdinal(ToString(), other.ToString());

    /// <inheritdoc />
    public override string ToString() => IsEmpty ? string.Empty : Namespace + ":" + Path;

    private static bool IsValidSegment(ReadOnlySpan<char> segment)
    {
        if (segment.IsEmpty || !IsSegmentStartSymbol(segment[0]))
        {
            return false;
        }

        foreach (char symbol in segment)
        {
            if (!IsSegmentSymbol(symbol))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsSegmentStartSymbol(char symbol) => char.IsAsciiLetterLower(symbol) || char.IsAsciiDigit(symbol);

    private static bool IsSegmentSymbol(char symbol) =>
        char.IsAsciiLetterLower(symbol) || char.IsAsciiDigit(symbol) || symbol is '_' or '-' or '.';
}
