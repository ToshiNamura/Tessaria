namespace Tessaria.Sdk.Contracts.Content;

/// <summary>Тип мира.</summary>
public enum WorldKind
{
    /// <summary>Хаб: безопасная зона с порталами и станциями.</summary>
    Hub,

    /// <summary>Остров с процедурной генерацией.</summary>
    Island,
}

/// <summary>Определение блока.</summary>
/// <param name="Id">Идентификатор блока.</param>
/// <param name="DisplayNameKey">Ключ локализации названия.</param>
/// <param name="Hardness">Прочность: время/усилие разрушения.</param>
/// <param name="Opaque">Блок полностью непрозрачен.</param>
/// <param name="Texture">Идентификатор текстуры.</param>
public sealed record BlockDefinition(
    ContentId Id,
    string DisplayNameKey,
    double Hardness,
    bool Opaque,
    string Texture);

/// <summary>Определение биома.</summary>
/// <param name="Id">Идентификатор биома.</param>
/// <param name="DisplayNameKey">Ключ локализации названия.</param>
/// <param name="SurfaceBlock">Блок поверхности.</param>
/// <param name="SubsurfaceBlock">Блок под поверхностью.</param>
/// <param name="StoneBlock">Блок недр.</param>
/// <param name="TreeDensity">Плотность деревьев (0–1).</param>
public sealed record BiomeDefinition(
    ContentId Id,
    string DisplayNameKey,
    ContentId SurfaceBlock,
    ContentId SubsurfaceBlock,
    ContentId StoneBlock,
    double TreeDensity);

/// <summary>Определение мира.</summary>
/// <param name="Id">Идентификатор мира.</param>
/// <param name="DisplayNameKey">Ключ локализации названия.</param>
/// <param name="Kind">Тип мира.</param>
/// <param name="Seed">Сид генерации; для хаба может отсутствовать.</param>
/// <param name="SizeInChunks">Размер мира в чанках [x, y].</param>
/// <param name="Biomes">Биомы мира.</param>
public sealed record WorldDefinition(
    ContentId Id,
    string DisplayNameKey,
    WorldKind Kind,
    int? Seed,
    IReadOnlyList<int> SizeInChunks,
    IReadOnlyList<ContentId> Biomes);
