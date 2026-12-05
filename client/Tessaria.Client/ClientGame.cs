using Tessaria.Engine.Graphics;
using Tessaria.Engine.Logging;
using Tessaria.Engine.Platform;

namespace Tessaria.Client;

/// <summary>
/// Игровой цикл клиента: окно, GL-контекст, очистка кадра.
/// </summary>
public sealed class ClientGame : IDisposable
{
    /// <summary>Число кадров, после которых режим smoke закрывает окно.</summary>
    public const int SmokeFrames = 5;

    private static readonly (float Red, float Green, float Blue) _clearColor = (0.08f, 0.10f, 0.14f);

    private readonly GameLogger _logger;
    private readonly IGameWindow _window;
    private readonly bool _isSmoke;

    private IGraphicsDevice? _device;
    private int _frameCount;
    private bool _isDisposed;

    public ClientGame(GameLogger logger, WindowOptions options, bool isSmoke)
    {
        _logger = logger;
        _isSmoke = isSmoke;
        _window = GameWindow.Create(options);

        _window.Load += OnLoad;
        _window.FramebufferResize += OnFramebufferResize;
        _window.Update += OnUpdate;
        _window.Render += OnRender;
        _window.Closing += OnClosing;
    }

    /// <summary>Запускает игровой цикл; возвращает управление после закрытия окна.</summary>
    public void Run() => _window.Run();

    /// <inheritdoc />
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _window.Load -= OnLoad;
        _window.FramebufferResize -= OnFramebufferResize;
        _window.Update -= OnUpdate;
        _window.Render -= OnRender;
        _window.Closing -= OnClosing;

        _device?.Dispose();
        _window.Dispose();
        _isDisposed = true;
    }

    private void OnLoad()
    {
        _device = _window.CreateGraphicsDevice();
        GlInfo info = _device.Info;
        _logger.Info(
            "client",
            "OpenGL {Version} | {Renderer} | {Vendor}",
            ("Version", info.Version),
            ("Renderer", info.Renderer),
            ("Vendor", info.Vendor));

        _device.SetViewport(_window.Width, _window.Height);
    }

    private void OnFramebufferResize(int width, int height) => _device?.SetViewport(width, height);

    private void OnUpdate(double deltaSeconds)
    {
        if (!_isSmoke)
        {
            return;
        }

        _frameCount++;
        if (_frameCount >= SmokeFrames)
        {
            _logger.Info("client", "Режим smoke: закрываю окно после {Frames} кадров.", ("Frames", SmokeFrames.ToString()));
            _window.Close();
        }
    }

    private void OnRender(double deltaSeconds)
    {
        _device?.Clear(_clearColor.Red, _clearColor.Green, _clearColor.Blue);
    }

    private void OnClosing() => _logger.Info("client", "Окно закрыто.");
}
