namespace App
{
    /// <summary>
    /// Simulates robots moving on a rectangular Martian grid.
    ///
    /// See instructions.md for the full problem statement (grid definition,
    /// L/R/F commands, LOST robots and the scent rule).
    /// </summary>
    public static class MarsMission
    {
        /// <summary>
        /// Processes the input and returns one formatted result per robot.
        /// </summary>
        /// <param name="input">
        /// The first entry is the upper-right grid coordinate (e.g. "5 3").
        /// Each robot then contributes two entries: its starting state
        /// (e.g. "1 1 E") followed by its instruction string (e.g. "RFRFRFRF").
        /// </param>
        /// <returns>
        /// One string per robot in input order. Each entry has the form
        /// "x y O" or "x y O LOST" when the robot was lost.
        /// </returns>
        public static string[] Run(string[] input)
        {
            ArgumentNullException.ThrowIfNull(input);

            if (input.Length == 0)
            {
                return Array.Empty<string>();
            }

            (int maximumHorizontalCoordinate, int maximumVerticalCoordinate) =
                ParseCoordinates(input[0]);
            HashSet<(int HorizontalCoordinate, int VerticalCoordinate)> scentedCoordinates = [];
            List<string> finalRobotStates = [];

            for (int inputIndex = 1; inputIndex < input.Length; inputIndex += 2)
            {
                string[] startingStateParts = input[inputIndex].Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries);
                int horizontalCoordinate = int.Parse(startingStateParts[0]);
                int verticalCoordinate = int.Parse(startingStateParts[1]);
                char orientation = startingStateParts[2][0];
                bool isLost = false;

                foreach (char instruction in input[inputIndex + 1])
                {
                    if (instruction == 'L')
                    {
                        orientation = TurnLeft(orientation);
                        continue;
                    }

                    if (instruction == 'R')
                    {
                        orientation = TurnRight(orientation);
                        continue;
                    }

                    (int nextHorizontalCoordinate, int nextVerticalCoordinate) = MoveForward(
                        horizontalCoordinate,
                        verticalCoordinate,
                        orientation);
                    bool wouldLeaveGrid =
                        nextHorizontalCoordinate < 0 ||
                        nextHorizontalCoordinate > maximumHorizontalCoordinate ||
                        nextVerticalCoordinate < 0 ||
                        nextVerticalCoordinate > maximumVerticalCoordinate;

                    if (!wouldLeaveGrid)
                    {
                        horizontalCoordinate = nextHorizontalCoordinate;
                        verticalCoordinate = nextVerticalCoordinate;
                        continue;
                    }

                    bool currentCoordinateIsScented = scentedCoordinates.Contains(
                        (horizontalCoordinate, verticalCoordinate));
                    if (currentCoordinateIsScented)
                    {
                        continue;
                    }

                    scentedCoordinates.Add((horizontalCoordinate, verticalCoordinate));
                    isLost = true;
                    break;
                }

                string lostSuffix = isLost ? " LOST" : string.Empty;
                finalRobotStates.Add(
                    $"{horizontalCoordinate} {verticalCoordinate} {orientation}{lostSuffix}");
            }

            return finalRobotStates.ToArray();
        }

        private static (int HorizontalCoordinate, int VerticalCoordinate) ParseCoordinates(
            string coordinates)
        {
            string[] coordinateParts = coordinates.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            return (int.Parse(coordinateParts[0]), int.Parse(coordinateParts[1]));
        }

        private static char TurnLeft(char orientation)
        {
            return orientation switch
            {
                'N' => 'W',
                'W' => 'S',
                'S' => 'E',
                'E' => 'N',
                _ => throw new ArgumentOutOfRangeException(
                    nameof(orientation),
                    orientation,
                    "Orientation must be N, E, S, or W."),
            };
        }

        private static char TurnRight(char orientation)
        {
            return orientation switch
            {
                'N' => 'E',
                'E' => 'S',
                'S' => 'W',
                'W' => 'N',
                _ => throw new ArgumentOutOfRangeException(
                    nameof(orientation),
                    orientation,
                    "Orientation must be N, E, S, or W."),
            };
        }

        private static (int HorizontalCoordinate, int VerticalCoordinate) MoveForward(
            int horizontalCoordinate,
            int verticalCoordinate,
            char orientation)
        {
            return orientation switch
            {
                'N' => (horizontalCoordinate, verticalCoordinate + 1),
                'E' => (horizontalCoordinate + 1, verticalCoordinate),
                'S' => (horizontalCoordinate, verticalCoordinate - 1),
                'W' => (horizontalCoordinate - 1, verticalCoordinate),
                _ => throw new ArgumentOutOfRangeException(
                    nameof(orientation),
                    orientation,
                    "Orientation must be N, E, S, or W."),
            };
        }
    }
}