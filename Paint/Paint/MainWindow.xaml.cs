using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.IO;
using System.Text.Json;

namespace Paint
{
    public partial class MainWindow : Window
    {
        private Point prevPoint;
        private Shape? currentShape;
        private string editingName = "";
        private string shape = "line";
        private bool newShape = false;
        private bool oldShape = false;
        private bool editing = false;
        private bool moving = false;
        private bool pointDrawing = false;
        private bool startedPointDrawing = false;
        public MainWindow()
        {
            InitializeComponent();

            for (int i = 1; i <= 15; i++)
            {
                Thickness.Items.Add(i);
            }
            Thickness.SelectedIndex = 2;

            foreach (var val in typeof (Brushes).GetProperties())
            {
                if (val.Name.Length < 8) {
                    Colour.Items.Add(val.Name);
                }
            }
            Colour.SelectedIndex = 4;

            LineBtn.Background = Brushes.LightBlue;
            RectangleBtn.Background = Brushes.White;
            EllipseBtn.Background = Brushes.White;
        }
        private new void MouseDown(object sender, MouseEventArgs e)
        {
            Point point = e.GetPosition(Canvas);
            prevPoint = point;

            if (startedPointDrawing == true)
            {
                newShape = false;
                oldShape = false;
                editing = false;
                startedPointDrawing = false;
                return;
            }

            if (e.OriginalSource is Line or Rectangle or Ellipse)
            {
                editing = true;
                oldShape = true;
                if (pointDrawing)
                {
                    startedPointDrawing = true;
                }
                StartEditing(e.OriginalSource);
            }
            else if (e.OriginalSource is Canvas)
            {
                EditingShapeSettings.Visibility = Visibility.Collapsed;
                EditingLineSettings.Visibility = Visibility.Collapsed;
                editing = false;
                newShape = true;
                if (pointDrawing)
                {
                    startedPointDrawing = true;
                }
                StartDrawing(point);
            }
        }
        private new void MouseMove(object sender, MouseEventArgs e)
        {
            Point point = e.GetPosition(Canvas);
            Draw(point);
        }
        private new void MouseUp(object sender, MouseEventArgs e)
        {
            if (!pointDrawing) 
            {
                newShape = false;
                oldShape = false;
            }
        }
        private void StartDrawing(Point point)
        {
            switch (shape)
            {
                case "line":
                    currentShape = new Line { X1 = point.X, Y1 = point.Y, X2 = point.X, Y2 = point.Y };
                    break;
                case "rectangle":
                    currentShape = new Rectangle { Width = 1, Height = 1 };
                    Canvas.SetLeft(currentShape, point.X - currentShape.Width / 2);
                    Canvas.SetTop(currentShape, point.Y - currentShape.Height / 2);
                    break;
                case "ellipse":
                    currentShape = new Ellipse { Width = 1, Height = 1 };
                    Canvas.SetLeft(currentShape, point.X - currentShape.Width / 2);
                    Canvas.SetTop(currentShape, point.Y - currentShape.Height / 2);
                    break;

            }

            currentShape.Stroke = new BrushConverter().ConvertFromString(Colour.SelectedItem.ToString()) as SolidColorBrush;
            currentShape.StrokeThickness = Double.Parse(Thickness.SelectedItem.ToString());
            currentShape.Cursor = Cursors.Pen;
            Canvas.Children.Add(currentShape);
        }
        private void Draw(Point point)
        {
            if (newShape)
            {
                double centerX, centerY;

                switch (currentShape)
                {
                    case Line line:
                        line.X2 = point.X;
                        line.Y2 = point.Y;
                        break;
                    case Rectangle rectangle:
                        centerX = Canvas.GetLeft(rectangle) + rectangle.Width / 2;
                        centerY = Canvas.GetTop(rectangle) + rectangle.Height / 2;

                        if (Math.Sqrt(Math.Pow(point.X - Canvas.GetLeft(rectangle), 2) + Math.Pow(point.Y - Canvas.GetTop(rectangle), 2)) < 10)
                        {
                            rectangle.Width = Math.Abs(point.X - (centerX + rectangle.Width / 2));
                            rectangle.Height = Math.Abs(point.Y - (centerY + rectangle.Height / 2));
                        }
                        else if (Math.Sqrt(Math.Pow(point.X - (Canvas.GetLeft(rectangle) + rectangle.Width), 2) + Math.Pow(point.Y - Canvas.GetTop(rectangle), 2)) < 10)
                        {
                            rectangle.Width = Math.Abs(point.X - (centerX - rectangle.Width / 2));
                            rectangle.Height = Math.Abs(point.Y - (centerY + rectangle.Height / 2));
                        }
                        else if (Math.Sqrt(Math.Pow(point.X - Canvas.GetLeft(rectangle), 2) + Math.Pow(point.Y - (Canvas.GetTop(rectangle) + rectangle.Height), 2)) < 10)
                        {
                            rectangle.Width = Math.Abs(point.X - (centerX + rectangle.Width / 2));
                            rectangle.Height = Math.Abs(point.Y - (centerY - rectangle.Height / 2));
                        }
                        else if (Math.Sqrt(Math.Pow(point.X - (Canvas.GetLeft(rectangle) + rectangle.Width), 2) + Math.Pow(point.Y - (Canvas.GetTop(rectangle) + rectangle.Height), 2)) < 10)
                        {
                            rectangle.Width = Math.Abs(point.X - (centerX - rectangle.Width / 2));
                            rectangle.Height = Math.Abs(point.Y - (centerY - rectangle.Height / 2));
                        }

                        Canvas.SetLeft(rectangle, centerX - rectangle.Width / 2);
                        Canvas.SetTop(rectangle, centerY - rectangle.Height / 2);

                        break;

                    case Ellipse ellipse:
                        centerX = Canvas.GetLeft(ellipse) + ellipse.Width / 2;
                        centerY = Canvas.GetTop(ellipse) + ellipse.Height / 2;

                        ellipse.Width = Math.Sqrt(Math.Pow(centerX - point.X, 2) + Math.Pow(centerY - point.Y, 2)) * 2;
                        ellipse.Height = Math.Sqrt(Math.Pow(point.X - centerX, 2) + Math.Pow(point.Y - centerY, 2)) * 2;

                        Canvas.SetLeft(ellipse, centerX - ellipse.Width / 2);
                        Canvas.SetTop(ellipse, centerY - ellipse.Height / 2);
                        break;
                }
            } 
            else if (oldShape)
            {
                if (moving && editing)
                {
                    MoveShape(point, currentShape);
                } 
                else
                {
                    ResizeShape(point, currentShape);
                }
                prevPoint = point;
            }
        }
        private void StartEditing(object originalSource)
        {
            currentShape = (Shape) originalSource;

            foreach (var val in typeof(Brushes).GetProperties())
            {
                if (val.GetValue(null) == currentShape.Stroke)
                {
                    Colour.SelectedItem = val.Name;
                }
            }

            if (currentShape.GetType().Name != "Line") {
                Width.Text = currentShape.Width.ToString("F0");
                Height.Text = currentShape.Height.ToString("F0");
                EditingLineSettings.Visibility = Visibility.Collapsed;
                EditingShapeSettings.Visibility = Visibility.Visible;
            } else if (currentShape.GetType().Name == "Line" && currentShape is Line line)
            {
                posX1.Text = line.X1.ToString("F0");
                posY1.Text = line.Y1.ToString("F0");
                posX2.Text = line.X2.ToString("F0");
                posY2.Text = line.Y2.ToString("F0");
                EditingShapeSettings.Visibility = Visibility.Collapsed; 
                EditingLineSettings.Visibility = Visibility.Visible;
            }

            Thickness.SelectedItem = Int32.Parse(currentShape.StrokeThickness.ToString());
            editingName = currentShape.GetType().Name;
        }
        private void MoveShape(Point point, Shape shape)
        {
            double offsetX = point.X - prevPoint.X;
            double offsetY = point.Y - prevPoint.Y;

            switch (shape)
            {
                case Line line:
                    line.X1 += offsetX;
                    line.Y1 += offsetY;
                    line.X2 += offsetX;
                    line.Y2 += offsetY;

                    posX1.Text = line.X1.ToString("F0");
                    posY1.Text = line.Y1.ToString("F0");
                    posX2.Text = line.X2.ToString("F0");
                    posY2.Text = line.Y2.ToString("F0");
                    break;
                case Rectangle rectangle:
                    Canvas.SetLeft(rectangle, Canvas.GetLeft(rectangle) + offsetX);
                    Canvas.SetTop(rectangle, Canvas.GetTop(rectangle) + offsetY);
                    break;

                case Ellipse ellipse:
                    Canvas.SetLeft(ellipse, Canvas.GetLeft(ellipse) + offsetX);
                    Canvas.SetTop(ellipse, Canvas.GetTop(ellipse) + offsetY);
                    break;
            }
        }
        private void ResizeShape(Point point, Shape shape)
        {
            double centerX, centerY;

            if (editing)
            {
                switch (shape)
            {
                case Line line:
                    if (Math.Sqrt(Math.Pow(point.X - line.X1, 2) + Math.Pow(point.Y - line.Y1, 2)) < 10)
                    {
                        line.X1 = point.X;
                        line.Y1 = point.Y;
                    }
                    else if (Math.Sqrt(Math.Pow(point.X - line.X2, 2) + Math.Pow(point.Y - line.Y2, 2)) < 10)
                    {
                        line.X2 = point.X;
                        line.Y2 = point.Y;
                    }
                    break;
                case Rectangle rectangle:
                    centerX = Canvas.GetLeft(rectangle) + rectangle.Width / 2;
                    centerY = Canvas.GetTop(rectangle) + rectangle.Height / 2;

                    if (Math.Sqrt(Math.Pow(point.X - Canvas.GetLeft(rectangle), 2) + Math.Pow(point.Y - Canvas.GetTop(rectangle), 2)) < 10)
                    {
                        rectangle.Width = Math.Abs(point.X - (centerX + rectangle.Width / 2));
                        rectangle.Height = Math.Abs(point.Y - (centerY + rectangle.Height / 2));
                    }
                    else if (Math.Sqrt(Math.Pow(point.X - (Canvas.GetLeft(rectangle) + rectangle.Width), 2) + Math.Pow(point.Y - Canvas.GetTop(rectangle), 2)) < 10)
                    {
                        rectangle.Width = Math.Abs(point.X - (centerX - rectangle.Width / 2));
                        rectangle.Height = Math.Abs(point.Y - (centerY + rectangle.Height / 2));
                    }
                    else if (Math.Sqrt(Math.Pow(point.X - Canvas.GetLeft(rectangle), 2) + Math.Pow(point.Y - (Canvas.GetTop(rectangle) + rectangle.Height), 2)) < 10)
                    {
                        rectangle.Width = Math.Abs(point.X - (centerX + rectangle.Width / 2));
                        rectangle.Height = Math.Abs(point.Y - (centerY - rectangle.Height / 2));
                    }
                    else if (Math.Sqrt(Math.Pow(point.X - (Canvas.GetLeft(rectangle) + rectangle.Width), 2) + Math.Pow(point.Y - (Canvas.GetTop(rectangle) + rectangle.Height), 2)) < 10)
                    {
                        rectangle.Width = Math.Abs(point.X - (centerX - rectangle.Width / 2));
                        rectangle.Height = Math.Abs(point.Y - (centerY - rectangle.Height / 2));
                    }

                    Width.Text = Math.Truncate(rectangle.Width).ToString();
                    Height.Text = Math.Truncate(rectangle.Height).ToString();

                    Canvas.SetLeft(rectangle, centerX - rectangle.Width / 2);
                    Canvas.SetTop(rectangle, centerY - rectangle.Height / 2);
                    break;

                case Ellipse ellipse:
                    centerX = Canvas.GetLeft(ellipse) + ellipse.Width / 2;
                    centerY = Canvas.GetTop(ellipse) + ellipse.Height / 2;

                    ellipse.Width = Math.Sqrt(Math.Pow(centerX - point.X, 2) + Math.Pow(centerY - point.Y, 2)) * 2;
                    ellipse.Height = Math.Sqrt(Math.Pow(point.X - centerX, 2) + Math.Pow(point.Y - centerY, 2)) * 2;

                    Width.Text = Math.Floor(ellipse.Width).ToString();
                    Height.Text = Math.Floor(ellipse.Height).ToString();

                    Canvas.SetLeft(ellipse, centerX - ellipse.Width / 2);
                    Canvas.SetTop(ellipse, centerY - ellipse.Height / 2);
                    break;
            }
            }
        }
        private void DeserializeShapes()
        {
            List<ShapeDTO> deserializedShapes = new List<ShapeDTO>();
            var options = new JsonSerializerOptions { WriteIndented = true };
            string filePath = "../../../serialized_shapes.json";
            string json = "";
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "[]");
            }
            else
            {
                json = File.ReadAllText(filePath);
                deserializedShapes = JsonSerializer.Deserialize<List<ShapeDTO>>(json, options);
            }

