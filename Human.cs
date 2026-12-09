using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace PersonMotion
{
    public class Human
    {
        public Point CurrentPosition { get; private set; }

        private const int _stepSize = 30 * 2;  // кол-во шагов для полной смены цикла (30 шагов один шаг человека)

        private double _distanceToMove = _stepSize;  // переменная отражающая текущий шаг (доходит до 0 и становится снова _stepSize)

        public bool IsJumping { get; private set; } = false;

        private readonly BitmapImage step1;
        private readonly BitmapImage step2;
        private readonly BitmapImage jumpUp;
        private readonly BitmapImage jumpDown;

        public Human(Point start, Point finish)
        {
            if (start.X > finish.X)
            {
                step1 = new BitmapImage(new Uri("pack://application:,,,/Image/1step.png", UriKind.Absolute));
                step2 = new BitmapImage(new Uri("pack://application:,,,/Image/2step.png", UriKind.Absolute));
                jumpUp = new BitmapImage(new Uri("pack://application:,,,/Image/1jump.png", UriKind.Absolute));
                jumpDown = new BitmapImage(new Uri("pack://application:,,,/Image/2jump.png", UriKind.Absolute));
            }
            else
            {
                step1 = new BitmapImage(new Uri("pack://application:,,,/Image/step1.png", UriKind.Absolute));
                step2 = new BitmapImage(new Uri("pack://application:,,,/Image/step2.png", UriKind.Absolute));
                jumpUp = new BitmapImage(new Uri("pack://application:,,,/Image/jump1.png", UriKind.Absolute));
                jumpDown = new BitmapImage(new Uri("pack://application:,,,/Image/jump2.png", UriKind.Absolute));
            }
        }

        public BitmapImage MakeMove(Point newPosition, Progress progress)
        {
            _distanceToMove -= Point.CalculateDistance(CurrentPosition, newPosition);

            CurrentPosition = newPosition;

            if (_distanceToMove < 0)
                _distanceToMove = _stepSize;

            if (progress > Progress.Start)
            {
                if (_distanceToMove != _stepSize)
                    _distanceToMove = _stepSize;

                return progress >= Progress.Half ? jumpDown : jumpUp;
            }

            return _distanceToMove >= _stepSize / 2 ? step1 : step2;
        }
    }
}
