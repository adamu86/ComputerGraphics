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

        double distance = 20.0;
        double latitude = 0;
        double longitude = 0;

        public RGBCube()
        {
            InitializeComponent();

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

            Closing += OnWindowClosing;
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
                Point mousePosition = e.GetPosition(Grid);

                double dX = mousePosition.X - initialMousePosition.X;
                double dY = mousePosition.Y - initialMousePosition.Y;

                longitude += dX / 100;
                latitude += dY / 100;

                Point3D position = new Point3D
                (
                    Math.Cos(longitude) * Math.Cos(latitude) * distance,
                    Math.Sin(latitude) * distance,
                    Math.Sin(longitude) * Math.Cos(latitude) * distance
                );

                Camera.LookDirection = new Point3D(0, 0, 0) - position;
                Camera.Position = position;

                initialMousePosition = mousePosition;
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

                CrossSection.RenderTransformOrigin = new Point(0.5, 0.5);

                // gdy:
                // górna ściana to kolory: czerwony, żółty, różowy i biały
                // biały róg jest widziany z przodu

                // górna i dolna krawędź prawej ściany i naprzeciwległe
                if ((hitPoint.X >= -2 && hitPoint.X <= 2) && (hitPoint.Y >= 1.95 || hitPoint.Y <= -1.95) && (hitPoint.Z >= 1.95 || hitPoint.Z <= -1.95)) {
                    CrossSection.Source = BitmapToBitmapImage(GetDynamicWall((int)Math.Abs(((hitPoint.X + 2) / 4) * 255), "right"));
                    CrossSection.RenderTransform = new ScaleTransform() { ScaleX = -1, ScaleY = -1 };             
                }
                // górna i dolna krawędź lewej ściany i naprzeciwległe
                else if ((hitPoint.X <= -1.95 || hitPoint.X >= 1.95) && (hitPoint.Y >= 1.95 || hitPoint.Y <= -1.95) && (hitPoint.Z >= -2 && hitPoint.Z <= 2)) {
                    CrossSection.Source = BitmapToBitmapImage(GetDynamicWall((int)Math.Abs(((hitPoint.Z + 2) / 4) * 255), "left"));
                    CrossSection.RenderTransform = new ScaleTransform() { ScaleY = -1 };          
                }
                // krawędzie od górnej ściany do podstawy
                else if ((hitPoint.X <= -1.95 || hitPoint.X >= 1.95) && (hitPoint.Y >= -2 && hitPoint.Y <= 2) && (hitPoint.Z >= 1.95 || hitPoint.Z <= -1.95)) {
                    CrossSection.Source = BitmapToBitmapImage(GetDynamicWall((int)Math.Abs(((hitPoint.Y + 2) / 4) * 255), "top"));
                    CrossSection.RenderTransform = new ScaleTransform() { ScaleY = 1 };
                }
            }
        }

        private Bitmap GetDynamicWall(int constant, string axis) {
            Bitmap bitmap = new(256, 256);

            for (int i = 0; i < 256; i++) {
                for (int j = 0; j < 256; j++) {
                    Color color;
                    // gdy górna ściana to kolory: czerwony, żółty, różowy i biały
                    if (axis == "top") { // górna ściana i podstawa
                        color = Color.FromArgb(constant, i, j);
                    } else if (axis == "left") { // lewa ściana i naprzeciwległa do niej
                        color = Color.FromArgb(i, constant, j);
                    } else { // prawa ściana i naprzeciwgległa do niej
                        color = Color.FromArgb(i, j, constant);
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
