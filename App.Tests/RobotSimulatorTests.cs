using App;
using Xunit;

namespace App.Tests;

public sealed class RobotSimulatorTests
{
    [Fact]
    public void MoveFowardOutsideSurfaceShouldMarkRobotAsLost()
    {
        var surface = new MarsSurface(5, 3);
        var simulator = new RobotSimulator(surface);
        var robot = new Robot(5, 3, Direction.North);

        simulator.MoveForward(robot);

        Assert.True(robot.IsLost);
    }
}