namespace Tessaria.Engine.Graphics;

/// <summary>Сведения о GL-контексте.</summary>
/// <param name="Version">Версия OpenGL.</param>
/// <param name="Renderer">Имя рендерера.</param>
/// <param name="Vendor">Производитель.</param>
public sealed record GlInfo(string Version, string Renderer, string Vendor);
