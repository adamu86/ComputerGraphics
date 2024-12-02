using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace ColorPercent;

public partial class MainWindow : Window
{
    private readonly OpenFileDialog _dialog = new();
    private Bitmap? _imageBitmap;
    private readonly Data data;

    public MainWindow()
    {
        InitializeComponent();
        data = new Data();
        DataContext = data;
    }

    private void LoadImageButton_Click(object s, RoutedEventArgs e)
    {
        _dialog.Title = "Otwórz plik";
        _dialog.FileName = "";
        _dialog.Filter = "Wszystkie pliki (*.*)|*.*";

        var result = _dialog.ShowDialog();

        if (result != true) return;

        if (Path.GetExtension(_dialog.FileName).ToLower().Equals(".png") ||
            Path.GetExtension(_dialog.FileName).ToLower().Equals(".jpg") ||
            Path.GetExtension(_dialog.FileName).ToLower().Equals(".jpeg"))
            try
            {
                var image = new BitmapImage(new Uri(_dialog.FileName));
                _imageBitmap = BitmapImageToBitmap(image);
                Image.Source = image;
            }
            catch (Exception)
            {
                MessageBox.Show("Nieobsługiwany format lub uszkodzony plik");
            }
        else
            MessageBox.Show("Nieobsługiwany format");
    }

    private void PerformFilteringButton_Click(object s, RoutedEventArgs e)
    {
        if (_imageBitmap == null) return;
        Rectangle rect = new(0, 0, _imageBitmap.Width, _imageBitmap.Height);
        var bmpData = _imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
        var memAddress = bmpData.Scan0;
        var byteCount = bmpData.Stride * bmpData.Height;
        var pixels = new byte[byteCount];

        var height = _imageBitmap.Height - 1;
        var width = bmpData.Stride - 6;

        var colorPixels = 0;
        var totalPixels = _imageBitmap.Width * _imageBitmap.Height;

        Marshal.Copy(memAddress, pixels, 0, byteCount);
        for (var i = 0; i <= height; i++)
        {
            for (var j = 0; j <= width; j += 3)
            {
                var pIdx = bmpData.Stride * i + j;

                var blue = pixels[pIdx];
                var green = pixels[pIdx + 1];
                var red = pixels[pIdx + 2];

                if (IsColor(red, green, blue)) colorPixels++;
            }
        }

        _imageBitmap.UnlockBits(bmpData);

        var percentage = colorPixels / (double)totalPixels * 100.0;
        Console.WriteLine($"{percentage:F4}%");
    }

    private bool IsColor(byte red, byte green, byte blue)
    {
        if (!data.R.HasValue || !data.G.HasValue || !data.B.HasValue || !data.Tolerance.HasValue) return false;
        
        int rVal = data.R.Value, gVal = data.G.Value, bVal = data.B.Value;
        int t = data.Tolerance.Value;

        return Math.Abs(red - rVal) <= t && Math.Abs(green - gVal) <= t && Math.Abs(blue - bVal) <= t;
    }

    private Bitmap BitmapImageToBitmap(BitmapImage bitmapImage)
    {
        using MemoryStream stream = new();
        BitmapEncoder enc = new BmpBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(bitmapImage));
        enc.Save(stream);
        Bitmap bmp = new(stream);

        return new Bitmap(bmp);
    }
}