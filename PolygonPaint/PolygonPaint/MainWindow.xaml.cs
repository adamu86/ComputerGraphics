using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PolygonPaint
{
    public partial class MainWindow : Window
    {
        private List<Point> currentPolygonPoints = [];
        private List<Ellipse> currentPolygonCircles = [];
        private Polygon currentPolygon;
        private List<Polygon> polygons = [];
        private Ellipse tempCircle;
        private Point startPoint;
        private Data d;

        [DllImport("Kernel32")]
        public static extern void AllocConsole();

        [DllImport("Kernel32", SetLastError = true)]
        public static extern void FreeConsole();

        public MainWindow()
        {
            InitializeComponent();
            d = new();
            DataContext = d;
            AllocConsole();

        }

        private void AddNewPolygonPoint(object sender, MouseButtonEventArgs e)
        {
            Point point = e.GetPosition(Canvas);
            startPoint = point;
            if (e.OriginalSource is Canvas)
            {
                if (currentPolygon != null)
                {
                    ClearCurrentPolygon();
                }
                AddNewEllipse(point);
            } 

            else if (e.OriginalSource is Polygon polygon)
            {
                ClearCurrentPolygon();
                currentPolygon = polygon;
                currentPolygon.StrokeThickness = 3;

                for (int i = 0; i < currentPolygon.Points.Count; i++)
                {
                    Point selectedPolygonPoint = currentPolygon.Points[i];
                    currentPolygonPoints.Add(selectedPolygonPoint);

                    Ellipse polygonCircle = new() { Width = 10, Height = 10, Fill = Brushes.Red };
                    polygonCircle.MouseMove += MovePolygonPointMouse;
                    currentPolygonCircles.Add(polygonCircle);

                    Canvas.SetLeft(polygonCircle, selectedPolygonPoint.X - polygonCircle.Width / 2);
                    Canvas.SetTop(polygonCircle, selectedPolygonPoint.Y - polygonCircle.Height / 2);
                    Canvas.Children.Add(polygonCircle);
                }
            }
        }

        private void AddNewPolygonPointText(object sender, RoutedEventArgs e)
        {
            if (d.NewX.HasValue && d.NewY.HasValue)
            {
                ClearCurrentPolygon();
                Point point = new() { X = (int)d.NewX, Y = (int)d.NewY };
                AddNewEllipse(point);
                d.NewX = null; d.NewY = null;
            }
        }

        private void AddNewEllipse(Point point)
        {
            Ellipse polygonPoint = new() { Width = 10, Height = 10, Fill = Brushes.Red };

            polygonPoint.MouseMove += MovePoint;

            Canvas.SetZIndex(polygonPoint, 1);
            Canvas.SetLeft(polygonPoint, point.X - polygonPoint.Width / 2);
            Canvas.SetTop(polygonPoint, point.Y - polygonPoint.Height / 2);
            Canvas.Children.Add(polygonPoint);

            currentPolygonPoints.Add(point);
            currentPolygonCircles.Add(polygonPoint);
        }

        private void MovePoint(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && sender is Ellipse ellipse)
            {
                Point point = e.GetPosition(Canvas);
                int pointIndex = currentPolygonCircles.IndexOf(ellipse);
                if (pointIndex >= 0 && 
                    (point.X > 0 && point.X < Canvas.ActualWidth) &&
                    (point.Y > 0 && point.Y < Canvas.ActualHeight))
                {
                    currentPolygonPoints[pointIndex] = point;
                    Canvas.SetLeft(ellipse, point.X - (ellipse.Width / 2));
                    Canvas.SetTop(ellipse, point.Y - (ellipse.Height / 2));
                }
            }
        }

        private void MovePolygonPointMouse(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && sender is Ellipse ellipse)
            {
                Point point = e.GetPosition(Canvas);
                int pointIndex = currentPolygonCircles.IndexOf(ellipse);
                if (pointIndex >= 0 &&
                    (point.X > 0 && point.X < Canvas.ActualWidth) &&
                    (point.Y > 0 && point.Y < Canvas.ActualHeight))
                {
                    currentPolygon.Points[pointIndex] = point;
                    currentPolygonPoints[pointIndex] = point;
                    Canvas.SetLeft(ellipse, point.X - (ellipse.Width / 2));
                    Canvas.SetTop(ellipse, point.Y - (ellipse.Height / 2));
                }
            }
        }

        private void MovePolygonMouse(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && sender is Polygon polygon)
            {
                Point point = e.GetPosition(Canvas);
                double offsetX = point.X - startPoint.X;
                double offsetY = point.Y - startPoint.Y;

                int polygonIndex = polygons.IndexOf(polygon);
                if (polygonIndex >= 0 &&
                    (point.X > 0 && point.X < Canvas.ActualWidth) &&
                    (point.Y > 0 && point.Y < Canvas.ActualHeight))
                {
                    for (int i = 0; i < polygons[polygonIndex].Points.Count; i++)
                    {
                        Point originalPoint = polygons[polygonIndex].Points[i];
                        polygons[polygonIndex].Points[i] = new Point(originalPoint.X + offsetX, originalPoint.Y + offsetY);

                        Ellipse polygonCircle = currentPolygonCircles[i];
                        Canvas.SetLeft(polygonCircle, originalPoint.X + offsetX - polygonCircle.Width / 2);
                        Canvas.SetTop(polygonCircle, originalPoint.Y + offsetY - polygonCircle.Height / 2);
                    }   
                }

                startPoint = point;
            }
        }

        private void AddNewPolygon(object sender, RoutedEventArgs e)
        {
            if (currentPolygonPoints.Count >= 3)
            {
                Polygon polygon = new() { Stroke = Brushes.Black, StrokeThickness = 1, Fill = Brushes.White };
                polygon.MouseMove += MovePolygonMouse;

                currentPolygonPoints.ForEach(p => polygon.Points.Add(p));
                ClearCurrentPolygon();

                Canvas.Children.Add(polygon);
                polygons.Add(polygon);

                d.NewX = null; d.NewY = null;
            }
        }

        private void ClearCurrentPolygon()
        {
            currentPolygonCircles.ForEach(p => Canvas.Children.Remove(p));
            currentPolygonCircles.Clear();
            currentPolygonPoints.Clear();

            if (currentPolygon != null)
            {
                currentPolygon.StrokeThickness = 1;
                currentPolygon = null;
            }
        }

        private void ClearCurrentData(object sender, MouseButtonEventArgs e)
        {
            ClearCurrentPolygon();
        }

        private void MovePolygonVector(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < currentPolygon.Points.Count; i++)
            {
                Point originalPoint = currentPolygon.Points[i];
                currentPolygon.Points[i] = new Point(originalPoint.X + (int)d.MoveX, originalPoint.Y + (int)d.MoveY);

                Ellipse polygonCircle = currentPolygonCircles[i];
                Canvas.SetLeft(polygonCircle, originalPoint.X + (int)d.MoveX - polygonCircle.Width / 2);
                Canvas.SetTop(polygonCircle, originalPoint.Y + (int)d.MoveY - polygonCircle.Height / 2);
            }

            d.MoveX = null; d.MoveY = null;
        }
    }
}