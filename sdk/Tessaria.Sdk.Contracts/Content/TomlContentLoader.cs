using Tomlyn.Model;
using Tomlyn.Parsing;
using Tomlyn.Syntax;

namespace Tessaria.Sdk.Contracts.Content;

/// <summary>
/// Загружает определения контента из TOML с диагностикой: имя файла и строка
/// указываются для каждой ошибки.
/// </summary>
public sealed class TomlContentLoader
{
    /// <summary>Загружает определение блока.</summary>
    public ContentLoadResult<BlockDefinition> LoadBlock(string filePath, string text)
    {
        List<ContentDiagnostic> diagnostics = new();
        TomlFileReader? reader = TomlFileReader.Create(filePath, text, diagnostics);
        if (reader is null)
        {
            return new ContentLoadResult<BlockDefinition>(null, diagnostics);
        }

        ContentId id = RequireContentId(reader, "id");
        string displayNameKey = reader.RequireString("displayNameKey");
        double hardness = reader.RequirePositiveDouble("hardness");
        bool opaque = reader.RequireBool("opaque");
        string texture = reader.RequireString("texture");

        var value = new BlockDefinition(id, displayNameKey, hardness, opaque, texture);
        return new ContentLoadResult<BlockDefinition>(value, reader.Diagnostics);
    }

    /// <summary>Загружает определение биома.</summary>
    public ContentLoadResult<BiomeDefinition> LoadBiome(string filePath, string text)
    {
        List<ContentDiagnostic> diagnostics = new();
        TomlFileReader? reader = TomlFileReader.Create(filePath, text, diagnostics);
        if (reader is null)
        {
            return new ContentLoadResult<BiomeDefinition>(null, diagnostics);
        }

        ContentId id = RequireContentId(reader, "id");
        string displayNameKey = reader.RequireString("displayNameKey");
        ContentId surfaceBlock = RequireContentId(reader, "surfaceBlock");
        ContentId subsurfaceBlock = RequireContentId(reader, "subsurfaceBlock");
        ContentId stoneBlock = RequireContentId(reader, "stoneBlock");
        double treeDensity = reader.RequireDouble("treeDensity", 0.0, 1.0);

        var value = new BiomeDefinition(
            id, displayNameKey, surfaceBlock, subsurfaceBlock, stoneBlock, treeDensity);
        return new ContentLoadResult<BiomeDefinition>(value, reader.Diagnostics);
    }

    /// <summary>Загружает определение мира.</summary>
    public ContentLoadResult<WorldDefinition> LoadWorld(string filePath, string text)
    {
        List<ContentDiagnostic> diagnostics = new();
        TomlFileReader? reader = TomlFileReader.Create(filePath, text, diagnostics);
        if (reader is null)
        {
            return new ContentLoadResult<WorldDefinition>(null, diagnostics);
        }

        ContentId id = RequireContentId(reader, "id");
        string displayNameKey = reader.RequireString("displayNameKey");
        WorldKind kind = RequireWorldKind(reader, "kind");
        int? seed = reader.OptionalInt("seed");
        IReadOnlyList<int> sizeInChunks = reader.RequireIntPair("sizeInChunks");
        IReadOnlyList<ContentId> biomes = RequireContentIdList(reader, "biomes");

        var value = new WorldDefinition(id, displayNameKey, kind, seed, sizeInChunks, biomes);
        return new ContentLoadResult<WorldDefinition>(value, reader.Diagnostics);
    }

    private static ContentId RequireContentId(TomlFileReader reader, string key)
    {
        string raw = reader.RequireString(key);
        if (!ContentId.TryParse(raw, out ContentId id))
        {
            reader.Error(key, $"Недопустимый ContentId '{raw}'. Ожидается формат 'namespace:path'.");
        }

        return id;
    }

    private static IReadOnlyList<ContentId> RequireContentIdList(TomlFileReader reader, string key)
    {
        IList<object?>? values = reader.GetArray(key);
        if (values is null)
        {
            reader.Error(key, $"Массив '{key}' отсутствует или имеет неверный тип.");
            return Array.Empty<ContentId>();
        }

        List<ContentId> result = new(values.Count);
        foreach (object? item in values)
        {
            if (item is not string raw || !ContentId.TryParse(raw, out ContentId id))
            {
                reader.Error(key, $"Недопустимый ContentId '{item}' в массиве '{key}'.");
                continue;
            }

            result.Add(id);
        }

        return result;
    }

    private static WorldKind RequireWorldKind(TomlFileReader reader, string key)
    {
        string? raw = reader.GetString(key);
        return raw switch
        {
            "hub" => WorldKind.Hub,
            "island" => WorldKind.Island,
            _ => Fail(reader, key, raw),
        };

        static WorldKind Fail(TomlFileReader fileReader, string fieldKey, string? raw)
        {
            fileReader.Error(fieldKey, $"Поле '{fieldKey}' должно быть 'hub' или 'island', получено '{raw}'.");
            return WorldKind.Island;
        }
    }
}

