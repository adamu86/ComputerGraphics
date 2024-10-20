using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using Color = System.Drawing.Color;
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

            foreach (var transform in transformGroup.Children) {
                if (transform is RotateTransform3D rotateTransform) {
                    rotation = (AxisAngleRotation3D)rotateTransform.Rotation;
                    break;
                }
            }

            W1.ImageSource = BitmapToBitmapImage(GetWall_1());
            W2.ImageSource = BitmapToBitmapImage(GetWall_2());
            W3.ImageSource = BitmapToBitmapImage(GetWall_3());
            W4.ImageSource = BitmapToBitmapImage(GetWall_4());
            W5.ImageSource = BitmapToBitmapImage(GetWall_5());
            W6.ImageSource = BitmapToBitmapImage(GetWall_6());




            Viewport3D.MouseRightButtonDown += OnRightMouseDown;
        }

        private void OnMouseLeftDown(object sender, MouseButtonEventArgs e) {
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

        private Bitmap GetWall_1() {
            Bitmap bitmap = new(256, 256);

            for (int i = 0; i < 256; i++) {
                for (int j = 0; j < 256; j++) {
                    bitmap.SetPixel(i, j, Color.FromArgb(i, 255, j));
                }
            }

            return bitmap;
        }

        private Bitmap GetWall_2() {
            Bitmap bitmap = new(256, 256);

            for (int i = 0; i < 256; i++) {
                for (int j = 0; j < 256; j++) {
                    bitmap.SetPixel(i, j, Color.FromArgb(i, 255-j, 255));
                }
            }

            return bitmap;
        }

        private Bitmap GetWall_3() {
            Bitmap bitmap = new(256, 256);

            for (int i = 0; i < 256; i++) {
                for (int j = 0; j < 256; j++) {
                    bitmap.SetPixel(j, i, Color.FromArgb(255, 255-i, 255-j));
                }
            }

            return bitmap;
        }

        private Bitmap GetWall_4() {
            Bitmap bitmap = new(256, 256);

            for (int i = 255; i >=0; --i) {
                for (int j = 255; j >=0; --j) {
                    bitmap.SetPixel(i, j, Color.FromArgb(0, 255-i, 255-j));
                }
            }

            return bitmap;
        }

        private Bitmap GetWall_5() {
            Bitmap bitmap = new(256, 256);

            for (int i = 0; i < 256; i++) {
                for (int j = 0; j < 256; j++) {
                    bitmap.SetPixel(i, j, Color.FromArgb(i, 0, 255-j));
                }
            }

            return bitmap;
        }

        private Bitmap GetWall_6() {
            Bitmap bitmap = new(256, 256);

            for (int i = 0; i < 256; i++) {
                for (int j = 0; j < 256; j++) {
                    bitmap.SetPixel(i, j, Color.FromArgb(j, i, 0));
                }
            }

            return bitmap;
        }

        private void OnRightMouseDown(object sender, MouseButtonEventArgs e) {
            Point clickPoint = e.GetPosition(Viewport3D);

            HitTestResult result = VisualTreeHelper.HitTest(Viewport3D, clickPoint);
            if (result is RayMeshGeometry3DHitTestResult meshResult) {
                Point3D hitPoint = meshResult.PointHit;

                if ((hitPoint.X >= -2 && hitPoint.X <= 2) && (hitPoint.Y >= 1.5 || hitPoint.Y <= -1.5) && (hitPoint.Z >= 1.5 || hitPoint.Z <= -1.5)) {
                    CrossSection.Source = BitmapToBitmapImage(GetDynamicWall((int)Math.Abs(((hitPoint.X + 2) / 4) * 255), "B"));
                }
                else if ((hitPoint.X <= -1.5 || hitPoint.X >= 1.5) && (hitPoint.Y >= 1.5 || hitPoint.Y <= -1.5) && (hitPoint.Z >= -2 && hitPoint.Z <= 2)) {
                    CrossSection.Source = BitmapToBitmapImage(GetDynamicWall((int)Math.Abs(((hitPoint.Z + 2) / 4) * 255), "G"));
                }
                else if ((hitPoint.X <= -1.5 || hitPoint.X >= 1.5) && (hitPoint.Y >= -2 && hitPoint.Y <= 2) && (hitPoint.Z >= 1.5 || hitPoint.Z <= -1.5)) {
                    CrossSection.Source = BitmapToBitmapImage(GetDynamicWall((int)Math.Abs(((hitPoint.Y + 2) / 4) * 255), "R"));
                }
            }
        }

        private Bitmap GetDynamicWall(int fixedValue, string axis) {
            Bitmap bitmap = new(256, 256);

            for (int i = 0; i < 256; i++) {
                for (int j = 0; j < 256; j++) {
                    Color color;
                    if (axis == "R") {
                        color = Color.FromArgb(fixedValue, i, j);
                    } else if (axis == "G") {
                        color = Color.FromArgb(i, fixedValue, j);
                    } else {
                        color = Color.FromArgb(i, j, fixedValue);
                    }

                    bitmap.SetPixel(j, i, color);
                }
            }

            return bitmap;
        }

        private BitmapImage BitmapToBitmapImage(Bitmap bitmap) {
            using MemoryStream stream = new();
            bitmap.Save(stream, ImageFormat.Bmp);
            stream.Position = 0;
            BitmapImage bmp = new();
            bmp.BeginInit();
            bmp.StreamSource = stream;
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.EndInit();

            return bmp;
        }
    }
}
