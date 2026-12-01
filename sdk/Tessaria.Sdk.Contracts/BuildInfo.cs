using System.Reflection;

namespace Tessaria.Sdk.Contracts;

/// <summary>Сведения о версии сборки, общие для всех компонентов Tessaria.</summary>
public static class BuildInfo
{
    /// <summary>Версия продукта без метаданных сборки.</summary>
    public static string Version { get; } = ResolveVersion();

    private static string ResolveVersion()
    {
        Assembly assembly = typeof(BuildInfo).Assembly;
        string? informational = assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion;

        if (string.IsNullOrEmpty(informational))
        {
            return assembly.GetName().Version?.ToString(3) ?? "0.0.0";
        }

        int metadataSeparator = informational.IndexOf('+', StringComparison.Ordinal);
        return metadataSeparator > 0 ? informational[..metadataSeparator] : informational;
    }
}
