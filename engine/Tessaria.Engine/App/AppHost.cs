using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tessaria.Engine.Logging;

namespace Tessaria.Engine.App;

/// <summary>
/// Композиционный корень приложений: host с конфигурацией, логированием и
/// внедрением зависимостей.
/// </summary>
public static class AppHost
{
    /// <summary>
    /// Создаёт host с базовой регистрацией сервисов.
    /// Конфигурация: appsettings.json, appsettings.{Environment}.json,
    /// переменные окружения (переопределяют файлы) и аргументы командной строки.
    /// </summary>
    /// <param name="args">Аргументы запуска.</param>
    /// <param name="configure">Дополнительная регистрация сервисов приложения.</param>
    public static IHost Create(string[] args, Action<HostApplicationBuilder>? configure = null)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

        builder.Services.AddSingleton<ILogSink, ConsoleLogSink>();
        builder.Services.AddSingleton(
            static services => new GameLogger(services.GetRequiredService<ILogSink>()));

        configure?.Invoke(builder);
        return builder.Build();
    }
}
