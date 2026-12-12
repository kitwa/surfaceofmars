using App;
using Xunit;

namespace App.Tests;

public sealed class MarsSurfaceTests
{
    [Fact]
    public void ConstructorShouldInitializeBounds()
    {
        var surface = new MarsSurface(5, 3);

        Assert.Equal(5, surface.MaxX);
        Assert.Equal(3, surface.MaxY);
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(5, 0, true)]
    [InlineData(0, 3, true)]
    [InlineData(5, 3, true)]
    [InlineData(2, 1, true)]
    [InlineData(-1, 1, false)]
    [InlineData(6, 1, false)]
    [InlineData(2, -1, false)]
    [InlineData(2, 4, false)]
    public void IsWithinBoundsShouldReturnWhetherPositionIsInsideSurface(
        int positionX,
        int positionY,
        bool expected)
    {
        var surface = new MarsSurface(5, 3);

        Assert.Equal(expected, surface.IsWithinBounds(positionX, positionY));
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(1, 0, false)]
    [InlineData(0, 1, false)]
    [InlineData(-1, 0, false)]
    [InlineData(0, -1, false)]
    public void IsWithinBoundsShouldSupportZeroSizedSurface(
        int positionX,
        int positionY,
        bool expected)
    {
        var surface = new MarsSurface(0, 0);

        Assert.Equal(expected, surface.IsWithinBounds(positionX, positionY));
    }
}
