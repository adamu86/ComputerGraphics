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
    private readonly Data d;
    [DllImport("Kernel32")]
    public static extern void AllocConsole();

    [DllImport("Kernel32")]
    public static extern void FreeConsole();

    public MainWindow()
    {
        InitializeComponent();
        AllocConsole();
        d = new Data();
        DataContext = d;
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

        if (!d.Hmin.HasValue && !d.Hmax.HasValue && !d.S.HasValue && !d.L.HasValue) return;

        var bmpData = _imageBitmap.LockBits(new Rectangle(0, 0, _imageBitmap.Width, _imageBitmap.Height), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
        var memAddress = bmpData.Scan0;
        var byteCount = bmpData.Stride * bmpData.Height;
        var pixels = new byte[byteCount];

        var height = _imageBitmap.Height - 1;
        var width = bmpData.Stride - 3;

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

                if (IsColor(red, green, blue)) {
                    pixels[pIdx] = 255;
                    pixels[pIdx + 1] = 255;
                    pixels[pIdx + 2] = 255;
                    colorPixels++;
                } else {
                    pixels[pIdx] = 0;
                    pixels[pIdx + 1] = 0;
                    pixels[pIdx + 2] = 0;
                }
            }
        }
        Marshal.Copy(pixels, 0, memAddress, byteCount);
        _imageBitmap.UnlockBits(bmpData);
        Image.Source = BitmapToBitmapImage(_imageBitmap);

        var percentage = colorPixels / (double)totalPixels * 100.0;
        PercentTextBox.Text = Math.Round(percentage, 6).ToString() + " " + "%";
    }

    private void PerformGreenFilteringButton_Click(object s, RoutedEventArgs e) {
        if (_imageBitmap == null) return;

        var bmpData = _imageBitmap.LockBits(new Rectangle(0, 0, _imageBitmap.Width, _imageBitmap.Height), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
        var memAddress = bmpData.Scan0;
        var byteCount = bmpData.Stride * bmpData.Height;
        var pixels = new byte[byteCount];

        var height = _imageBitmap.Height - 1;
        var width = bmpData.Stride - 3;

        var colorPixels = 0;
        var totalPixels = _imageBitmap.Width * _imageBitmap.Height;

        Marshal.Copy(memAddress, pixels, 0, byteCount);
        for (var i = 0; i <= height; i++) {
            for (var j = 0; j <= width; j += 3) {
                var pIdx = bmpData.Stride * i + j;

                var blue = pixels[pIdx];
                var green = pixels[pIdx + 1];
                var red = pixels[pIdx + 2];

                if (IsColorGreen(red, green, blue)) {
                    pixels[pIdx] = 255;
                    pixels[pIdx + 1] = 255;
                    pixels[pIdx + 2] = 255;
                    colorPixels++;
                } else {
                    pixels[pIdx] = 0;
                    pixels[pIdx + 1] = 0;
                    pixels[pIdx + 2] = 0;
                }
            }
        }
        Marshal.Copy(pixels, 0, memAddress, byteCount);
        _imageBitmap.UnlockBits(bmpData);
        Image.Source = BitmapToBitmapImage(_imageBitmap);

        var percentage = colorPixels / (double)totalPixels * 100.0;
        PercentTextBox.Text = Math.Round(percentage, 6).ToString() + " " + "%";
    }

    private void DilateButton_Click(object? s, RoutedEventArgs? e) {
        if (_imageBitmap == null || d.StructureElementMatrix == null) return;

        BitmapData bmpData = _imageBitmap.LockBits(new Rectangle(0, 0, _imageBitmap.Width, _imageBitmap.Height), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
        IntPtr memAddress = bmpData.Scan0;
        int byteCount = bmpData.Stride * bmpData.Height;
        byte[] pixels = new byte[byteCount];
        byte[] result = new byte[byteCount];

        Marshal.Copy(memAddress, pixels, 0, byteCount);
        int size = (d.StructureElementMatrix.GetLength(0) - 1) / 2;

        int height = _imageBitmap.Height - 1;
        int width = bmpData.Stride - (size + 1) * 3;

        for (int i = 0; i <= height; i++) {
            for (int j = 0; j <= width; j += 3) {
                int maxR = -1, maxG = -1, maxB = -1;
                for (int ky = -size; ky <= size; ky++) {
                    int ik = Math.Max(0, Math.Min(height, i + ky));
                    for (int kx = -size; kx <= size; kx++) {
                        int jl = Math.Max(0, Math.Min(width, j + (kx * 3)));
                        int idx = (bmpData.Stride * ik) + jl;

                        if (d.StructureElementMatrix[ky + size, kx + size]) {
                            maxR = Math.Max(maxR, pixels[idx + 2]);
                            maxG = Math.Max(maxG, pixels[idx + 1]);
                            maxB = Math.Max(maxB, pixels[idx]);
                        }
                    }
                }

                bool set = maxR > -1 && maxG > -1 && maxB > -1;
                int index = bmpData.Stride * i + j;

                result[index + 2] = set ? (byte)maxR : pixels[index + 2];
                result[index + 1] = set ? (byte)maxG : pixels[index + 1];
                result[index] = set ? (byte)maxB : pixels[index];
            }
        }
        Marshal.Copy(result, 0, memAddress, byteCount);
        _imageBitmap.UnlockBits(bmpData);
        Image.Source = BitmapToBitmapImage(_imageBitmap);
    }

    private void ErodeButton_Click(object? s, RoutedEventArgs? e) {
        if (_imageBitmap == null || d.StructureElementMatrix == null) return;

        BitmapData bmpData = _imageBitmap.LockBits(new Rectangle(0, 0, _imageBitmap.Width, _imageBitmap.Height), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
        IntPtr memAddress = bmpData.Scan0;
        int byteCount = bmpData.Stride * bmpData.Height;
        byte[] pixels = new byte[byteCount];
        byte[] result = new byte[byteCount];

        Marshal.Copy(memAddress, pixels, 0, byteCount);
        int size = (d.StructureElementMatrix.GetLength(0) - 1) / 2;

        int height = _imageBitmap.Height - 1;
        int width = bmpData.Stride - (size + 1) * 3;

        for (int i = 0; i <= height; i++) {
            for (int j = 0; j <= width; j += 3) {
                int maxR = 256, maxG = 256, maxB = 256;
                for (int ky = -size; ky <= size; ky++) {
                    int ik = Math.Max(0, Math.Min(height, i + ky));
                    for (int kx = -size; kx <= size; kx++) {
                        int jl = Math.Max(0, Math.Min(width, j + (kx * 3)));
                        int idx = (bmpData.Stride * ik) + jl;

                        if (d.StructureElementMatrix[ky + size, kx + size]) {
                            maxR = Math.Min(maxR, pixels[idx + 2]);
                            maxG = Math.Min(maxG, pixels[idx + 1]);
                            maxB = Math.Min(maxB, pixels[idx]);
                        }
                    }
                }

                bool set = maxR < 256 && maxG < 256 && maxB < 256;
                int index = bmpData.Stride * i + j;

                result[index + 2] = set ? (byte)maxR : pixels[index + 2];
                result[index + 1] = set ? (byte)maxG : pixels[index + 1];
                result[index] = set ? (byte)maxB : pixels[index];
            }
        }
        Marshal.Copy(result, 0, memAddress, byteCount);
        _imageBitmap.UnlockBits(bmpData);
        Image.Source = BitmapToBitmapImage(_imageBitmap);
    }

    private bool IsColorGreen(byte red, byte green, byte blue) {
        return green > red + d.T && green > blue + d.T;
    }

    // korzysta z HSL
    //public bool IsColor(int r, int g, int b) {
    //    Color color = Color.FromArgb(r, g, b);
    //    double hue = color.GetHue();
    //    double saturation = color.GetSaturation();
    //    double value = color.GetBrightness();

    //    return hue >= d.Hmin && hue <= d.Hmax && saturation >= (d.S / 100) && value >= (d.L / 100);
    //}

    // korzysta z HSV
    public bool IsColor(int r, int g, int b) {
        double rN = r / 255.0;
        double gN = g / 255.0;
        double bN = b / 255.0;

        double max = Math.Max(rN, Math.Max(gN, bN));
        double min = Math.Min(rN, Math.Min(gN, bN));
        double delta = max - min;

        double hue = 0;

        if (delta > 0) {
            if (max == rN) {
                hue = 60 * (((gN - bN) / delta) % 6);
            } else if (max == gN) {
                hue = 60 * (((bN - rN) / delta) + 2);
            } else if (max == bN) {
                hue = 60 * (((rN - gN) / delta) + 4);
            }
        }

        hue = (hue + 360) % 360;

        double saturation = max == 0 ? 0 : (delta / max) * 100;

        double value = max * 100;

        return hue >= d.Hmin && hue <= d.Hmax && saturation >= d.S && value >= d.L;
    }


    private void StructureElementButton_Click(object sender, RoutedEventArgs e) {
        StructureElementWindow sew = new(d);
        sew.Show();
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

    private void OpeningButton_Click(object s, RoutedEventArgs e) {
        ErodeButton_Click(s, e);
        DilateButton_Click(s, e);
    }

    private void ClosingButton_Click(object s, RoutedEventArgs e) {
        DilateButton_Click(s, e);
        ErodeButton_Click(s, e);
    }
}