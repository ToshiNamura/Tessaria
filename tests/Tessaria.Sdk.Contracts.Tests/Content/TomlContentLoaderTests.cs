using Tessaria.Sdk.Contracts.Content;
using Xunit;

namespace Tessaria.Sdk.Contracts.Tests.Content;

public sealed class TomlContentLoaderTests
{
    private readonly TomlContentLoader _loader = new();

    [Fact]
    public void LoadBlock_ValidToml_ReturnsDefinition()
    {
        const string text = """
            id = "tessaria:block/stone"
            displayNameKey = "block.stone.name"
            hardness = 1.5
            opaque = true
            texture = "tessaria:texture/stone"
            """;

        ContentLoadResult<BlockDefinition> result = _loader.LoadBlock("stone.toml", text);

        Assert.True(result.IsSuccess);
        BlockDefinition block = Assert.IsType<BlockDefinition>(result.Value);
        Assert.Equal("tessaria:block/stone", block.Id.ToString());
        Assert.Equal("block.stone.name", block.DisplayNameKey);
        Assert.Equal(1.5, block.Hardness);
        Assert.True(block.Opaque);
        Assert.Equal("tessaria:texture/stone", block.Texture);
    }

    [Fact]
    public void LoadBlock_InvalidToml_ReportsSyntaxErrorWithLine()
    {
        const string text = "id = [невалид";

        ContentLoadResult<BlockDefinition> result = _loader.LoadBlock("bad.toml", text);

        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.NotEmpty(result.Diagnostics);
        Assert.All(result.Diagnostics, d => Assert.Equal("bad.toml", d.FilePath));
        Assert.All(result.Diagnostics, d => Assert.True(d.Line >= 1));
    }

    [Fact]
    public void LoadBlock_MissingRequiredField_ReportsDiagnostic()
    {
        const string text = """
            id = "tessaria:block/stone"
            displayNameKey = "block.stone.name"
            opaque = true
            texture = "tessaria:texture/stone"
            """;

        ContentLoadResult<BlockDefinition> result = _loader.LoadBlock("stone.toml", text);

        Assert.False(result.IsSuccess);
        Assert.Contains(result.Diagnostics, d => d.Message.Contains("hardness", StringComparison.Ordinal));
    }

    [Fact]
    public void LoadBlock_NonPositiveHardness_ReportsDiagnostic()
    {
        const string text = """
            id = "tessaria:block/stone"
            displayNameKey = "block.stone.name"
            hardness = 0.0
            opaque = true
            texture = "tessaria:texture/stone"
            """;

        ContentLoadResult<BlockDefinition> result = _loader.LoadBlock("stone.toml", text);

        Assert.False(result.IsSuccess);
        Assert.Contains(result.Diagnostics, d => d.Message.Contains("положительным", StringComparison.Ordinal));
    }

    [Fact]
    public void LoadBlock_InvalidContentId_ReportsDiagnosticWithLine()
    {
        const string text = """
            id = "Invalid Id"
            displayNameKey = "block.stone.name"
            hardness = 1.5
            opaque = true
            texture = "tessaria:texture/stone"
            """;

        ContentLoadResult<BlockDefinition> result = _loader.LoadBlock("stone.toml", text);

        Assert.False(result.IsSuccess);
        ContentDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Contains("Недопустимый ContentId", diagnostic.Message, StringComparison.Ordinal);
        Assert.Equal(1, diagnostic.Line);
    }

    [Fact]
    public void LoadBiome_ValidToml_ReturnsDefinition()
    {
        const string text = """
            id = "tessaria:biome/meadow"
            displayNameKey = "biome.meadow.name"
            surfaceBlock = "tessaria:block/grass"
            subsurfaceBlock = "tessaria:block/dirt"
            stoneBlock = "tessaria:block/stone"
            treeDensity = 0.02
            """;

        ContentLoadResult<BiomeDefinition> result = _loader.LoadBiome("meadow.toml", text);

        Assert.True(result.IsSuccess);
        BiomeDefinition biome = Assert.IsType<BiomeDefinition>(result.Value);
        Assert.Equal("tessaria:block/grass", biome.SurfaceBlock.ToString());
        Assert.Equal(0.02, biome.TreeDensity);
    }

    [Fact]
    public void LoadBiome_TreeDensityOutOfRange_ReportsDiagnostic()
    {
        const string text = """
            id = "tessaria:biome/meadow"
            displayNameKey = "biome.meadow.name"
            surfaceBlock = "tessaria:block/grass"
            subsurfaceBlock = "tessaria:block/dirt"
            stoneBlock = "tessaria:block/stone"
            treeDensity = 1.5
            """;

        ContentLoadResult<BiomeDefinition> result = _loader.LoadBiome("meadow.toml", text);

        Assert.False(result.IsSuccess);
        Assert.Contains(result.Diagnostics, d => d.Message.Contains("диапазоне", StringComparison.Ordinal));
    }

    [Fact]
    public void LoadWorld_HubWithoutSeed_ReturnsWorldWithNullSeed()
    {
        const string text = """
            id = "tessaria:world/hub"
            displayNameKey = "world.hub.name"
            kind = "hub"
            sizeInChunks = [4, 4]
            biomes = ["tessaria:biome/meadow"]
            """;

        ContentLoadResult<WorldDefinition> result = _loader.LoadWorld("hub.toml", text);

        Assert.True(result.IsSuccess);
        WorldDefinition world = Assert.IsType<WorldDefinition>(result.Value);
        Assert.Equal(WorldKind.Hub, world.Kind);
        Assert.Null(world.Seed);
        Assert.Equal([4, 4], world.SizeInChunks);
    }

    [Fact]
    public void LoadWorld_InvalidKind_ReportsDiagnostic()
    {
        const string text = """
            id = "tessaria:world/hub"
            displayNameKey = "world.hub.name"
            kind = "station"
            sizeInChunks = [4, 4]
            biomes = []
            """;

        ContentLoadResult<WorldDefinition> result = _loader.LoadWorld("hub.toml", text);

        Assert.False(result.IsSuccess);
        Assert.Contains(result.Diagnostics, d => d.Message.Contains("'hub' или 'island'", StringComparison.Ordinal));
    }

    [Fact]
    public void LoadWorld_InvalidSizeInChunks_ReportsDiagnostic()
    {
        const string text = """
            id = "tessaria:world/hub"
            displayNameKey = "world.hub.name"
            kind = "hub"
            sizeInChunks = [4]
            biomes = []
            """;

        ContentLoadResult<WorldDefinition> result = _loader.LoadWorld("hub.toml", text);

        Assert.False(result.IsSuccess);
        Assert.Contains(result.Diagnostics, d => d.Message.Contains("sizeInChunks", StringComparison.Ordinal));
    }

    [Fact]
    public void LoadWorld_InvalidBiomeReference_ReportsDiagnostic()
    {
        const string text = """
            id = "tessaria:world/hub"
            displayNameKey = "world.hub.name"
            kind = "hub"
            sizeInChunks = [4, 4]
            biomes = ["not-a-valid-id"]
            """;

        ContentLoadResult<WorldDefinition> result = _loader.LoadWorld("hub.toml", text);

        Assert.False(result.IsSuccess);
        Assert.Contains(result.Diagnostics, d => d.Message.Contains("Недопустимый ContentId", StringComparison.Ordinal));
    }
}
