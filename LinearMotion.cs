using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonMotion
{
    public class LinearMotion : Motion
    {
        public Point StartPoint { get; private set; }

        public Point FinishPoint { get; private set; }

        public double FullDistance { get; }

        public override Progress Progress { get; protected set; } = Progress.Unknown;

        public LinearMotion(Point start, Point finish)
        {
            StartPoint = start;
            FinishPoint = finish;

            Trajectory.Add(StartPoint);
        }

        public override Point UpdatePosition(double distance) // distance - скорость V (шага) + ускорение A (шага)
        {
            if (Progress == Progress.Unknown)
                Progress = Progress.Start;

            Point newPoint = NextPosition(Trajectory[Trajectory.Count - 1], distance);

            Trajectory.Add(newPoint);

            return newPoint;
        }

        public static Point NextPosition(Point previousPoint, double distance)
        {
            return new Point(distance * XProportion + previousPoint.X, distance * YProportion + previousPoint.Y);
        }
    }
}
