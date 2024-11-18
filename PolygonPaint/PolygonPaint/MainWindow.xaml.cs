using System;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PolygonPaint {
    public partial class MainWindow : Window {
        public static MainWindow Instance { get; private set; }

        private List<Point> currentPolygonPoints = [];
        private List<Ellipse> currentPolygonCircles = [];
        private List<Polygon> polygons = [];
        private Point startPoint;
        private Ellipse centerCircle = new() { Fill = Brushes.YellowGreen, Width = 10, Height = 10 };
        private Data d;

        [DllImport("Kernel32")]
        public static extern void AllocConsole();

        [DllImport("Kernel32", SetLastError = true)]
        public static extern void FreeConsole();

        public MainWindow() {
            InitializeComponent();
            Instance = this;
            d = new();
            DataContext = d;
            AllocConsole();
        }

        private void AddNewPolygonPointMouse(object sender, MouseButtonEventArgs e) {
            Point selectedPoint = e.GetPosition(Canvas);
            startPoint = selectedPoint;

            if (e.OriginalSource is Canvas) {
                if (d.EditedPolygon != null)
                    ClearCurrentPolygon();

                AddNewPolygonCircle(selectedPoint);
            } else if (e.OriginalSource is Polygon polygon) {
                ClearCurrentPolygon();
                d.EditedPolygon = polygon;
                d.EditedPolygon.StrokeThickness = 3;

                for (int i = 0; i < d.EditedPolygon.Points.Count; i++) {
                    Point polygonPoint = d.EditedPolygon.Points[i];
                    currentPolygonPoints.Add(polygonPoint);

                    Ellipse polygonCircle = new() { Width = 10, Height = 10, Fill = Brushes.Red };
                    polygonCircle.MouseMove += MovePolygonPointMouse;
                    currentPolygonCircles.Add(polygonCircle);

                    Canvas.SetLeft(polygonCircle, polygonPoint.X - polygonCircle.Width / 2);
                    Canvas.SetTop(polygonCircle, polygonPoint.Y - polygonCircle.Height / 2);
                    Canvas.Children.Add(polygonCircle);
                }
            } else if (e.OriginalSource is Ellipse polygonCircle && d.Action == "Przesuwanie") {
                if (d.EditedCircle != null)
                    d.EditedCircle.Fill = Brushes.Red;

                d.EditedCircle = polygonCircle;
                d.EditedCircle.StrokeThickness = 3;
                d.EditedCircle.Fill = Brushes.DarkViolet;
            }
        }

        private void AddNewPolygonPointText(object sender, RoutedEventArgs e) {
            if (d.NewX.HasValue && d.NewY.HasValue) {
                if (d.EditedPolygon != null) {
                    ClearCurrentPolygon();
                }

                AddNewPolygonCircle(new Point((int)d.NewX, (int)d.NewY));
                d.NewX = null; 
                d.NewY = null;
            }
        }

        private void AddNewPolygonCircle(Point selectedPoint) {
            Ellipse newCircle = new() { Width = 10, Height = 10, Fill = Brushes.Red };
            newCircle.MouseMove += MovePoint;

            Canvas.SetZIndex(newCircle, 1);
            Canvas.SetLeft(newCircle, selectedPoint.X - newCircle.Width / 2);
            Canvas.SetTop(newCircle, selectedPoint.Y - newCircle.Height / 2);
            Canvas.Children.Add(newCircle);

            currentPolygonPoints.Add(selectedPoint);
            currentPolygonCircles.Add(newCircle);
        }

        private void AddNewPolygon(object sender, RoutedEventArgs e) {
            if (currentPolygonPoints.Count >= 3) {
                Polygon newPolygon = new() { Stroke = Brushes.Black, StrokeThickness = 1, Fill = Brushes.White };
                newPolygon.MouseMove += MovePolygonMouse;

                currentPolygonPoints.ForEach(p => newPolygon.Points.Add(p));
                ClearCurrentPolygon();

                Canvas.Children.Add(newPolygon);
                polygons.Add(newPolygon);

                d.NewX = null;
                d.NewY = null;
            }
        }

        private void MovePoint(object sender, MouseEventArgs e) {
            if (e.LeftButton == MouseButtonState.Pressed && e.OriginalSource is Ellipse circle) {
                Point point = e.GetPosition(Canvas);
                double tx = point.X - startPoint.X, ty = point.Y - startPoint.Y;

                int index = currentPolygonCircles.IndexOf(circle);
                if (index >= 0) {
                    Point newPoint = TranslatePoint(point, tx, ty);
                    currentPolygonPoints[index] = newPoint;
                    currentPolygonCircles[index] = circle;

                    Canvas.SetLeft(circle, newPoint.X - (circle.Width / 2));
                    Canvas.SetTop(circle, newPoint.Y - (circle.Height / 2));
                }

                startPoint = point;
            }
        }

        private void MovePolygonPointMouse(object sender, MouseEventArgs e) {
            if (d.EditedPolygon == null) return;

            if (e.LeftButton == MouseButtonState.Pressed && e.OriginalSource is Ellipse circle && d.Action == "Przesuwanie") {
                Point point = e.GetPosition(Canvas);
                d.EditedCircle = circle;
                double tx = point.X - startPoint.X, ty = point.Y - startPoint.Y;

                int index = currentPolygonCircles.IndexOf(circle);
                if (index >= 0) {
                    Point newPoint = TranslatePoint(point, tx, ty);

                    d.EditedPolygon.Points[index] = newPoint;
                    currentPolygonPoints[index] = newPoint;
                    currentPolygonCircles[index] = circle;

                    Canvas.SetLeft(circle, newPoint.X - (circle.Width / 2));
                    Canvas.SetTop(circle, newPoint.Y - (circle.Height / 2));
                }

                startPoint = point;
            }
        }

        private void MovePolygonPointText(object sender, RoutedEventArgs e) {
            if (d.MovePointX.HasValue && d.MovePointY.HasValue && d.EditedCircle != null && d.EditedPolygon != null) {
                int tx = d.MovePointX.Value, ty = d.MovePointY.Value;

                int index = currentPolygonCircles.IndexOf(d.EditedCircle);
                if (index >= 0) {
                    Point oldPoint = d.EditedPolygon.Points[index];
                    Point newPoint = TranslatePoint(oldPoint, tx, ty);
                    d.EditedPolygon.Points[index] = newPoint;
                    currentPolygonPoints[index] = newPoint;

                    Canvas.SetLeft(d.EditedCircle, newPoint.X - (d.EditedCircle.Width / 2));
                    Canvas.SetTop(d.EditedCircle, newPoint.Y - (d.EditedCircle.Height / 2));
                }
            }
        }

        private void MovePolygonMouse(object sender, MouseEventArgs e) {
            if (d.EditedPolygon == null && d.Action == null) return;

            if (e.LeftButton == MouseButtonState.Pressed && e.OriginalSource is Polygon polygon) {
                if (d.Action == "Przesuwanie") {
                    Point point = e.GetPosition(Canvas);
                    double tx = point.X - startPoint.X, ty = point.Y - startPoint.Y;

                    int index = polygons.IndexOf(polygon);
                    if (index >= 0) {
                        for (int i = 0; i < d.EditedPolygon.Points.Count; i++) {
                            Point oldPoint = d.EditedPolygon.Points[i];
                            Point newPoint = TranslatePoint(oldPoint, tx, ty);
                            d.EditedPolygon.Points[i] = newPoint;

                            Ellipse polygonCircle = currentPolygonCircles[i];
                            Canvas.SetLeft(polygonCircle, newPoint.X - polygonCircle.Width / 2);
                            Canvas.SetTop(polygonCircle, newPoint.Y - polygonCircle.Height / 2);
                        }
                    }

                    startPoint = point;
                } else if (d.Action == "Obracanie") {
                    if (d.CenterX == null || d.CenterY == null) return;

                    Point point = e.GetPosition(Canvas);
                    Point center = new(d.CenterX.Value, d.CenterY.Value);

                    double angle = CalculateCos(point, center) / 100;

                    int index = polygons.IndexOf(polygon);
                    if (index >= 0) {
                        for (int i = 0; i < d.EditedPolygon.Points.Count; i++) {
                            Point oldPoint = d.EditedPolygon.Points[i];
                            Point newPoint = RotatePoint(oldPoint, angle, center);
                            d.EditedPolygon.Points[i] = newPoint;

                            Ellipse polygonCircle = currentPolygonCircles[i];
                            Canvas.SetLeft(polygonCircle, newPoint.X - polygonCircle.Width / 2);
                            Canvas.SetTop(polygonCircle, newPoint.Y - polygonCircle.Height / 2);
                        }
                    }

                    startPoint = point;
                } else if (d.Action == "Skalowanie") {
                    if (d.CenterX == null || d.CenterY == null) return;

                    Point point = e.GetPosition(Canvas);
                    Point center = new(d.CenterX.Value, d.CenterY.Value);

                    double startX = startPoint.X - center.X;
                    double startY = startPoint.Y - center.Y;

                    double currentX = point.X - center.X;
                    double currentY = point.Y - center.Y;

                    double scaleX = currentX / startX;
                    double scaleY = currentY / startY;

                    if (Math.Abs(startX) < 0.001) scaleX = 1;
                    if (Math.Abs(startY) < 0.001) scaleY = 1;

                    int index = polygons.IndexOf(polygon);
                    if (index >= 0) {
                        for (int i = 0; i < d.EditedPolygon.Points.Count; i++) {
                            Point oldPoint = d.EditedPolygon.Points[i];
                            Point newPoint = ScalePoint(oldPoint, scaleX, scaleY, center);
                            d.EditedPolygon.Points[i] = newPoint;

                            Ellipse polygonCircle = currentPolygonCircles[i];
                            Canvas.SetLeft(polygonCircle, newPoint.X - polygonCircle.Width / 2);
                            Canvas.SetTop(polygonCircle, newPoint.Y - polygonCircle.Height / 2);
                        }
                    }

                    startPoint = point;
                }
            }
        }

        private double CalculateCos(Point point, Point center) {
            double b = Math.Sqrt(Math.Pow(point.X - center.X, 2) + Math.Pow(point.Y - center.Y, 2));
            double c = Math.Sqrt(Math.Pow(startPoint.X - center.X, 2) + Math.Pow(startPoint.Y - center.Y, 2));
            return (b / c) * (180 / Math.PI);
        }

        private double CalculateDistance(Point point1, Point point2) {
            double dX = point2.X - point1.X;
            double dY = point2.Y - point1.Y;
            return Math.Sqrt(Math.Pow(dX, 2) + Math.Pow(dY, 2));
        }

        private void MovePolygonText(object sender, RoutedEventArgs e) {
            if (d.EditedPolygon == null) return;

            if (d.MoveX.HasValue && d.MoveY.HasValue) {
                int tx = d.MoveX.Value, ty = d.MoveY.Value;
               
                for (int i = 0; i < d.EditedPolygon.Points.Count; i++) {
                    Point oldPoint = d.EditedPolygon.Points[i];
                    Point newPoint = TranslatePoint(oldPoint, tx, ty);
                    d.EditedPolygon.Points[i] = newPoint;

                    Ellipse polygonCircle = currentPolygonCircles[i];
                    Canvas.SetLeft(polygonCircle, newPoint.X - polygonCircle.Width / 2);
                    Canvas.SetTop(polygonCircle, newPoint.Y - polygonCircle.Height / 2);
                }
            }
        }

        private void RotatePolygonText(object sender, RoutedEventArgs e) {
            if (d.EditedPolygon == null || 
                d.RotationAngle == null || 
                d.CenterX == null || d.CenterY == null) return;

            int index = polygons.IndexOf(d.EditedPolygon);
            if (index >= 0) {
                for (int i = 0; i < d.EditedPolygon.Points.Count; i++) {
                    Point oldPoint = d.EditedPolygon.Points[i];
                    Point newPoint = RotatePoint(oldPoint, d.RotationAngle.Value, new Point(d.CenterX.Value, d.CenterY.Value));
                    d.EditedPolygon.Points[i] = newPoint;

                    Ellipse polygonCircle = currentPolygonCircles[i];
                    Canvas.SetLeft(polygonCircle, newPoint.X - polygonCircle.Width / 2);
                    Canvas.SetTop(polygonCircle, newPoint.Y - polygonCircle.Height / 2);
                }
            }
        }

        private void ScalePolygonText(object sender, RoutedEventArgs e) {
            if (d.EditedPolygon == null ||
                d.Sx == null || d.Sy == null ||
                d.CenterX == null || d.CenterY == null) return;

            int index = polygons.IndexOf(d.EditedPolygon);
            if (index >= 0) {
                for (int i = 0; i < d.EditedPolygon.Points.Count; i++) {
                    Point oldPoint = d.EditedPolygon.Points[i];
                    Point newPoint = ScalePoint(oldPoint, d.Sx.Value, d.Sy.Value, new Point(d.CenterX.Value, d.CenterY.Value));
                    d.EditedPolygon.Points[i] = newPoint;

                    Ellipse polygonCircle = currentPolygonCircles[i];
                    Canvas.SetLeft(polygonCircle, newPoint.X - polygonCircle.Width / 2);
                    Canvas.SetTop(polygonCircle, newPoint.Y - polygonCircle.Height / 2);
                }
            }
        }

        private Point TranslatePoint(Point point, double tx, double ty) {
            double[] homogeneousPoint = { point.X, point.Y, 1 };
            double[] newPoint = [0, 0, 0];

            double[,] translateMatrix = new double[3, 3] {
                { 1, 0, tx },
                { 0, 1, ty },
                { 0, 0, 1  }
            };

            for (int row = 0; row < 3; row++) {
                for (int col = 0; col < 3; col++) {
                    newPoint[row] += translateMatrix[row, col] * homogeneousPoint[col];
                }
            }

            return new Point(newPoint[0], newPoint[1]);
        }

        private Point RotatePoint(Point point, double degrees, Point center) {
            double[] homogeneousPoint = { point.X - center.X, point.Y - center.Y, 1 };
            double angle = degrees * Math.PI / 180.0;
            double[] newPoint = [0, 0, 0];

            double[,] rotateMatrix = new double[3, 3] {
                { Math.Cos(angle), -Math.Sin(angle), 0 },
                { Math.Sin(angle),  Math.Cos(angle), 0 },
                { 0,               0,                1 }
            };

            for (int row = 0; row < 3; row++) {
                for (int col = 0; col < 3; col++) {
                    newPoint[row] += rotateMatrix[row, col] * homogeneousPoint[col];
                }
            }

            return new Point(newPoint[0] + center.X, newPoint[1] + center.Y);
        }

        private Point ScalePoint(Point point, double sx, double sy, Point center) {
            double[] homogeneousPoint = { point.X - center.X, point.Y - center.Y, 1 };
            double[] newPoint = [0, 0, 0];

            double[,] rotateMatrix = new double[3, 3] {
                { sx, 0, 0 },
                { 0, sy, 0 },
                { 0, 0, 1 }
            };

            for (int row = 0; row < 3; row++) {
                for (int col = 0; col < 3; col++) {
                    newPoint[row] += rotateMatrix[row, col] * homogeneousPoint[col];
                }
            }

            return new Point(newPoint[0] + center.X, newPoint[1] + center.Y);
        }

        private void SetCenterCircle(object sender, MouseEventArgs e) {
            Point point = e.GetPosition(Canvas);

            if (d.PressedKey == Key.S) {
                startPoint = point;
                d.CenterX = (int)point.X;
                d.CenterY = (int)point.Y;
                Canvas.Children.Remove(centerCircle);
                Canvas.Children.Add(centerCircle);
                Canvas.SetLeft(centerCircle, point.X - centerCircle.Width / 2);
                Canvas.SetTop(centerCircle, point.Y - centerCircle.Height / 2);
            }
        }

        public void UpdateCenter(double x, double y) {
            if (centerCircle != null) {
                Canvas.SetLeft(centerCircle, x - centerCircle.Width / 2);
                Canvas.SetTop(centerCircle, y - centerCircle.Height / 2);
            }
        }

        private void WindowLoaded(object sender, RoutedEventArgs e) {
            var window = GetWindow(this);
            window.KeyDown += HandleKeyDown;
            window.KeyUp += HandleKeyUp;
        }

        private void HandleKeyDown(object sender, KeyEventArgs e) {
            d.PressedKey = e.Key;
        }

        private void HandleKeyUp(object sender, KeyEventArgs e) {
            d.PressedKey = null;
        }
        private void ClearCurrentPolygon() {
            currentPolygonCircles.ForEach(p => Canvas.Children.Remove(p));
            currentPolygonCircles.Clear();
            currentPolygonPoints.Clear();

            if (d.EditedPolygon != null) {
                d.EditedPolygon.StrokeThickness = 1;
                d.EditedPolygon = null;
                d.EditedCircle = null;
                d.MovePointX = null;
                d.MovePointY = null;
            }
        }
        private void ClearCurrentData(object sender, MouseButtonEventArgs e) {
            ClearCurrentPolygon();
            d.EditedCircle = null;
            d.CenterX = null;
            d.CenterY = null;
            d.RotationAngle = null;
            Canvas.Children.Remove(centerCircle);
        }

        private void Load(object sender, RoutedEventArgs e) {
            List<PolygonDTO> deserializedPolygons = [];
            JsonSerializerOptions options = new() { WriteIndented = true };

            string filePath = "../../../polygons.json";
            if (!File.Exists(filePath)) {
                File.WriteAllText(filePath, "[]");
            } else {
                string json = File.ReadAllText(filePath);
                deserializedPolygons = JsonSerializer.Deserialize<List<PolygonDTO>>(json, options) ?? [];
            }

            Canvas.Children.Clear();
            polygons.Clear();
            ClearCurrentPolygon();

            foreach (PolygonDTO dto in deserializedPolygons) {
                Polygon polygon = new() {
                    Fill = (SolidColorBrush)new BrushConverter().ConvertFromString(dto.Fill) ?? Brushes.White,
                    Stroke = (SolidColorBrush)new BrushConverter().ConvertFromString(dto.Stroke) ?? Brushes.Black,
                    StrokeThickness = dto.StrokeThickness
                };

                PointCollection points = [];
                foreach (PointDTO pointDto in dto.Points) {
                    points.Add(new Point(pointDto.X, pointDto.Y));
                }

                polygon.Points = points;
                polygon.MouseMove += MovePolygonMouse;

                Canvas.Children.Add(polygon);
                polygons.Add(polygon);
            }
        }

        private void Save(object sender, RoutedEventArgs e) {
            List<PolygonDTO> serializedPolygons = new();
            JsonSerializerOptions options = new() { WriteIndented = true };

            foreach (var child in Canvas.Children) {
                if (child is Polygon p) {
                    List<PointDTO> pointsDto = [];
                    foreach (Point point in p.Points) {
                        pointsDto.Add(new PointDTO { X = point.X, Y = point.Y });

                    }

                    PolygonDTO toJson = new() {
                        Fill = p.Fill.ToString(),
                        Stroke = p.Stroke.ToString(),
                        StrokeThickness = 1,
                        Points = pointsDto
                    };

                    serializedPolygons.Add(toJson);
                }
            }

            if (serializedPolygons.Count > 0) {
                string json = JsonSerializer.Serialize(serializedPolygons, options);
                string filePath = "../../../polygons.json";
                File.WriteAllText(filePath, json);
            }
        }
    }

    class PolygonDTO {
        public string Stroke { get; set; } = string.Empty;
        public int StrokeThickness { get; set; }
        public string Fill { get; set; } = string.Empty;
        public List<PointDTO> Points { get; set; } = [];
    }

    class PointDTO {
        public double X { get; set; }
        public double Y { get; set; }
    }
}