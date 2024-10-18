using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Point = System.Windows.Point;

namespace ColorViewer
{
    public partial class RGBCube : Window
    {
        private bool isRotating = false;
        private Point initialMousePosition;
        private Transform3DGroup transformGroup;
        private AxisAngleRotation3D rotation;

        public RGBCube()
        {
            InitializeComponent();
            Closing += OnWindowClosing;

            transformGroup = (Transform3DGroup)Cube.Transform;

            foreach (var transform in transformGroup.Children)
            {
                if (transform is RotateTransform3D rotateTransform)
                {
                    rotation = (AxisAngleRotation3D)rotateTransform.Rotation;
                    break;
                }
            }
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

        public void OnWindowClosing(object sender, CancelEventArgs e)
        {
            new MainWindow().Show();
        }
    }
}
