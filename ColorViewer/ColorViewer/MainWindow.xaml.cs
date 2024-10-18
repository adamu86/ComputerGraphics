using Point = System.Windows.Point;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace ColorViewer {
    public partial class MainWindow : Window {

        public MainWindow() {
            InitializeComponent();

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

        private void OpenRGBCube(object sender, RoutedEventArgs e)
        {
            RGBCube window = new();
            window.Show();
            this.Close();
        }
    }
}