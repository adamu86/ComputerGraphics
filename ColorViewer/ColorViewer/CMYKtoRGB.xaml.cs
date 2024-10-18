using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ColorViewer
{

    public partial class CMYKtoRGB : Window
    {
        public static CMYKtoRGB Instance { get; set; }
        private CMYK cmyk;
        private Bitmap cmykBitmap = new(1, 1);
        public CMYKtoRGB()
        {
            InitializeComponent();
            Instance = this;
            Closing += OnWindowClosing;

            cmyk = new() { C = 0, M = 0, Y = 0, K = 0 };
            DataContext = cmyk;

            DisplayColor(0, 0, 0, 0);
        }

        public void DisplayColor(double c, double m, double y, double k)
        {
            try
            {
                double r = (1 - Math.Min(1, c/100 * (1 - k/100) + k/100)) * 255;
                double g = (1 - Math.Min(1, m/100 * (1 - k/100) + k/100)) * 255;
                double b = (1 - Math.Min(1, y/100 * (1 - k/100) + k/100)) * 255;

                R_Value.Text = ((int)r).ToString();
                G_Value.Text = ((int)g).ToString();
                B_Value.Text = ((int)b).ToString();

                cmykBitmap.SetPixel(0, 0, Color.FromArgb((int)r, (int)g, (int)b));

                Palette.Source = BitmapToBitmapImage(cmykBitmap);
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
