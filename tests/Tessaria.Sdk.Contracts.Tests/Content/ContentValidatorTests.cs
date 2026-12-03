using Tessaria.Sdk.Contracts.Content;
using Xunit;

namespace Tessaria.Sdk.Contracts.Tests.Content;

public sealed class ContentValidatorTests
{
    [Fact]
    public void Validate_ConsistentContent_ReturnsNoDiagnostics()
    {
        BlockDefinition stone = CreateBlock("stone");
        BlockDefinition dirt = CreateBlock("dirt");
        BlockDefinition grass = CreateBlock("grass");
        BiomeDefinition meadow = CreateBiome("meadow", grass.Id, dirt.Id, stone.Id);
        WorldDefinition hub = CreateWorld("hub", meadow.Id);

        IReadOnlyList<ContentDiagnostic> diagnostics = ContentValidator.Validate(
            [stone, dirt, grass], [meadow], [hub]);

        Assert.Empty(diagnostics);
    }

    [Fact]
    public void Validate_DuplicateBlockId_ReportsDiagnostic()
    {
        BlockDefinition first = CreateBlock("stone");
        BlockDefinition duplicate = CreateBlock("stone");

        IReadOnlyList<ContentDiagnostic> diagnostics = ContentValidator.Validate(
            [first, duplicate], [], []);

        ContentDiagnostic diagnostic = Assert.Single(diagnostics);
        Assert.Contains("Дублирующийся идентификатор блока", diagnostic.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Validate_MissingBlockReference_ReportsDiagnostic()
    {
        BlockDefinition stone = CreateBlock("stone");
        BiomeDefinition meadow = CreateBiome("meadow", stone.Id, stone.Id, CreateBlock("unknown").Id);

        IReadOnlyList<ContentDiagnostic> diagnostics = ContentValidator.Validate(
            [stone], [meadow], []);

        ContentDiagnostic diagnostic = Assert.Single(diagnostics);
        Assert.Contains("stoneBlock", diagnostic.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Validate_MissingBiomeReference_ReportsDiagnostic()
    {
        WorldDefinition hub = CreateWorld("hub", ContentId.Parse("tessaria:biome/missing"));

        IReadOnlyList<ContentDiagnostic> diagnostics = ContentValidator.Validate([], [], [hub]);

        ContentDiagnostic diagnostic = Assert.Single(diagnostics);
        Assert.Contains("biomes", diagnostic.Message, StringComparison.Ordinal);
    }

    private static BlockDefinition CreateBlock(string name) =>
        new(ContentId.Parse($"tessaria:block/{name}"), $"block.{name}.name", 1.0, true, $"tessaria:texture/{name}");

    private static BiomeDefinition CreateBiome(string name, ContentId surface, ContentId subsurface, ContentId stone) =>
        new(ContentId.Parse($"tessaria:biome/{name}"), $"biome.{name}.name", surface, subsurface, stone, 0.02);

    private static WorldDefinition CreateWorld(string name, ContentId biome) =>
        new(ContentId.Parse($"tessaria:world/{name}"), $"world.{name}.name", WorldKind.Hub, null, [4, 4], [biome]);
}
