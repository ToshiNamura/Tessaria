using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tessaria.Engine.App;
using Tessaria.Engine.Logging;
using Tessaria.Sdk.Contracts;

Console.OutputEncoding = Encoding.UTF8;

using IHost host = AppHost.Create(args);

GameLogger logger = host.Services.GetRequiredService<GameLogger>();
logger.Info("launcher", "Tessaria Launcher {Version}", ("Version", BuildInfo.Version));
logger.Info("launcher", "Статус: M0 — каркас репозитория. Обновления и запуск клиента появятся в вехе M7.");

host.Run();
