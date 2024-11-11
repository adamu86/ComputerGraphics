using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace BezierCurve
{
    public partial class MainWindow : Window
    {
        private List<Point> points = [];
        private Ellipse tempPoint;
        private List<Ellipse> circles = [];
        private Data d;

        public MainWindow()
        {
            InitializeComponent();
            d = new Data();
            DataContext = d;
        }

        private void CanvasMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {                
            Point newPoint = e.GetPosition(Canvas);
            if (tempPoint != null) {
                tempPoint.Fill = Brushes.Red;
                tempPoint = null;
            }

            if (e.OriginalSource is Canvas) {
                d.SelectedX = null;
                d.SelectedY = null;
                DrawPoint(newPoint);
            } else if (e.OriginalSource is Ellipse) {
                d.SelectedX = (int)newPoint.X;
                d.SelectedY = (int)newPoint.Y;
                tempPoint = (Ellipse)e.OriginalSource;
                tempPoint.Fill = Brushes.BlueViolet;
            }
        }

        private void DrawPoint(Point point)
        {
            if (d.Degree > -1 && points.Count <= d.Degree) {
                Ellipse newPoint = new() { Width = 10, Height = 10, Fill = Brushes.Red };
                Canvas.SetLeft(newPoint, point.X - (newPoint.Width / 2));
                Canvas.SetTop(newPoint, point.Y - (newPoint.Height / 2));
                Canvas.Children.Add(newPoint);
                Canvas.SetZIndex(newPoint, 2);
                points.Add(point);
                circles.Add(newPoint);

                newPoint.MouseMove += MovePoint;
                newPoint.MouseDown += PlacePoint;

                foreach (Point p in points) {
                    HelpCurve.Points.Add(p);
                }

                if (points.Count - 1 == d.Degree) {
                    ReDrawBezierCurve();
                }
            }
        }

        private void MovePoint(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                Ellipse movedPoint = (Ellipse)sender;
                Point point = e.GetPosition(Canvas);
                int pointIndex = circles.IndexOf(movedPoint);
                if (pointIndex >= 0 && 
                    (point.X > 0 && point.X < Canvas.ActualWidth) && 
                    (point.Y > 0 && point.Y < Canvas.ActualHeight))
                {
                    points[pointIndex] = point;
                    Canvas.SetLeft(movedPoint, point.X - (movedPoint.Width / 2));
                    Canvas.SetTop(movedPoint, point.Y - (movedPoint.Height / 2));
                    if (tempPoint != null) {
                        d.SelectedX = (int)point.X;
                        d.SelectedY = (int)point.Y;
                    }
                    if (points.Count - 1 == d.Degree) {
                        ReDrawBezierCurve();
                    }

                    HelpCurve.Points.Clear();
                    foreach (Point p in points) {
                        HelpCurve.Points.Add(p);
                    }
                }
            }
        }

        private void PlacePoint(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Released)
            {
                Ellipse ellipse = (Ellipse)sender;
                ellipse.ReleaseMouseCapture();
            }
        }

        private void AddPoint(object sender, RoutedEventArgs e)
        {
            if (d.NewX.HasValue && d.NewY.HasValue && d.Degree > -1 && points.Count <= d.Degree) {
                Point newPoint = new(d.NewX.Value, d.NewY.Value);
                points.Add(newPoint);
                DrawPoint(newPoint);
                d.NewX = null;
                d.NewY = null;
            }
        }
        private void RePlacePoint(object sender, RoutedEventArgs e) {
            if (d.SelectedX.HasValue && d.SelectedY.HasValue) {
                int pointIndex = circles.IndexOf(tempPoint);
                if (pointIndex >= 0) {
                    Canvas.SetLeft(tempPoint, (int)d.SelectedX - (tempPoint.Width / 2));
                    Canvas.SetTop(tempPoint, (int)(d.SelectedY - (tempPoint.Height / 2)));
                    points[pointIndex] = new Point((int)d.SelectedX, (int)d.SelectedY);
                    ReDrawBezierCurve();
                }
            }
        }

        private void ClearCanvas(object sender, RoutedEventArgs e)
        {
            tempPoint = null; d.Degree = null; d.SelectedX = null; d.SelectedY = null;
            points.Clear();
            circles.Clear();
            Canvas.Children.Clear();
            Curve.Points.Clear();
            HelpCurve.Points.Clear();
            Canvas.Children.Add(Curve);
            Canvas.Children.Add(HelpCurve);
        }

        private void ReDrawBezierCurve() {
            Curve.Points.Clear();
            HelpCurve.Points.Clear();

            int n = points.Count - 1;

            for (double t = 0.00; t <= 1; t+=0.001) {
                double sumX = 0.0, sumY = 0.0;
                for (int i = 0; i <= n; i++) {
                    double newtonBinomial = Factorial(n) / (Factorial(i) * Factorial(n - i));
                    double bernsteinPolynomial = newtonBinomial * Math.Pow(t, i) * Math.Pow(1 - t, n - i);

                    sumX += bernsteinPolynomial * points[i].X;
                    sumY += bernsteinPolynomial * points[i].Y;
                }
                Curve.Points.Add(new Point(sumX, sumY));
            }

            foreach (Point p in points) {
                HelpCurve.Points.Add(p);
            }
        }

        private double Factorial(double number) {
            if (number == 0 || number == 1) return 1;
            double factorial = 1;
            for (int i = 2; i <= number; i++) {
                factorial *= i;
            }
            return factorial;
        }
    }
}