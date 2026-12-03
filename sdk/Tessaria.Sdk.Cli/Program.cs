using System.Text;
using Tessaria.Sdk.Contracts;
using Tessaria.Sdk.Contracts.Content;

Console.OutputEncoding = Encoding.UTF8;
return CliApplication.Run(args);

internal static class CliApplication
{
    public static int Run(string[] args)
    {
        if (args.Length == 0)
        {
            PrintUsage();
            return 0;
        }

        return args[0] switch
        {
            "validate" => ValidateCommand.Run(args.Skip(1).ToArray()),
            _ => UnknownCommand(args[0]),
        };
    }

    private static int UnknownCommand(string command)
    {
        Console.Error.WriteLine($"Неизвестная команда '{command}'.");
        PrintUsage();
        return 2;
    }

    private static void PrintUsage()
    {
        Console.WriteLine($"Tessaria SDK CLI {BuildInfo.Version}");
        Console.WriteLine();
        Console.WriteLine("Команды:");
        Console.WriteLine("  validate <каталог>   Проверить контент TOML в каталоге.");
    }
}

internal static class ValidateCommand
{
    private static readonly string[] _knownCategories = ["blocks", "biomes", "worlds"];

    public static int Run(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Использование: validate <каталог>");
            return 2;
        }

        string directory;
        try
        {
            directory = Path.GetFullPath(args[0]);
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
        {
            Console.Error.WriteLine($"Некорректный путь '{args[0]}'.");
            return 2;
        }

        if (!Directory.Exists(directory))
        {
            Console.Error.WriteLine($"Каталог не найден: {directory}");
            return 2;
        }

        TomlContentLoader loader = new();
        List<ContentDiagnostic> diagnostics = new();
        List<BlockDefinition> blocks = new();
        List<BiomeDefinition> biomes = new();
        List<WorldDefinition> worlds = new();

        foreach (string namespaceRoot in ResolveNamespaceRoots(directory))
        {
            blocks.AddRange(LoadCategory<BlockDefinition>(
                namespaceRoot, "blocks", loader.LoadBlock, diagnostics));
            biomes.AddRange(LoadCategory<BiomeDefinition>(
                namespaceRoot, "biomes", loader.LoadBiome, diagnostics));
            worlds.AddRange(LoadCategory<WorldDefinition>(
                namespaceRoot, "worlds", loader.LoadWorld, diagnostics));
            CollectUnknownFiles(namespaceRoot, diagnostics);
        }

        diagnostics.AddRange(ContentValidator.Validate(blocks, biomes, worlds));

        foreach (ContentDiagnostic diagnostic in diagnostics)
        {
            Console.Error.WriteLine($"Ошибка: {diagnostic}");
        }

        Console.WriteLine(
            $"Проверено: блоков {blocks.Count}, биомов {biomes.Count}, миров {worlds.Count}. " +
            $"Ошибок: {diagnostics.Count}.");

        return diagnostics.Count == 0 ? 0 : 1;
    }

    private static List<T> LoadCategory<T>(
        string root,
        string category,
        Func<string, string, ContentLoadResult<T>> load,
        List<ContentDiagnostic> diagnostics)
    {
        List<T> definitions = new();
        string categoryDirectory = Path.Combine(root, category);
        if (!Directory.Exists(categoryDirectory))
        {
            return definitions;
        }

        foreach (string file in Directory.EnumerateFiles(categoryDirectory, "*.toml").OrderBy(f => f, StringComparer.Ordinal))
        {
            string text;
            try
            {
                text = File.ReadAllText(file);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                diagnostics.Add(new ContentDiagnostic(file, 0, $"Не удалось прочитать файл: {exception.Message}"));
                continue;
            }

            ContentLoadResult<T> result = load(file, text);
            if (result.Value is not null)
            {
                definitions.Add(result.Value);
            }

            diagnostics.AddRange(result.Diagnostics);
        }

        return definitions;
    }

    private static List<string> ResolveNamespaceRoots(string directory)
    {
        bool hasCategories = _knownCategories.Any(
            category => Directory.Exists(Path.Combine(directory, category)));
        if (hasCategories)
        {
            return [directory];
        }

        List<string> roots = new();
        foreach (string subdirectory in Directory.EnumerateDirectories(directory))
        {
            if (_knownCategories.Any(category => Directory.Exists(Path.Combine(subdirectory, category))))
            {
                roots.Add(subdirectory);
            }
        }

        return roots;
    }

    private static void CollectUnknownFiles(string root, List<ContentDiagnostic> diagnostics)
    {
        foreach (string file in Directory.EnumerateFiles(root, "*.toml", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(root, file);
            string[] parts = relative.Split(Path.DirectorySeparatorChar);
            if (parts.Length != 2 || !_knownCategories.Contains(parts[0], StringComparer.Ordinal))
            {
                diagnostics.Add(new ContentDiagnostic(
                    file, 0, $"Файл в неизвестной категории; ожидается путь '<категория>/<файл>', поддерживаются: {string.Join(", ", _knownCategories)}."));
            }
        }
    }
}
