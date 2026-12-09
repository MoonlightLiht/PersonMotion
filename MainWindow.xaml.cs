using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Excel = Microsoft.Office.Interop.Excel;

namespace PersonMotion
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool isMoving = false;
        bool isJumping = false;

        Point start = Point.Empty;
        Point finish = Point.Empty;

        const int multiplier = 1;

        double speed = double.NaN;
        double acceleration = double.NaN;

        double _stepSpeed = double.NaN;
        double _stepAcceleration = double.NaN;

        System.Timers.Timer timer = new System.Timers.Timer();

        double interval = double.NaN;

        LinearMotion linMotion = null;
        JumpMotion jumMotion = null;
        Human person = null;

        List<Tuple<string, Point>> extendedTrajectory = new List<Tuple<string, Point>>();

        public MainWindow()
        {
            InitializeComponent();

            int count = 0;

            canvas1.Focusable = true;

            WindowState = WindowState.Maximized;

            SynchronizationContext uiContext = SynchronizationContext.Current;

            timer.Interval = 30;

            interval = timer.Interval + 3;

            timer.Elapsed += (s, e) =>
            {

                bool x = Motion.XProportion >= 0 ? Motion.Trajectory[Motion.Trajectory.Count - 1].X >= finish.X : Motion.Trajectory[Motion.Trajectory.Count - 1].X <= finish.X;

                bool y = Motion.YProportion >= 0 ? Motion.Trajectory[Motion.Trajectory.Count - 1].Y >= finish.Y : Motion.Trajectory[Motion.Trajectory.Count - 1].Y <= finish.Y;

                if ((x && (y || isJumping)) || (Math.Abs(_stepSpeed) < Math.Abs(_stepAcceleration) && speed > 0))
                {
                    isMoving = false;
                    isJumping = false;
                    timer.Stop();

                    

                    uiContext.Post((_) =>
                    {
                        fileMenu.IsEnabled = true;
                        startMotion.IsEnabled = true;
                        speedMenu.IsEnabled = true;
                        accelerationMenu.IsEnabled = true;
                    }, null);

                    count = 0;
                    
                    MessageBox.Show($"Финальная скорость: {_stepSpeed}");
                    
                    return;
                }

                if (isMoving && !isJumping)
                {
                    uiContext.Send((_) => DrawPerson(person, linMotion, _stepSpeed), null);
                    _stepSpeed += _stepAcceleration;
                }

                if (isJumping && jumMotion != null)
                {
                    uiContext.Send((_) => DrawPerson(person, jumMotion, _stepSpeed), null);
                    _stepSpeed += _stepAcceleration / 3;

                }

                if (isJumping && jumMotion?.Progress == Progress.End)
                {
                    isJumping = false;
                }

                count++;

                extendedTrajectory.Add(Tuple.Create(((e.SignalTime.Minute * 1000 * 60) + (e.SignalTime.Second * 1000) + e.SignalTime.Millisecond).ToString(), Motion.Trajectory[Motion.Trajectory.Count - 1]));
            };

            canvas1.Focus();
        }

        public Point DrawPerson(Human person, Motion motion, double distance)
        {
            canvas1.Children.Remove("image");

            Point nextStep = motion.UpdatePosition(distance);

            BitmapImage persImage = person.MakeMove(nextStep, motion.Progress);

            //Ellipse l = new Ellipse()
            //{
            //    Width = 1,
            //    Height = 1,
            //    Fill = Brushes.Red
            //};

            //Canvas.SetLeft(l, nextStep.X);
            //Canvas.SetBottom(l, nextStep.Y);
            //canvas1.Children.Add(l);

            Image image = new Image
            {
                Source = persImage,
                Width = 60,
                Height = 100,
                Uid = "image"
            };

            Canvas.SetLeft(image, nextStep.X - 30);
            Canvas.SetBottom(image, nextStep.Y - 4);       // 3 пикселя - расстояние от конца изображения до ноги
            canvas1.Children.Add(image);

            return nextStep;
        }

        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            UIElementCollection col = canvas1.Children;

            if (col.ContainsAll("start", "finish"))
            {
                e.Handled = true;
                return;
            }

            System.Windows.Point position = e.GetPosition(canvas1);

            if (col.Contains("start"))
            {
                Ellipse l = new Ellipse()
                {
                    Width = 10,
                    Height = 10,
                    Fill = Brushes.Red,
                    Uid = "finish"
                };
                Canvas.SetLeft(l, position.X - 5);
                Canvas.SetTop(l, position.Y - 5);
                canvas1.Children.Add(l);

                finish = new Point(position.X, canvas1.ActualHeight - position.Y);
            }
            else
            {
                Ellipse l = new Ellipse()
                {
                    Width = 10,
                    Height = 10,
                    Fill = Brushes.Green,
                    Uid = "start"
                };
                Canvas.SetLeft(l, position.X - 5);
                Canvas.SetTop(l, position.Y - 5);
                canvas1.Children.Add(l);

                start = new Point(position.X, canvas1.ActualHeight - position.Y);
            }
        }

        private void Canvas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && isMoving && !isJumping)
            {
                isJumping = true;

                foreach (UIElement element in canvas1.Children)
                    if (element.Uid == "image")
                    {
                        jumMotion = new JumpMotion(new Point(Canvas.GetLeft(element) + 30, Canvas.GetBottom(element) + 4));
                        break;
                    }
            }

            if (e.Key == Key.Delete && !isMoving)                  // Добавить в справку инфо об удалении точек старта и финиша по del
            {
                UIElementCollection col = canvas1.Children;
                for (int i = 0; i < col.Count; i++)
                {
                    if (col[i].Uid == "start")
                    {
                        col.RemoveAt(i);
                        start = Point.Empty;
                    }
                    if (i < col.Count && col[i].Uid == "finish")
                    {
                        col.RemoveAt(i);
                        finish = Point.Empty;
                    }
                }
            }
        }

        private void saveFileMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (canvas1.Children.Count < 3 || extendedTrajectory.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Excel.Application excelApp = new Excel.Application();
            excelApp.Visible = true;
            Excel.Workbook workbook = excelApp.Workbooks.Add();
            Excel.Worksheet worksheet = workbook.ActiveSheet;

            try 
            {
                worksheet.Cells.NumberFormat = "@";

                worksheet.Cells[1, 1] = "Начальная точка";      // [строка, столбец]
                worksheet.Cells[1, 2] = "Конечная точка";       // _STEP / timer.Interval * 1000
                worksheet.Cells[1, 3] = "Начальная скорость";
                worksheet.Cells[1, 4] = "Ускорение";
                worksheet.Cells[1, 5] = "Конечная скорость";

                MessageBox.Show(start.ToString());
                worksheet.Cells[2, 1] = start.ToString();
                worksheet.Cells[2, 2] = finish.ToString();
                worksheet.Cells[2, 3] = (speed / multiplier).ToString();
                worksheet.Cells[2, 4] = (acceleration / multiplier).ToString();
                worksheet.Cells[2, 5] = _stepSpeed.Truncate(2).ToString();

                worksheet.Cells[4, 1] = "Траектория";
                worksheet.Cells[5, 1] = "Время";
                worksheet.Cells[5, 2] = "Точка";

                for (int i = 0; i < extendedTrajectory.Count; i++)
                {
                    worksheet.Cells[6 + i, 1] = extendedTrajectory[i].Item1.ToString();
                    worksheet.Cells[6 + i, 2] = extendedTrajectory[i].Item2.ToString();
                }

                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";

                if (dialog?.ShowDialog() ?? false)
                    workbook.SaveAs(dialog.FileName);
                else
                    MessageBox.Show("Файл Excel не был сохранен");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Во время обработки файла Excel возникла непредвиденная ошибка\n\n" + ex.Message);
            }
            finally
            {
                workbook?.Close();
                excelApp?.Quit();
            }
        }

        private void importFileMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Метод или операция не реализована.");
            return;
        }

        private void clearScreenMenuItem_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            canvas1.Children.Clear();
            start = finish = Point.Empty;

            fileMenu.IsEnabled = true;
            startMotion.IsEnabled = true;
            speedMenu.IsEnabled = true;
            accelerationMenu.IsEnabled = true;
        }

        private void startMotionMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(setSpeed.Text, out _))
                speed = double.Parse(setSpeed.Text) * multiplier;

            if (double.TryParse(setAcceleration.Text, out _))
                acceleration = double.Parse(setAcceleration.Text) * multiplier;

            if (Point.IsEmpty(start) || Point.IsEmpty(finish) || double.IsNaN(speed) || double.IsNaN(acceleration) || (speed == 0 && acceleration == 0))
            {
                string error = "";

                if (Point.IsEmpty(start))
                {
                    error += "Начальная точка движения не задана\n";
                }
                if (Point.IsEmpty(finish))
                {
                    error += "Конечная точка движения не задана\n";
                }
                if (double.IsNaN(speed))
                {
                    error += "Скорость не задана или задана неверно\n";
                }
                if (double.IsNaN(acceleration))
                {
                    error += "Ускорение не задано или задано неверно\n";
                }
                if (speed == 0 && acceleration == 0)
                {
                    error += "Указаны нулевые скорость и ускорение, движение не возможно. Измените значения\n";
                }

                MessageBox.Show(error.Trim('\n'), "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (speed <= 0 && acceleration <= 0)
            {
                MessageBoxResult dialogResult = MessageBox.Show("Указаны отрицательная скорость и ускорение, хотите ли вы поменять начальную и конечную точку местами?", "", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (dialogResult != MessageBoxResult.Yes)
                {
                    MessageBox.Show("Некорректный ввод", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Point tempPoint = new Point(start);
                start = finish;
                finish = tempPoint;

                speed = Math.Abs(speed);
                acceleration = Math.Abs(acceleration);

                setSpeed.Text = speed.ToString();
                setAcceleration.Text = acceleration.ToString();

                canvas1.Children.Remove("start");

                Ellipse l = new Ellipse()
                {
                    Width = 10,
                    Height = 10,
                    Fill = Brushes.Green,
                    Uid = "start"
                };
                Canvas.SetLeft(l, start.X - 5);
                Canvas.SetTop(l, canvas1.ActualHeight - start.Y - 5);
                canvas1.Children.Add(l);

                canvas1.Children.Remove("finish");

                Ellipse l2 = new Ellipse()
                {
                    Width = 10,
                    Height = 10,
                    Fill = Brushes.Red,
                    Uid = "finish"
                };
                Canvas.SetLeft(l2, finish.X - 5);
                Canvas.SetTop(l2, canvas1.ActualHeight - finish.Y - 5);
                canvas1.Children.Add(l2);
            }

            fileMenu.IsEnabled = false;
            startMotion.IsEnabled = false;
            speedMenu.IsEnabled = false;
            accelerationMenu.IsEnabled = false;

            Motion.Configure(start, finish, speed, acceleration, interval);
            extendedTrajectory.Clear();

            linMotion = new LinearMotion(start, finish);
            person = new Human(start, finish);

            _stepSpeed = speed * interval / 1000;
            _stepAcceleration = acceleration * interval / 1000;

            isMoving = true;

            timer.Start();
        }

        private void textBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.Text = textBox.Text.Replace('.', ',');

                if (!double.TryParse(textBox.Text, out _) && textBox.Text != "")
                {
                    MessageBox.Show("Введенное значение не является числом, пожалуйста введите число", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    textBox.Focus();
                    e.Handled = true;
                }
            }
        }

        private void helpMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Программа для реализации симуляции движения человека в пространстве с визуальным отображением 3/4." +
                "\nПрограмма получает на вход начальную и конечную точки движения через клик по экрану, а также начальные скорость и ускорение.", "Справка", MessageBoxButton.OK, MessageBoxImage.Information);
            
            MessageBox.Show("Интерфейс:\n" +
                "1) Файл - пункт меню(кнопка) для получения выкатного списка:\n" +
                "   1.1) Сохранить файл - загрузить данные текущего (оконченного) движения в файл Excel.\n" +
                "   1.2) Загрузить файл- получить данные для симуляции движения из файла Excel подходящей разметки.\n\n" +
                "2) Очистка - пункт меню(кнопка) для  удаления элементов отображения движения.\n\n" +
                "3) Начать движение- пункт меню(кнопка) для начала симуляции(после установки точек начала и конца, скорости и ускорения).\n\n" +
                "4 и 5) Скорость и ускорение - пункты меню, выкатной текстбокс для ввода.\n\n" +
                "6) Справка - вы здесь.\n\n" +
                "7) Поле на форме Ловандового-пудрового цвета - место для размещения старта и финиша кликом мышки.\n\n" +
                "8) Нажатие клавиши \"пробел\" для добавления параболлического прыжка в движение.", "Справка", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void supportMenuItem_Click(Object sender, RoutedEventArgs e)
        {
            if (Point.IsEmpty(start) || Point.IsEmpty(finish) || double.IsNaN(speed) || double.IsNaN(acceleration))
            {
                string error = "";

                if (Point.IsEmpty(start))
                {
                    error += "Начальная точка движения не задана\n";
                }
                if (Point.IsEmpty(finish))
                {
                    error += "Конечная точка движения не задана\n";
                }
                if (double.IsNaN(speed))
                {
                    error += "Скорость не задана или задана неверно\n";
                }
                if (double.IsNaN(acceleration))
                {
                    error += "Ускорение не задано или задано неверно\n";
                }

                MessageBox.Show(error.Trim('\n'), "Недостаточно данных для расчета", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                string context = "";
                if (isJumping)
                {
                    context = $"Текущая скорость = предыдущая скорость + ускорение/3 \n{_stepSpeed + _stepAcceleration/3} = {_stepSpeed} + {_stepAcceleration/3}";
                }
                else
                {
                    context = $"Текущая скорость = предыдущая скорость + ускорение \n{_stepSpeed + _stepAcceleration} = {_stepSpeed} + {_stepAcceleration}";
                }

                MessageBox.Show("Расчет скорости производится по формуле: V=Vo + A*t,\n"+
                    "где V - ожидаемая скорость(по окончании движения), Vo - начальная скорость\n"+
                    "A - ускорение, t - время\n"+
                    "Т.к. время не известно, то расчет оканчивается при достижении точки финиша\n"+
                    "или при нулевой скорости (если ускорение отрицательно)\n"+
                    "Процесс же изменения скорости дискретный, с шагом в 30мс, для лучшей точности: \n"+
                    "скорость текущая = скорость предыдущая(30мс назад) + ускорение * 0,03(т.к. ускорение за секунду, а 30 мс = 0,03с) \n"+
                    context, "Справка", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void exitMenuItem_Click(Object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
