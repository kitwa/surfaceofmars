## Martian Robots

A C# console application for the Martian Robots challenge. Robots move on a rectangular grid using `L` (turn left), `R` (turn right), and `F` (move forward). Robots that leave the grid are marked `LOST`.

The full challenge description is in `instructions.md`.

## Requirements

- **SDK:** .NET 9 SDK. Both projects target `net9.0`.
- **Test dependencies:** Restored through NuGet when building or testing.

## Build, run, and test

Run these commands from the repository root:

```bash
dotnet build
dotnet run --project App
dotnet test
```

The console application runs the sample input embedded in `App/Program.cs`. It does not currently read input from the console or a file.

## Sample

The embedded input is:

```text
5 3
1 1 E
RFRFRFRF
3 2 N
FRRFLLFFRRFLL
0 3 W
LLFFFLFLFL
```

The expected output from the challenge is:

```text
1 1 E
3 3 N LOST
2 3 S
```

The first input entry contains the upper-right grid coordinates. Each robot then has two entries: its starting coordinates and orientation, followed by its instructions. Grid boundaries include both zero and the maximum coordinates.

## Current implementation

- **`App/MarsMission.cs`:** Provides `MarsMission.Run(string[] input)`, which parses input, processes robots sequentially, and returns formatted results. Scents are stored by coordinate and shared between robots within one call. A lost robot stops processing instructions; a scented position prevents another unsafe forward move.
- **`App/Program.cs`:** Calls `MarsMission.Run` with the sample input and prints each result.
- **`App/Direction.cs`:** Defines the four compass directions.
- **`App/DirectionHelper.cs`:** Handles left and right turns and conversion between directions and their string representations.
- **`App/Robot.cs`:** Stores robot state, handles turning, calculates the next position, moves forward, and marks a robot as lost. It does not check surface boundaries itself.
- **`App/MarsSurface.cs`:** Stores maximum coordinates and checks whether a position is within the inclusive boundaries.
- **`App/RobotSimulator.cs`:** Checks a robot's next position against a surface before moving. An unsafe move marks the robot as lost unless a matching scent already exists.

### Current integration and scent behavior

The console execution path uses `MarsMission.Run` directly. It does not currently use `Robot`, `MarsSurface`, or `RobotSimulator`.

There are two scent implementations:

- **`MarsMission`:** Identifies a scent by coordinates only; scents last for one call to `Run`.
- **`RobotSimulator`:** Identifies a scent by coordinates and direction; scents last for the lifetime of the simulator instance.

## Tests

The `App.Tests` project uses xUnit and references `App`.

- **`MarsMissionTests.cs`:** Tests `DirectionHelper` turns and string conversions. Despite the filename, these tests do not call `MarsMission.Run`.
- **`RobotTests.cs`:** Tests initial state, turning, and forward movement in all four directions, including preservation of orientation during movement.
- **`MarsSurfaceTests.cs`:** Tests initial bounds, inclusive edges, out-of-bounds coordinates, and a zero-sized surface.
- **`RobotSimulatorTests.cs`:** Tests that moving north from the upper-right corner marks a robot as lost.

The current test files do not include sample-output acceptance tests or scent-behavior tests. Run `dotnet test` to check the current results; no passing-test status is asserted here.
