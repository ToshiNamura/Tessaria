using Tessaria.Engine.Graphics;

namespace Tessaria.Engine.Platform;

/// <summary>Окно игры: жизненный цикл и события кадра.</summary>
public interface IGameWindow : IDisposable
{
    /// <summary>Срабатывает после создания окна; GL-контекст готов к использованию.</summary>
    event Action? Load;

    /// <summary>Срабатывает каждый тик игрового цикла; аргумент — прошедшее время в секундах.</summary>
    event Action<double>? Update;

    /// <summary>Срабатывает каждый кадр отрисовки; аргумент — прогресс кадра.</summary>
    event Action<double>? Render;

    /// <summary>Срабатывает при изменении размера фреймбуфера.</summary>
    event Action<int, int>? FramebufferResize;

    /// <summary>Срабатывает перед закрытием окна.</summary>
    event Action? Closing;

    /// <summary>Текущая ширина окна в пикселях.</summary>
    int Width { get; }

    /// <summary>Текущая высота окна в пикселях.</summary>
    int Height { get; }

    /// <summary>Запускает игровой цикл; возвращает управление после закрытия окна.</summary>
    void Run();

    /// <summary>Запрашивает закрытие окна.</summary>
    void Close();

    /// <summary>
    /// Создаёт графическое устройство поверх GL-контекста окна.
    /// Вызывается после события <see cref="Load"/>.
    /// </summary>
    IGraphicsDevice CreateGraphicsDevice();
}
