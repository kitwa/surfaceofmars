namespace App
{
    public class DirectionHelper
    {
        public Direction TurnRight(Direction direction)
        {
            return (Direction)(((int)direction + 1) % 4);
        }

        public Direction TurnLeft(Direction direction)
        {
            return (Direction)(((int)direction + 3) % 4);
        }

        public Direction FromString(string direction)
        {
            return direction switch
            {
                "N" => Direction.North,
                "E" => Direction.East,
                "S" => Direction.South,
                "W" => Direction.West,
                _ => throw new ArgumentException("Invalid direction")
            };
        }

        public string ToString(Direction direction)
        {
            return direction switch
            {
                Direction.North => "N",
                Direction.East => "E",
                Direction.South => "S",
                Direction.West => "W",
                _ => throw new ArgumentException("Invalid direction")
            };
        }
    }
}
