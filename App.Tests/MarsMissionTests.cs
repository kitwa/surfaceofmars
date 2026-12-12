using App;
using Xunit;

namespace App.Tests;

public sealed class MarsMissionTests
{
    private readonly DirectionHelper _directionHelper = new();

    [Theory]
    [InlineData(Direction.North, Direction.East)]
    [InlineData(Direction.East, Direction.South)]
    [InlineData(Direction.South, Direction.West)]
    [InlineData(Direction.West, Direction.North)]
    public void TurnRightShouldReturnCorrectDirection(Direction current, Direction expected)
    {
        Assert.Equal(expected, _directionHelper.TurnRight(current));
    }

    [Theory]
    [InlineData(Direction.North, Direction.West)]
    [InlineData(Direction.West, Direction.South)]
    [InlineData(Direction.South, Direction.East)]
    [InlineData(Direction.East, Direction.North)]
    public void TurnLeftShouldReturnCorrectDirection(Direction current, Direction expected)
    {
        Assert.Equal(expected, _directionHelper.TurnLeft(current));
    }

    [Theory]
    [InlineData("E", Direction.East)]
    [InlineData("S", Direction.South)]
    [InlineData("W", Direction.West)]
    [InlineData("N", Direction.North)]
    public void FromStringSHouldReturnCorrectDirection(string input, Direction expected)
    {
        Assert.Equal(expected, _directionHelper.FromString(input));
    }

    [Theory]
    [InlineData(Direction.North, "N")]
    [InlineData(Direction.West, "W")]
    [InlineData(Direction.South, "S")]
    [InlineData(Direction.East, "E")]
    public void ToStringShouldReturnCorrectDirection(Direction input, string expected)
    {
        Assert.Equal(expected, _directionHelper.ToString(input));
    }
    
}
