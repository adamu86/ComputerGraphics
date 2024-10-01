using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Paint
{
    public partial class MainWindow : Window
    {
        [DllImport("Kernel32")]
        public static extern void AllocConsole();

        [DllImport("Kernel32", SetLastError = true)]
        public static extern void FreeConsole();

        private Shape currentShape;
        private string editingName = "";
        private string shape = "line";
        private bool newShape = false;
        private bool oldShape = false;
        private bool editing = false;

        public MainWindow()
        {
            InitializeComponent();
            AllocConsole();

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
        }

        private void SetLine(object sender, EventArgs e) { shape = "line"; }
        private void SetRectangle(object sender, EventArgs e) { shape = "rectangle"; }
        private void SetEllipse(object sender, EventArgs e) { shape = "ellipse"; }

        private new void MouseDown(object sender, MouseEventArgs e)
        {
            Point point = e.GetPosition((IInputElement) sender);

            if (e.OriginalSource is Line || e.OriginalSource is Rectangle || e.OriginalSource is Ellipse)
            {
                editing = true;
                oldShape = true;
                EditingSettings.Visibility = Visibility.Visible;
                StartEditing(e.OriginalSource);
            }
            else if (e.OriginalSource is Canvas)
            {
                editing = false;
                newShape = true;
                StartDrawing(point);
            }
        }

        private new void MouseMove(object sender, MouseEventArgs e)
        {
            Point point = e.GetPosition((IInputElement) sender);
            if (newShape)
            {
                Draw(point);
            }
        }

        private new void MouseUp(object sender, MouseEventArgs e)
        {
            if (newShape)
            {
                newShape = false;
            }
        }

        private void StartDrawing(Point point)
        {
            switch (shape)
            {
                case "line":
                    currentShape = new Line
                    {
                        X1 = point.X,
                        Y1 = point.Y,
                        X2 = point.X,
                        Y2 = point.Y,
                        Stroke = new BrushConverter().ConvertFromString(Colour.SelectedItem.ToString()) as SolidColorBrush,
                        StrokeThickness = Double.Parse(Thickness.SelectedItem.ToString()),
                        Cursor = Cursors.Pen
                    };
                    Canvas.Children.Add(currentShape);
                    break;

                case "rectangle":
                    currentShape = new Rectangle
                    {
                        Width = 1,
                        Height = 1,
                        Stroke = new BrushConverter().ConvertFromString(Colour.SelectedItem.ToString()) as SolidColorBrush,
                        StrokeThickness = Double.Parse(Thickness.SelectedItem.ToString()),
                        Cursor = Cursors.Pen
                    };
                    Canvas.SetLeft(currentShape, point.X - currentShape.Width / 2);
                    Canvas.SetTop(currentShape, point.Y - currentShape.Height / 2);
                    Canvas.Children.Add(currentShape);
                    break;

                case "ellipse":
                    currentShape = new Ellipse
                    {
                        Width = 1,
                        Height = 1,
                        Stroke = new BrushConverter().ConvertFromString(Colour.SelectedItem.ToString()) as SolidColorBrush,
                        StrokeThickness = Double.Parse(Thickness.SelectedItem.ToString()),
                        Cursor = Cursors.Pen
                    };
                    Canvas.SetLeft(currentShape, point.X - currentShape.Width / 2);
                    Canvas.SetTop(currentShape, point.Y - currentShape.Height / 2);
                    Canvas.Children.Add(currentShape);
                    break;
            }
        }

        private void Draw(Point point)
        {
            if (newShape)
            {
                switch (shape)
                {
                    case "line":
                        if (currentShape is Line line)
                        {
                            line.X2 = point.X;
                            line.Y2 = point.Y;
                        }
                        break;
                    case "rectangle":
                        if (currentShape is Rectangle rectangle)
                        {
                            double leftRect = Canvas.GetLeft(rectangle) + rectangle.Width / 2;
                            double topRect = Canvas.GetTop(rectangle) + rectangle.Height / 2;

                            rectangle.Width = Math.Abs(point.X - (leftRect - rectangle.Width / 2));
                            rectangle.Height = Math.Abs(point.Y - (topRect - rectangle.Height / 2));

                            Canvas.SetLeft(rectangle, leftRect - rectangle.Width / 2);
                            Canvas.SetTop(rectangle, topRect - rectangle.Height / 2);
                        }
                        break;

                    case "ellipse":
                        if (currentShape is Ellipse ellipse)
                        {
                            double leftEli = Canvas.GetLeft(ellipse) + ellipse.Width / 2;
                            double topEli = Canvas.GetTop(ellipse) + ellipse.Height / 2;

                            ellipse.Width = Math.Sqrt(Math.Pow(leftEli - point.X, 2) + Math.Pow(topEli - point.Y, 2)) * 2;
                            ellipse.Height = Math.Sqrt(Math.Pow(point.X - leftEli, 2) + Math.Pow(point.Y - topEli, 2)) * 2;

                            Canvas.SetLeft(ellipse, leftEli - ellipse.Width / 2);
                            Canvas.SetTop(ellipse, topEli - ellipse.Height / 2);
                        }
                        break;
                }
            } 
            else if (oldShape)
            {
                switch (shape)
                {
                    case "line":
                        if (currentShape is Line line)
                        {
                            
                        }
                        break;
                    case "rectangle":
                        if (currentShape is Rectangle rectangle)
                        {
                            
                        }
                        break;

                    case "ellipse":
                        if (currentShape is Ellipse ellipse)
                        {
                            
                        }
                        break;
                }
            }
        }

        private void StartEditing(object originalSource)
        {
            if (originalSource is Line line)
            {
                foreach (var val in typeof (Brushes).GetProperties())
                {
                    if (val.GetValue(null) == line.Stroke) {
                        Colour.SelectedItem = val.Name;
                    }
                }
                Thickness.SelectedItem = Int32.Parse(line.StrokeThickness.ToString());
                editingName = "line";
            }
            else if (originalSource is Rectangle rectangle)
            {
                foreach (var val in typeof (Brushes).GetProperties())
                {
                    if (val.GetValue(null) == rectangle.Stroke)
                    {
                        Colour.SelectedItem = val.Name;
                    }
                }
                Width.Text = rectangle.Width.ToString("F0");
                Height.Text = rectangle.Height.ToString("F0");
                Thickness.SelectedItem = Int32.Parse(rectangle.StrokeThickness.ToString());
                editingName = "rectangle";
            } 
            else if (originalSource is Ellipse ellipse)
            {
                foreach (var val in typeof (Brushes).GetProperties())
                {
                    if (val.GetValue(null) == ellipse.Stroke)
                    {
                        Colour.SelectedItem = val.Name;
                    }
                }
                Width.Text = ellipse.Width.ToString("F0");
                Height.Text = ellipse.Height.ToString("F0");
                Thickness.SelectedItem = Int32.Parse(ellipse.StrokeThickness.ToString());
                editingName = "ellipse";
            }
        }

        private void ChangedWidth(object sender, TextChangedEventArgs e)
        {
            double newWidth = 0;
            if (Width.Text.Length > 0)
            {
                if ((newWidth = Double.Parse(Width.Text)) <= 0)
                {
                    return;
                }
                else
                {
                    switch (editingName)
                    {
                        case "line":
                            break;
                        case "rectangle":
                            currentShape.Width = newWidth;
                            break;
                        case "ellipse":
                            currentShape.Width = newWidth;
                            break;
                    }
                }
            }
        }

        private void ChangedHeight(object sender, TextChangedEventArgs e)
        {
            double newHeight = 0;
            if (Height.Text.Length > 0)
            {
                if ((newHeight = Double.Parse(Height.Text)) <= 0)
                {
                    return;
                } 
                else
                {
                    switch (shape)
                    {
                        case "line":

                            break;
                        case "rectangle":
                            currentShape.Height = newHeight;
                            break;
                        case "ellipse":
                            currentShape.Height = newHeight;
                            break;
                    }
                }
            }
        }
    }
}