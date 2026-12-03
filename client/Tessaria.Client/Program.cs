using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tessaria.Engine.App;
using Tessaria.Engine.Logging;
using Tessaria.Sdk.Contracts;

Console.OutputEncoding = Encoding.UTF8;

using IHost host = AppHost.Create(args);

GameLogger logger = host.Services.GetRequiredService<GameLogger>();
logger.Info("client", "Tessaria Client {Version}", ("Version", BuildInfo.Version));
logger.Info("client", "Статус: M0 — каркас репозитория. Окно и воксельный мир появятся в вехе M1.");

host.Run();
