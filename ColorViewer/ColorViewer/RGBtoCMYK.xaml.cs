using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ColorViewer
{
    public partial class RGBtoCMYK : Window
    {
        public static RGBtoCMYK Instance { get; set; }
        private RGB rgb;
        private Bitmap rgbBitmap = new(1, 1);

        public RGBtoCMYK()
        {
            InitializeComponent();
            Instance = this;
            Closing += OnWindowClosing;

            rgb = new() { R = 0, G = 0, B = 0 };
            DataContext = rgb;

            DisplayColor(0, 0, 0, 100);
        }

        public void DisplayColor(double c, double m, double y, double k)
        {
            try
            {
                rgbBitmap.SetPixel(0, 0, Color.FromArgb(rgb.R, rgb.G, rgb.B));
                Palette.Source = BitmapToBitmapImage(rgbBitmap);

                C_Value.Text = Math.Round(c, 3).ToString();
                M_Value.Text = Math.Round(m, 3).ToString();
                Y_Value.Text = Math.Round(y, 3).ToString();
                K_Value.Text = Math.Round(k, 3).ToString();
            }
            catch (Exception)
            {

            }
        }

        private BitmapImage BitmapToBitmapImage(Bitmap bitmap)
        {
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

        public void OnWindowClosing(object sender, CancelEventArgs e)
        {
            new MainWindow().Show();
        }
    }
}
