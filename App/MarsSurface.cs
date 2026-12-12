namespace App
{
    public class MarsSurface
    {
        public int MaxX {get;}
        public int MaxY {get;}

        public MarsSurface(int maxX, int maxY)
        {
            MaxX = maxX;
            MaxY = maxY;
        }

        public bool IsWithinBounds(int x, int y)
        {
            return x >= 0 && x <= MaxX &&
                    y >= 0 && y <= MaxY;
        }
    }


}