/// <summary>Обёртка над разобранным TOML-файлом с доступом к полям по ключам.</summary>
internal sealed class TomlFileReader
{
    private readonly string _filePath;
    private readonly TomlTable _model;
    private readonly IReadOnlyDictionary<string, int> _keyLines;

    public List<ContentDiagnostic> Diagnostics { get; } = new();

    private TomlFileReader(string filePath, string text, DocumentSyntax document)
    {
        _filePath = filePath;
        _model = Tomlyn.TomlSerializer.Deserialize(text, typeof(TomlTable)) as TomlTable
            ?? throw new InvalidOperationException($"Десериализация TOML вернула null для '{filePath}'.");
        _keyLines = BuildKeyLines(document);
    }

    public static TomlFileReader? Create(
        string filePath, string text, List<ContentDiagnostic> diagnostics)
    {
        DocumentSyntax document = SyntaxParser.Parse(text, filePath, true);
        if (document.HasErrors)
        {
            foreach (DiagnosticMessage message in document.Diagnostics)
            {
                diagnostics.Add(new ContentDiagnostic(
                    filePath, message.Span.Start.Line + 1, message.Message));
            }

            return null;
        }

        return new TomlFileReader(filePath, text, document);
    }

    public string? GetString(string key) =>
        _model.TryGetValue(key, out object? value) && value is string result ? result : null;

    public bool? GetBool(string key) =>
        _model.TryGetValue(key, out object? value) && value is bool result ? result : null;

    public double? GetDouble(string key) => _model.TryGetValue(key, out object? value) ? value switch
    {
        double result => result,
        long result => result,
        _ => null,
    } : null;

    public int? GetInt(string key) => _model.TryGetValue(key, out object? value) ? value switch
    {
        long result when result is >= int.MinValue and <= int.MaxValue => (int)result,
        _ => null,
    } : null;

    public IList<object?>? GetArray(string key) =>
        _model.TryGetValue(key, out object? value) && value is TomlArray result
            ? result
            : null;

    public string RequireString(string key)
    {
        string? value = GetString(key);
        if (string.IsNullOrWhiteSpace(value))
        {
            Error(key, $"Обязательное строковое поле '{key}' отсутствует или пусто.");
            return string.Empty;
        }

        return value;
    }

    public bool RequireBool(string key)
    {
        bool? value = GetBool(key);
        if (value is null)
        {
            Error(key, $"Обязательное булево поле '{key}' отсутствует или имеет неверный тип.");
            return false;
        }

        return value.Value;
    }

    public double RequireDouble(string key, double minimum, double maximum)
    {
        double? value = GetDouble(key);
        if (value is null)
        {
            Error(key, $"Обязательное числовое поле '{key}' отсутствует или имеет неверный тип.");
            return 0.0;
        }

        if (value < minimum || value > maximum)
        {
            Error(key, $"Поле '{key}' должно быть в диапазоне [{minimum}; {maximum}], получено {value}.");
        }

        return value.Value;
    }

    public double RequirePositiveDouble(string key)
    {
        double? value = GetDouble(key);
        if (value is null)
        {
            Error(key, $"Обязательное числовое поле '{key}' отсутствует или имеет неверный тип.");
            return 0.0;
        }

        if (value <= 0)
        {
            Error(key, $"Поле '{key}' должно быть положительным, получено {value}.");
        }

        return value.Value;
    }

    public int? OptionalInt(string key) => GetInt(key);

    public IReadOnlyList<int> RequireIntPair(string key)
    {
        IList<object?>? values = GetArray(key);
        if (values is null || values.Count != 2)
        {
            Error(key, $"Поле '{key}' должно быть массивом из двух целых чисел.");
            return Array.Empty<int>();
        }

        List<int> result = new(2);
        foreach (object? item in values)
        {
            if (item is not long number || number is < 1 or > int.MaxValue)
            {
                Error(key, $"Элементы '{key}' должны быть положительными целыми числами, получено '{item}'.");
                continue;
            }

            result.Add((int)number);
        }

        return result;
    }

    public void Error(string key, string message)
    {
        _keyLines.TryGetValue(key, out int line);
        Diagnostics.Add(new ContentDiagnostic(_filePath, line, message));
    }

    private static IReadOnlyDictionary<string, int> BuildKeyLines(DocumentSyntax document)
    {
        Dictionary<string, int> result = new(StringComparer.Ordinal);
        foreach (KeyValueSyntax keyValue in document.KeyValues)
        {
            KeySyntax? keySyntax = keyValue.Key;
            string? key = keySyntax?.ToString()?.Trim();
            if (string.IsNullOrEmpty(key) || keySyntax is null)
            {
                continue;
            }

            result.TryAdd(key, keySyntax.Span.Start.Line + 1);
        }

        return result;
    }
}
