namespace App
{
    public class Robot
    {
        public int X {get; private set;}
        public int Y {get; private set;}

        public Direction Direction {get; set;}

        public bool IsLost {get; set;}

        private readonly DirectionHelper _directionHelper = new ();

        public Robot(int x, int y, Direction direction)
        {
            X = x;
            Y = y;
            Direction = direction;
        }

        public void TurnRight()
        {
            Direction = _directionHelper.TurnRight(Direction);
        }

        public void TurnLeft()
        {
            Direction = _directionHelper.TurnLeft(Direction);
        }

        public void MarkAsLost()
        {
            IsLost = true;
        }

        public (int X, int Y) GetNextPosition()
        {
            return Direction switch
            {
                Direction.North => (X, Y + 1),
                Direction.East => (X + 1, Y),
                Direction.South => (X, Y - 1),
                Direction.West => (X- 1, Y), 
                _ => (X, Y)                         
            };
        }

        public void MoveForward()
        {
            var nextPosition = GetNextPosition();

            X = nextPosition.X;
            Y = nextPosition.Y;
        }

    }
}