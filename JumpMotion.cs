using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonMotion
{
    public class JumpMotion : Motion
    {
        private const double _jumpTime = 500;   // время прыжка в милисекундах 

        private const double _jumpHigh = _jumpTime / 10;

        private readonly double _stepsAmount = _jumpTime / TimerInterval;

        private double _xOffset;

        private bool _isFirst = true;

        private Point _startPoint;

        private Point _previousLinearPoint;

        private double _previousY;

        private int _step;

        public override Progress Progress { get; protected set; } = Progress.Unknown;

        public JumpMotion(Point start)
        {
            _startPoint = start;
            _step = 1;
            _previousLinearPoint = _startPoint;
        }

        public override Point UpdatePosition(double distance) // distance - скорость V (шага) без ускорения A
        {
            if (_isFirst)
            {
                _isFirst = false;
                _xOffset = XProportion * distance; //смещение по х
                Progress = Progress.LessThanHalf;
            }

            double Px = Math.PI / (_xOffset * _stepsAmount);  // отношение растяжения Синусоиды от эталонной к требуемой

            _previousLinearPoint = LinearMotion.NextPosition(_previousLinearPoint, distance);  // вычисление текущей точки и перезапись в предыдущую

                    // Math.Sin(xOffset * Px * _step) + _previousPoint.Y; - вычисление точки по синусоиде со смещением относительно линейного движения

            Point nextPoint = new Point(_previousLinearPoint.X, Math.Sin(_xOffset * Px * _step) * _jumpHigh + _previousLinearPoint.Y);

            if (_step > _stepsAmount / 2)
            {
                Progress = Progress.MoreThanHalf;
            }

            _previousY = nextPoint.Y;

            if (Math.Abs(_previousLinearPoint.Y - nextPoint.Y) < 2)
            {
                Progress = Progress.End;
                nextPoint.Y = _previousLinearPoint.Y;
            }

            _step++;

            Trajectory.Add(nextPoint);

            return nextPoint;
        }
    }
}
