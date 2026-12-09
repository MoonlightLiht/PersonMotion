using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PersonMotion
{
    public abstract class Motion
    {
        public static double Speed { get; private set; }

        public static double Acceleration { get; private set; }

        public static double XProportion { get; private set; }

        public static double YProportion { get; private set; }

        public static double TimerInterval { get; private set; }

        public abstract Progress Progress { get; protected set; }

        public static List<Point> Trajectory { get; } = new List<Point>();

        public abstract Point UpdatePosition(double distance);

        public static void Configure(Point start, Point finish, double speed, double acceleration, double timerInterval)
        {
            CalculateProportion(start, finish).Deconstruct(out double xp, out double yp);
            
            XProportion = xp;
            YProportion = yp;
            Speed = speed;
            Acceleration = acceleration;
            TimerInterval = timerInterval;

            Trajectory.Clear();
        }

        private static Tuple<double, double> CalculateProportion(Point start, Point finish)
        {
            double distance = Point.CalculateDistance(start, finish);

            //_xProportion = (finish.X - start.X) / distance;  // отношение изменения перемещения человека по оси x к перемещению в пррстранстве
            //_yProportion = (finish.Y - start.Y) / distance;  // отношение изменения перемещения человека по оси y к перемещению в пррстранстве
            
            return Tuple.Create((finish.X - start.X) / distance, (finish.Y - start.Y) / distance);
        }
    }

    public enum Progress
    {
        Unknown = -1,
        Start = 0,
        LessThanHalf = 25,
        Half = 50,
        MoreThanHalf = 75,
        End = 100
    }
}
