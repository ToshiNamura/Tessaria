namespace Tessaria.Engine.Logging;

/// <summary>Маскирует значения, похожие на секреты, до записи в журнал.</summary>
internal static class LogRedactor
{
    private static readonly string[] _secretKeyFragments = ["password", "secret", "token", "key", "credential"];

    /// <summary>Заменяет значения секретных ключей на маску.</summary>
    public static string Mask(string key, string value)
    {
        foreach (string fragment in _secretKeyFragments)
        {
            if (key.Contains(fragment, StringComparison.OrdinalIgnoreCase))
            {
                return "***";
            }
        }

        return value;
    }
}
