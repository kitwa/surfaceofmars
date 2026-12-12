using App;
using Xunit;

namespace App.Tests;

public sealed class RobotTests
{
    [Fact]
    public void ConstructorShouldInitializeRobot()
    {
        var robot = new Robot(1, 2, Direction.North);
        
        Assert.Equal(1, robot.X);
        Assert.Equal(2, robot.Y);
        Assert.Equal(Direction.North, robot.Direction);
        Assert.False(robot.IsLost);
    }

    [Fact]
    public void TurnRightShouldChangeDirection()
    {
        var robot = new Robot(1, 2, Direction.North);
        robot.TurnRight();

        Assert.Equal(Direction.East, robot.Direction);
    }

    [Fact]
    public void TurnLeftShouldChangeDirection()
    {
        var robot = new Robot(1, 2, Direction.North);
        robot.TurnLeft();

        Assert.Equal(Direction.West, robot.Direction);
    }

    [Theory]
    [InlineData(Direction.North, 2, 3)]
    [InlineData(Direction.East, 3, 2)]
    [InlineData(Direction.South, 2, 1)]
    [InlineData(Direction.West, 1, 2)]
    public void MoveFowardShouldMoveOnePositionInCurrentDirection(
        Direction direction,
        int expectedX,
        int expectedY)
    {
        var robot = new Robot(2, 2, direction);

        robot.MoveForward();

        Assert.Equal(expectedX, robot.X);
        Assert.Equal(expectedY, robot.Y);
        Assert.Equal(direction, robot.Direction);
    }
}