namespace Tessaria.Engine.Graphics;

/// <summary>Графическое устройство: очистка экрана и настройка вьюпорта.</summary>
public interface IGraphicsDevice : IDisposable
{
    /// <summary>Сведения о GL-контексте.</summary>
    GlInfo Info { get; }

    /// <summary>Очищает экран заданным цветом.</summary>
    void Clear(float red, float green, float blue);

    /// <summary>Задаёт область вывода на весь фреймбуфер.</summary>
    void SetViewport(int width, int height);
}
