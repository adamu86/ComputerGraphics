using Color = System.Drawing.Color;
using Point = System.Windows.Point;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Media3D;
using System.Drawing;
using System.Windows.Media.Imaging;
using System.Drawing.Imaging;
using System.IO;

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

            R_Value.Text = "0";
            G_Value.Text = "0";
            B_Value.Text = "0";

            DisplayColor();
        }


        private void OnMouseDown(object sender, MouseEventArgs e) {
            isRotating = true;
            initialMousePosition = e.GetPosition(Viewport3D);
        }
        private void OnMouseMove(object sender, MouseEventArgs e) {
            if (isRotating) {
                Point point = e.GetPosition(Grid);

                double deltaX = point.X - initialMousePosition.X;
                // double deltaY = point.Y - initialMousePosition.Y;

                rotation.Angle += deltaX;

                initialMousePosition = point;
            }
        }
        private void OnMouseUp(object sender, MouseEventArgs e) {
            isRotating = false;
        }
        private void OnMouseLeave(object sender, MouseEventArgs e) {
            isRotating = false;
        }


        private void R_TextChange(object sender, TextChangedEventArgs e) {
            try {
                if (R_Value.Text.Length > 0) {
                    R_Slider.Value = Double.Parse(R_Value.Text);
                    DisplayColor();
                }
            } catch (Exception) {

            }
        }

        private void G_TextChange(object sender, TextChangedEventArgs e) {
            try {
                if (G_Value.Text.Length > 0) {
                    G_Slider.Value = Double.Parse(G_Value.Text);
                    DisplayColor();
                }
            } catch (Exception) {

            }
        }

        private void B_TextChange(object sender, TextChangedEventArgs e) {
            try {
                if (B_Value.Text.Length > 0) {
                    B_Slider.Value = Double.Parse(B_Value.Text);
                    DisplayColor();
                }
            } catch (Exception) {

            }
        }


        private void R_SliderChange(object sender, RoutedPropertyChangedEventArgs<double> e) {
            R_Value.Text = Math.Floor(R_Slider.Value).ToString();
        }
        private void G_SliderChange(object sender, RoutedPropertyChangedEventArgs<double> e) {
            G_Value.Text = Math.Floor(G_Slider.Value).ToString();
        }
        private void B_SliderChange(object sender, RoutedPropertyChangedEventArgs<double> e) {
            B_Value.Text = Math.Floor(B_Slider.Value).ToString();
        }

        private void DisplayColor() {
            Bitmap bitmap = new(1, 1);

            try {
                bitmap.SetPixel(0, 0, Color.FromArgb(
                (byte)Int32.Parse(R_Value.Text.ToString()),
                (byte)Int32.Parse(G_Value.Text.ToString()),
                (byte)Int32.Parse(B_Value.Text.ToString())
            ));
            } catch (Exception) {

            }

            BitmapImage bitmapImage = BitmapToBitmapImage(bitmap);

            Palette.Source = bitmapImage;

            //for (int i = 255; i > 0; i--) {
            //    for(int j = 255; j > 0; j-=) {
            //        bitmap.SetPixel(255 - j, 255 - i, Color.FromArgb(i, j, j));
            //    }
            //}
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