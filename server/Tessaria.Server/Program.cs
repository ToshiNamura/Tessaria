using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tessaria.Engine.App;
using Tessaria.Engine.Logging;
using Tessaria.Sdk.Contracts;

Console.OutputEncoding = Encoding.UTF8;

using IHost host = AppHost.Create(args);

GameLogger logger = host.Services.GetRequiredService<GameLogger>();
logger.Info("server", "Tessaria Server {Version}", ("Version", BuildInfo.Version));
logger.Info("server", "Статус: M0 — каркас репозитория. Выделенный сервер появится в вехе M3.");

host.Run();
