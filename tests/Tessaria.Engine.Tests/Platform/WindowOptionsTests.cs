using Tessaria.Engine.Platform;
using Xunit;

namespace Tessaria.Engine.Tests.Platform;

public sealed class WindowOptionsTests
{
    [Fact]
    public void Constructor_DefaultSize_Is1280x720()
    {
        WindowOptions options = new("Tessaria");

        Assert.Equal(1280, options.Width);
        Assert.Equal(720, options.Height);
        Assert.Equal(60, options.UpdatesPerSecond);
        Assert.True(options.VerticalSync);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyTitle_Throws(string title)
    {
        Assert.Throws<ArgumentException>(() => new WindowOptions(title));
    }

    [Fact]
    public void Constructor_NullTitle_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new WindowOptions(null!));
    }

    [Theory]
    [InlineData(0, 720)]
    [InlineData(1280, 0)]
    [InlineData(127, 127)]
    public void Constructor_TooSmallSize_Throws(int width, int height)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new WindowOptions("Tessaria", width, height));
    }

    [Fact]
    public void Constructor_MinimumSize_IsAccepted()
    {
        WindowOptions options = new("Tessaria", WindowOptions.MinimumSize, WindowOptions.MinimumSize);

        Assert.Equal(WindowOptions.MinimumSize, options.Width);
        Assert.Equal(WindowOptions.MinimumSize, options.Height);
    }
}
