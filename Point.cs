using System;

namespace PersonMotion
{
    public struct Point
    {
        public double X { get; set; }

        public double Y { get; set; }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public Point(Point point) : this(point.X, point.Y)
        {

        }

        //public Point(System.Windows.Point sysWinPoint) : this(sysWinPoint.X, sysWinPoint.Y)
        //{

        //}

        public static readonly Point Empty = new Point(double.NaN, double.NaN);

        public static double CalculateDistance(Point start, Point end)
        {
            return Math.Sqrt(Math.Pow(end.X - start.X, 2) + Math.Pow(end.Y - start.Y, 2));
        }

        public static bool IsEmpty(Point point)
        {
            return double.IsNaN(point.X) && double.IsNaN(point.Y);
        }

        public static bool operator >(Point left, Point right)
        {
            return left.X > right.X && left.Y > right.Y;
        }

        public static bool operator <(Point left, Point right)
        {
            return left.X < right.X && left.Y < right.Y;
        }

        public static bool operator >=(Point left, Point right)
        {
            return left.X >= right.X && left.Y >= right.Y;
        }

        public static bool operator <=(Point left, Point right)
        {
            return left.X <= right.X && left.Y <= right.Y;
        }

        public static bool operator ==(Point left, Point right)
        {
            return left.X == right.X && left.Y == right.Y;
        }

        public static bool operator !=(Point left, Point right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return $"{X.Truncate(2)}:{Y.Truncate(2)}";
        }
    }
}
