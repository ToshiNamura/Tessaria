using Tessaria.Engine.Platform.Silk;

namespace Tessaria.Engine.Platform;

/// <summary>Фабрика игровых окон; скрывает конкретную реализацию.</summary>
public static class GameWindow
{
    /// <summary>Создаёт окно с заданными параметрами.</summary>
    public static IGameWindow Create(WindowOptions options) => new SilkGameWindow(options);
}
