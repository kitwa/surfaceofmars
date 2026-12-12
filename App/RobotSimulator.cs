namespace App
{
    public class RobotSimulator
    {
        private readonly MarsSurface _surface;
        private readonly List<string> _scents = new();

        public RobotSimulator(MarsSurface surface)
        {
            _surface = surface;
        }

        public void MoveForward(Robot robot)
        {
            var nextPosition = robot.GetNextPosition();

            if(_surface.IsWithinBounds(nextPosition.X, nextPosition.Y))
            {
                robot.MoveForward();
                return;
            }

            string scent = $"{robot.X},{robot.Y},{robot.Direction}";

            if(_scents.Contains(scent))
            {
                return;
            }

            _scents.Add(scent);
            robot.MarkAsLost();

        }

    }
}