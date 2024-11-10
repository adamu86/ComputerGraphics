using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BezierCurve
{
    public partial class MainWindow : Window
    {
        private List<Point> points = [];
        private List<Ellipse> circles = [];
        private Data d;

        [DllImport("Kernel32")]
        public static extern void AllocConsole();

        [DllImport("Kernel32", SetLastError = true)]
        public static extern void FreeConsole();

        public MainWindow()
        {
            InitializeComponent();
            AllocConsole();
            d = new Data();
            DataContext = d;
        }

        private void CanvasMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is Canvas)
            {
                Point newPoint = e.GetPosition(Canvas);
                points.Add(newPoint);
                DrawPoint(newPoint);
            }
        }

        private void DrawPoint(Point point)
        {
            Ellipse newPoint = new() { Width = 10, Height = 10, Fill = Brushes.Red };
            Canvas.SetLeft(newPoint, point.X - (newPoint.Width / 2));
            Canvas.SetTop(newPoint, point.Y - (newPoint.Height / 2));
            Canvas.Children.Add(newPoint);
            circles.Add(newPoint);

            newPoint.MouseMove += MovePoint;
            newPoint.MouseDown += PlacePoint;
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
            if (d.NewX is int && d.NewY is int)
            {
                Point newPoint = new() { X = (double)d.NewX, Y = (double)d.NewY };
                points.Add(newPoint);
                DrawPoint(newPoint);
                d.NewX = null; d.NewY = null;
            }
        }

        private void ClearCanvas(object sender, RoutedEventArgs e)
        {
            Canvas.Children.Clear();
            points.Clear();
            circles.Clear();
        }
    }
}