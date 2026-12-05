using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tessaria.Client;
using Tessaria.Engine.App;
using Tessaria.Engine.Logging;
using Tessaria.Engine.Platform;
using Tessaria.Sdk.Contracts;

Console.OutputEncoding = Encoding.UTF8;

bool isSmoke = args.Any(
    argument => argument.Equals("--smoke", StringComparison.OrdinalIgnoreCase));

using IHost host = AppHost.Create(args);
GameLogger logger = host.Services.GetRequiredService<GameLogger>();
logger.Info("client", "Tessaria Client {Version}", ("Version", BuildInfo.Version));

try
{
    using ClientGame game = new(logger, new WindowOptions("Tessaria"), isSmoke);
    game.Run();
    return 0;
}
catch (Exception exception)
{
    logger.Error("client", "Не удалось запустить клиент: {Message}", ("Message", exception.Message));
    return 1;
}
