using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ColorViewer
{
    public partial class MainWindow : Window
    {
        private bool isRotating = false;
        private Point initialMousePosition;
        private RotateTransform3D rotateTransform;
        private AxisAngleRotation3D rotation;

        public MainWindow()
        {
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
                double deltaY = point.Y - initialMousePosition.Y;

                rotation.Angle += deltaX;

                initialMousePosition = point;
            }
        }

        private void OnMouseUp(object sender, MouseEventArgs e)
        {
            isRotating = false;
        }
    }
}