using Silk.NET.OpenGL;

namespace Tessaria.Engine.Graphics.Silk;

/// <summary>Графическое устройство поверх Silk.NET OpenGL.</summary>
public sealed class SilkGraphicsDevice : IGraphicsDevice
{
    private readonly GL _gl;

    /// <param name="gl">GL-объект, привязанный к контексту окна.</param>
    public SilkGraphicsDevice(GL gl)
    {
        _gl = gl;
        Info = new GlInfo(ReadString(StringName.Version), ReadString(StringName.Renderer), ReadString(StringName.Vendor));
    }

    /// <inheritdoc />
    public GlInfo Info { get; }

    /// <inheritdoc />
    public void Clear(float red, float green, float blue)
    {
        _gl.ClearColor(red, green, blue, 1.0f);
        _gl.Clear(ClearBufferMask.ColorBufferBit);
    }

    /// <inheritdoc />
    public void SetViewport(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            return;
        }

        _gl.Viewport(0, 0, (uint)width, (uint)height);
    }

    /// <inheritdoc />
    public void Dispose() => _gl.Dispose();

    private string ReadString(StringName name) => _gl.GetStringS(name) ?? "unknown";
}