            Canvas.Children.Clear();

            foreach (ShapeDTO shape in deserializedShapes)
            {
                if (shape.Type == "Line")
                {
                    Line line = new()
                    {
                        X1 = Double.Parse(shape.X1.ToString()),
                        Y1 = Double.Parse(shape.Y1.ToString()),
                        X2 = Double.Parse(shape.X2.ToString()),
                        Y2 = Double.Parse(shape.Y2.ToString()),
                        Stroke = new BrushConverter().ConvertFromString(shape.Stroke.ToString()) as SolidColorBrush,
                        StrokeThickness = Double.Parse(shape.StrokeThickness),
                        Cursor = Cursors.Pen
                    };

                    Canvas.Children.Add(line);
                } 
                else if (shape.Type == "Rectangle")
                {
                    Rectangle rectangle = new()
                    {
                        Width = Double.Parse(shape.Width.ToString()),
                        Height = Double.Parse(shape.Height.ToString()),
                        Stroke = new BrushConverter().ConvertFromString(shape.Stroke.ToString()) as SolidColorBrush,
                        StrokeThickness = Double.Parse(shape.StrokeThickness),
                        Cursor = Cursors.Pen
                    };

                    Canvas.Children.Add(rectangle);
                    Canvas.SetTop(rectangle, Double.Parse(shape.Top.ToString()));
                    Canvas.SetLeft(rectangle, Double.Parse(shape.Left.ToString()));
                } 
                else if (shape.Type == "Ellipse")
                {
                    Ellipse ellipse = new()
                    {
                        Width = Double.Parse(shape.Width.ToString()),
                        Height = Double.Parse(shape.Height.ToString()),
                        Stroke = new BrushConverter().ConvertFromString(shape.Stroke.ToString()) as SolidColorBrush,
                        StrokeThickness = Double.Parse(shape.StrokeThickness),
                        Cursor = Cursors.Pen
                    };

                    Canvas.Children.Add(ellipse);
                    Canvas.SetTop(ellipse, Double.Parse(shape.Top.ToString()));
                    Canvas.SetLeft(ellipse, Double.Parse(shape.Left.ToString()));
                }
            }
        }
        private void SerializeShapes()
        {
            List<ShapeDTO> serializedShapes = new List<ShapeDTO>();
            var options = new JsonSerializerOptions { WriteIndented = true };

            foreach (Shape shape in Canvas.Children)
            {
                ShapeDTO toJson = new ShapeDTO {
                    Type = shape.GetType().Name.ToString(),
                    Stroke = shape.Stroke.ToString(),
                    StrokeThickness = shape.StrokeThickness.ToString(),
                };

                if (shape is Line line)
                {
                    toJson.X1 = Math.Truncate(line.X1);
                    toJson.Y1 = Math.Truncate(line.Y1);
                    toJson.X2 = Math.Truncate(line.X2);
                    toJson.Y2 = Math.Truncate(line.Y2);
                } 
                else if (shape is Rectangle or Ellipse)
                {
                    toJson.Width = Math.Truncate(shape.Width);
                    toJson.Height = Math.Truncate(shape.Height);
                    toJson.Top = Math.Truncate(Canvas.GetTop(shape));
                    toJson.Left = Math.Truncate(Canvas.GetLeft(shape));
                }

                serializedShapes.Add(toJson);
            }

            if (serializedShapes.Count > 0) 
            {
                string json = JsonSerializer.Serialize(serializedShapes, options);
                string filePath = "../../../serialized_shapes.json";
                File.WriteAllText(filePath, json);
            }
        }

        private void ChangedWidth(object sender, TextChangedEventArgs e)
        {
            if (currentShape is Rectangle or Ellipse)
            {
                if (double.TryParse(Width.Text, out double newWidth) && newWidth > 0)
                {
                    currentShape.Width = newWidth;
                }
            }
            else if (currentShape is Line line && oldShape == false)
            {
                if (double.TryParse(posX1.Text, out double newX1) && double.TryParse(posX2.Text, out double newX2))
                {
                    line.X1 = newX1;
                    line.X2 = newX2;
                }
            }
        }
        private void ChangedHeight(object sender, TextChangedEventArgs e)
        {
            if (currentShape is Rectangle or Ellipse)
            {
                if (double.TryParse(Height.Text, out double newHeight) && newHeight > 0)
                {
                    currentShape.Height = newHeight;
                }
            }
            else if (currentShape is Line line && oldShape == false)
            {
                if (double.TryParse(posY1.Text, out double newY1) && double.TryParse(posY2.Text, out double newY2))
                {
                    line.Y1 = newY1;
                    line.Y2 = newY2;
                }
            }
        }
        private void ChangeThickness(object sender, SelectionChangedEventArgs e)
        {
            if (currentShape != null && editing)
            {
                currentShape.StrokeThickness = Double.Parse(Thickness.SelectedItem.ToString());
            }
        }
        private void ChangeColor(object sender, SelectionChangedEventArgs e)
        {
            if (currentShape != null && editing)
            {
                currentShape.Stroke = new BrushConverter().ConvertFromString(Colour.SelectedItem.ToString()) as SolidColorBrush;
            }
        }
        private void HandleCheck(object sender, RoutedEventArgs e) { moving = true; }
        private void HandleUncheck(object sender, RoutedEventArgs e) { moving = false; }
        private void HandleCheckPointDrawing(object sender, RoutedEventArgs e) { pointDrawing = true; }
        private void HandleUncheckPointDrawing(object sender, RoutedEventArgs e) { pointDrawing = false; }
        private void SetLine(object sender, EventArgs e)
        {
            LineBtn.Background = Brushes.LightBlue;
            RectangleBtn.Background = Brushes.White;
            EllipseBtn.Background = Brushes.White;
            EditingShapeSettings.Visibility = Visibility.Collapsed;
            EditingLineSettings.Visibility = Visibility.Collapsed;
            shape = "line";
        }
        private void SetRectangle(object sender, EventArgs e)
        {
            LineBtn.Background = Brushes.White;
            RectangleBtn.Background = Brushes.LightBlue;
            EllipseBtn.Background = Brushes.White;
            EditingShapeSettings.Visibility = Visibility.Collapsed;
            EditingLineSettings.Visibility = Visibility.Collapsed;
            shape = "rectangle";
        }
        private void SetEllipse(object sender, EventArgs e)
        {
            LineBtn.Background = Brushes.White;
            RectangleBtn.Background = Brushes.White;
            EllipseBtn.Background = Brushes.LightBlue;
            EditingShapeSettings.Visibility = Visibility.Collapsed;
            EditingLineSettings.Visibility = Visibility.Collapsed;
            shape = "ellipse";
        }
        private void LoadFromFile(object sender, EventArgs e)
        {
            DeserializeShapes();
        }
        private void SaveToFile(object sender, EventArgs e)
        {
            SerializeShapes();
        }
    }

    class ShapeDTO
    {
        public string Type { get; set; }
        public double? X1 { get; set; }
        public double? Y1 { get; set; }
        public double? X2 { get; set; }
        public double? Y2 { get; set; }
        public double? Top { get; set; }
        public double? Left { get; set; }
        public double? Width { get; set; }
        public double? Height { get; set; }
        public string Stroke { get; set; }
        public string StrokeThickness { get; set; }
    }
}