using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace PicFX {
    public partial class MainWindow : Window {

        public static MainWindow Instance { get; set; }
        private readonly OpenFileDialog dialog = new();
        private BitmapImage imageMain;
        private Bitmap imageBitmap;
        private PointFilter pf;

        [DllImport("Kernel32")]
        public static extern void AllocConsole();

        [DllImport("Kernel32", SetLastError = true)]
        public static extern void FreeConsole();


        public MainWindow() {
            InitializeComponent();
            pf = new();
            DataContext = pf;

            Instance = this;

            AllocConsole();
        }

        private void Load(object sender, RoutedEventArgs e) {
            dialog.Title = "Otwórz plik";
            dialog.FileName = "";
            dialog.Filter = "Wszystkie pliki (*.*)|*.*";

            bool? result = dialog.ShowDialog();

            if (result == true) {
                if (Path.GetExtension(dialog.FileName).ToLower().Equals(".png") ||
                    Path.GetExtension(dialog.FileName).ToLower().Equals(".jpg") ||
                    Path.GetExtension(dialog.FileName).ToLower().Equals(".jpeg")) {
                    try {
                        imageMain = new BitmapImage(new Uri(dialog.FileName));
                        imageBitmap = BitmapImageToBitmap(imageMain);
                        Image.Source = imageMain;

                        Console.WriteLine(imageBitmap.GetPixel(0, 0));
                    } catch (Exception) {
                        MessageBox.Show("Nieobsługiwany format lub uszkodzony plik");
                    }
                } else {
                    MessageBox.Show("Nieobsługiwany format");
                }
            }
        }

        public void OperateOnImage(string op, double val = 0) {
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, imageBitmap.PixelFormat);
            IntPtr memAddress = bmpData.Scan0;
            int byteCount = Math.Abs(bmpData.Stride * bmpData.Height);
            byte[] pixels = new byte[byteCount];

            Marshal.Copy(memAddress, pixels, 0, byteCount);
            switch (op) {
                case Op.Add:
                    for (int i = 0; i < pixels.Length; i++) {
                        pixels[i] = (byte)(pixels[i] + val);
                    }
                    break;
                case Op.Subtract:
                    for (int i = 0; i < pixels.Length; i++) {
                        pixels[i] = (byte)(pixels[i] - val);
                    }
                    break;
                case Op.Multiply:
                    for (int i = 0; i < pixels.Length; i++) {
                        pixels[i] = (byte)(pixels[i] * Math.Max(1, val));
                    }
                    break;
                case Op.Divide:
                    for (int i = 0; i < pixels.Length; i++) {
                        pixels[i] = (byte)(pixels[i] / val);
                    }
                    break;
                case Op.Brightness:
                    for (int i = 0; i < pixels.Length; i++) {
                        pixels[i] = (byte)Math.Min(255, Math.Max(0, pixels[i] * (1 + (val / 100))));
                    }
                    break;
                case Op.Grayscale:
                    if (val == 1) {
                        for (int i = 0; i < pixels.Length; i += 4) {
                            byte gray = (byte)((pixels[i] + pixels[i + 1] + pixels[i + 2]) / 3);

                            pixels[i] = gray;
                            pixels[i + 1] = gray;
                            pixels[i + 2] = gray;
                            // pixels[i + 4] to kanał alfa
                        }
                    } else if (val == 2) {
                        for (int i = 0; i < pixels.Length; i += 4) {
                            byte gray = (byte)((.3 * pixels[i]) + (.59 * pixels[i + 1]) + (.11 * pixels[i + 2]));

                            pixels[i] = gray;
                            pixels[i + 1] = gray;
                            pixels[i + 2] = gray;
                            // pixels[i + 4] to kanał alfa
                        }
                    }
                    break;
            }
            Marshal.Copy(pixels, 0, memAddress, byteCount);

            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void Smooth(object sender, RoutedEventArgs e) {
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            IntPtr memAddress = bmpData.Scan0;
            int byteCount = Math.Abs(bmpData.Stride * bmpData.Height);
            byte[] pixels = new byte[byteCount];
            int inte = 0;
            Marshal.Copy(memAddress, pixels, 0, byteCount);
            for (int i = 0; i < imageBitmap.Height; i++) {
                for (int j = 0; j < bmpData.Stride; j+=3) {
                    int r = 0, g = 0, b = 0;
                    for (int k = -2; k <= 2; k++) {
                        int ik = Math.Max(0, Math.Min(imageBitmap.Height - 1, i + k));
                        for (int l = -2; l <= 2; l++) {
                            int jl = Math.Max(0, Math.Min(bmpData.Stride - 3, j + (l * 3)));

                            int idx = (bmpData.Stride * ik) + jl;
                            r += pixels[idx + 2];
                            g += pixels[idx + 1];
                            b += pixels[idx];
                        }
                    }
                    
                    int count = 9;
                    int pIdx = bmpData.Stride * i + j;
                    pixels[pIdx + 2] = (byte)(r / count);
                    pixels[pIdx + 1] = (byte)(g / count);
                    pixels[pIdx] = (byte)(b / count);
                }
            }
            Console.WriteLine(bmpData.Stride);
            Marshal.Copy(pixels, 0, memAddress, byteCount);

            imageBitmap.UnlockBits(bmpData);

            Image.Source = BitmapToBitmapImage(imageBitmap);

            Console.WriteLine(inte);
        }

        private void Median(object sender, RoutedEventArgs e) {

        }

        
        private void Edge(object sender, RoutedEventArgs e) {

        }
       
        private void Sharpen(object sender, RoutedEventArgs e) {

        }

        private void Gauss(object sender, RoutedEventArgs e) {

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

        private Bitmap BitmapImageToBitmap(BitmapImage bitmapImage) {
            using MemoryStream stream = new();
            BitmapEncoder enc = new BmpBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bitmapImage));
            enc.Save(stream);
            Bitmap bmp = new(stream);

            return new Bitmap(bmp);
        }

        private void Reset(object sender, RoutedEventArgs e) {
            ResetImage();
        }

        private void ResetImage() {
            pf.Add = 0;
            pf.Subtract = 0;
            pf.Multiply = 0;
            pf.Divide = 0;
            pf.Brightness = 0;
            pf.Grayscale = 0;

            Image.Source = imageMain;
            imageBitmap = BitmapImageToBitmap(imageMain);
        }
    }
}