using Tessaria.Sdk.Contracts.Content;
using Xunit;

namespace Tessaria.Sdk.Contracts.Tests.Content;

public sealed class ContentIdTests
{
    [Theory]
    [InlineData("tessaria:biome/meadow", "tessaria", "biome/meadow")]
    [InlineData("tessaria:item/iron_sword", "tessaria", "item/iron_sword")]
    [InlineData("community:model/v2.dungeon-01", "community", "model/v2.dungeon-01")]
    public void Parse_ValidValue_SplitsNamespaceAndPath(string value, string expectedNamespace, string expectedPath)
    {
        ContentId id = ContentId.Parse(value);

        Assert.Equal(expectedNamespace, id.Namespace);
        Assert.Equal(expectedPath, id.Path);
        Assert.Equal(value, id.ToString());
        Assert.False(id.IsEmpty);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("biome/meadow")]
    [InlineData(":biome/meadow")]
    [InlineData("tessaria:")]
    [InlineData("tessaria:biome/")]
    [InlineData("tessaria:biome//meadow")]
    [InlineData("Tessaria:Biome")]
    [InlineData("tessaria:biome/луг")]
    public void TryParse_InvalidValue_ReturnsFalse(string value)
    {
        Assert.False(ContentId.TryParse(value, out ContentId id));
        Assert.True(id.IsEmpty);
    }

    [Fact]
    public void TryParse_NullValue_ReturnsFalse()
    {
        Assert.False(ContentId.TryParse(null, out ContentId id));
        Assert.True(id.IsEmpty);
    }

    [Fact]
    public void TryParse_TooLongValue_ReturnsFalse()
    {
        string value = ContentId.CoreNamespace + ":" + new string('a', ContentId.MaxLength);

        Assert.False(ContentId.TryParse(value, out _));
    }

    [Fact]
    public void Parse_InvalidValue_ThrowsFormatException()
    {
        Assert.Throws<FormatException>(() => ContentId.Parse("not a valid id"));
    }

    [Fact]
    public void Default_IsEmpty()
    {
        ContentId id = default;

        Assert.True(id.IsEmpty);
        Assert.Equal(string.Empty, id.ToString());
    }
}
