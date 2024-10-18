using Point = System.Windows.Point;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace ColorViewer {
    public partial class MainWindow : Window {

        private bool isRotating = false;
        private Point initialMousePosition;
        private RotateTransform3D rotateTransform;
        private AxisAngleRotation3D rotation;

        public MainWindow() {
            InitializeComponent();

            rotateTransform = (RotateTransform3D)Cube.Transform;
            rotation = (AxisAngleRotation3D)rotateTransform.Rotation;
        }

        private void OnMouseDown(object sender, MouseEventArgs e)
        {
            isRotating = true;
            initialMousePosition = e.GetPosition(Viewport3D);
        }
        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (isRotating)
            {
                Point point = e.GetPosition(Grid);

                double deltaX = point.X - initialMousePosition.X;

                rotation.Angle += deltaX;

                initialMousePosition = point;
            }
        }
        private void OnMouseUp(object sender, MouseEventArgs e)
        {
            isRotating = false;
        }
        private void OnMouseLeave(object sender, MouseEventArgs e)
        {
            isRotating = false;
        }

        private void OpenRGBtoCMYK(object sender, RoutedEventArgs e)
        {
            RGBtoCMYK window = new();
            window.Show();
            this.Close();
        }

        private void OpenCMYKtoRGB(object sender, RoutedEventArgs e)
        {
            CMYKtoRGB window = new();
            window.Show();
            this.Close();
        }
    }
}