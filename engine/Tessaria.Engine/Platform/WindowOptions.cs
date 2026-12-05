namespace Tessaria.Engine.Platform;

/// <summary>Параметры создания игрового окна.</summary>
public sealed class WindowOptions
{
    /// <summary>Минимальный размер окна в пикселях.</summary>
    public const int MinimumSize = 128;

    /// <param name="title">Заголовок окна.</param>
    /// <param name="width">Ширина окна в пикселях; не меньше <see cref="MinimumSize"/>.</param>
    /// <param name="height">Высота окна в пикселях; не меньше <see cref="MinimumSize"/>.</param>
    public WindowOptions(string title, int width = 1280, int height = 720)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        if (width < MinimumSize || height < MinimumSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(width), $"Размер окна должен быть не меньше {MinimumSize} пикселей.");
        }

        Title = title;
        Width = width;
        Height = height;
    }

    /// <summary>Заголовок окна.</summary>
    public string Title { get; }

    /// <summary>Ширина окна в пикселях.</summary>
    public int Width { get; }

    /// <summary>Высота окна в пикселях.</summary>
    public int Height { get; }

    /// <summary>Число обновлений игрового цикла в секунду.</summary>
    public int UpdatesPerSecond { get; init; } = 60;

    /// <summary>Вертикальная синхронизация.</summary>
    public bool VerticalSync { get; init; } = true;
}
