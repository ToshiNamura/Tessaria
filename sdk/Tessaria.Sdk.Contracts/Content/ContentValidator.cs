namespace Tessaria.Sdk.Contracts.Content;

/// <summary>Проверяет согласованность загруженного контента: уникальность и ссылки.</summary>
public static class ContentValidator
{
    /// <summary>
    /// Проверяет наборы определений и возвращает диагностику.
    /// </summary>
    public static IReadOnlyList<ContentDiagnostic> Validate(
        IReadOnlyList<BlockDefinition> blocks,
        IReadOnlyList<BiomeDefinition> biomes,
        IReadOnlyList<WorldDefinition> worlds)
    {
        List<ContentDiagnostic> diagnostics = new();

        IReadOnlySet<ContentId> blockIds = BuildIdSet(blocks, diagnostics, "блок");
        IReadOnlySet<ContentId> biomeIds = BuildIdSet(biomes, diagnostics, "биом");
        BuildIdSet(worlds, diagnostics, "мир");

        foreach (BiomeDefinition biome in biomes)
        {
            RequireReference(diagnostics, biomeIds is null ? null : blockIds, biome.SurfaceBlock, "surfaceBlock", biome.Id);
            RequireReference(diagnostics, blockIds, biome.SubsurfaceBlock, "subsurfaceBlock", biome.Id);
            RequireReference(diagnostics, blockIds, biome.StoneBlock, "stoneBlock", biome.Id);
        }

        foreach (WorldDefinition world in worlds)
        {
            foreach (ContentId biomeId in world.Biomes)
            {
                RequireReference(diagnostics, biomeIds, biomeId, "biomes", world.Id);
            }
        }

        return diagnostics;
    }

    private static IReadOnlySet<ContentId> BuildIdSet<T>(
        IReadOnlyList<T> definitions,
        List<ContentDiagnostic> diagnostics,
        string kindName)
        where T : notnull
    {
        HashSet<ContentId> ids = new();
        foreach (T definition in definitions)
        {
            ContentId id = definition switch
            {
                BlockDefinition block => block.Id,
                BiomeDefinition biome => biome.Id,
                WorldDefinition world => world.Id,
                _ => throw new NotSupportedException($"Неизвестный тип определения: {typeof(T).Name}"),
            };

            if (!ids.Add(id))
            {
                diagnostics.Add(new ContentDiagnostic(
                    string.Empty, 0, $"Дублирующийся идентификатор {kindName}а '{id}'."));
            }
        }

        return ids;
    }

    private static void RequireReference(
        List<ContentDiagnostic> diagnostics,
        IReadOnlySet<ContentId>? knownIds,
        ContentId reference,
        string field,
        ContentId owner)
    {
        if (reference.IsEmpty || knownIds?.Contains(reference) == true)
        {
            return;
        }

        diagnostics.Add(new ContentDiagnostic(
            string.Empty, 0, $"Поле '{field}' сущности '{owner}' ссылается на несуществующий '{reference}'."));
    }
}
