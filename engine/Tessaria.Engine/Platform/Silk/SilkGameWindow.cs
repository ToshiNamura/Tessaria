using Silk.NET.Core.Contexts;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using Tessaria.Engine.Graphics;
using Tessaria.Engine.Graphics.Silk;
using SilkWindowOptions = Silk.NET.Windowing.WindowOptions;

namespace Tessaria.Engine.Platform.Silk;

/// <summary>Окно на Silk.NET: GL 4.6 Core и игровой цикл.</summary>
public sealed class SilkGameWindow : IGameWindow
{
    private readonly IWindow _window;
    private IInputContext? _input;

    public SilkGameWindow(WindowOptions options)
    {
        SilkWindowOptions windowOptions = SilkWindowOptions.Default with
        {
            Title = options.Title,
            Size = new Vector2D<int>(options.Width, options.Height),
            API = new GraphicsAPI(ContextAPI.OpenGL, ContextProfile.Core, ContextFlags.ForwardCompatible, new APIVersion(4, 6)),
            VSync = options.VerticalSync,
            UpdatesPerSecond = options.UpdatesPerSecond,
        };

        _window = Window.Create(windowOptions);

        _window.Load += OnLoad;
        _window.Update += OnUpdate;
        _window.Render += OnRender;
        _window.FramebufferResize += OnFramebufferResize;
        _window.Closing += OnClosing;
    }

    /// <inheritdoc />
    public event Action? Load;

    /// <inheritdoc />
    public event Action<double>? Update;

    /// <inheritdoc />
    public event Action<double>? Render;

    /// <inheritdoc />
    public event Action<int, int>? FramebufferResize;

    /// <inheritdoc />
    public event Action? Closing;

    /// <inheritdoc />
    public int Width => _window.Size.X;

    /// <inheritdoc />
    public int Height => _window.Size.Y;

    /// <inheritdoc />
    public void Run() => _window.Run();

    /// <inheritdoc />
    public void Close() => _window.Close();

    /// <inheritdoc />
    public IGraphicsDevice CreateGraphicsDevice() => new SilkGraphicsDevice(_window.CreateOpenGL());

    /// <inheritdoc />
    public void Dispose()
    {
        _window.Load -= OnLoad;
        _window.Update -= OnUpdate;
        _window.Render -= OnRender;
        _window.FramebufferResize -= OnFramebufferResize;
        _window.Closing -= OnClosing;

        _input?.Dispose();
        _window.Dispose();
    }

    private void OnLoad()
    {
        _input ??= _window.CreateInput();
        Load?.Invoke();
    }

    private void OnUpdate(double deltaSeconds) => Update?.Invoke(deltaSeconds);

    private void OnRender(double deltaSeconds) => Render?.Invoke(deltaSeconds);

    private void OnFramebufferResize(Vector2D<int> size) => FramebufferResize?.Invoke(size.X, size.Y);

    private void OnClosing() => Closing?.Invoke();
}
