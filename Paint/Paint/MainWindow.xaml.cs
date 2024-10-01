using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Paint
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        Line line = new Line
        {
            Stroke = Brushes.Black,
            StrokeThickness = 2
        };

        bool isDragging = false;

        public MainWindow()
        {
            InitializeComponent();

        }

        private void mouseDown(object sender, MouseEventArgs e)
        {
            var position = e.GetPosition((IInputElement)sender);
            line.X1 = position.X;
            line.Y1 = position.Y;
            line.X2 = position.X;
            line.Y2 = position.Y;
            isDragging = true;
            Canvas.Children.Add(line);
        }

        private void mouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                var position = e.GetPosition((IInputElement)sender);
                line.X2 = position.X;
                line.Y2 = position.Y;
            }
        }

        private void mouseUp(object sender, MouseEventArgs e)
        {
            var position = e.GetPosition((IInputElement)sender);
            line.X2 = position.X;
            line.Y2 = position.Y;
            isDragging = false;

            line = new Line
            {
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
        }
    }
}