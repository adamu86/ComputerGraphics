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

        public MainWindow() {
            InitializeComponent();
            pf = new();
            DataContext = pf;

            Instance = this;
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
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            IntPtr memAddress = bmpData.Scan0;
            int byteCount = Math.Abs(bmpData.Stride * bmpData.Height);
            byte[] pixels = new byte[byteCount];

            Marshal.Copy(memAddress, pixels, 0, byteCount);
            switch (op) {
                case Op.Add:
                    for (int i = 0; i < pixels.Length; i += 3) {
                        pixels[i + 2] = (byte)(MinMax(pixels[i + 2] + pf.G));
                        pixels[i + 1] = (byte)(MinMax(pixels[i + 1] + pf.G));
                        pixels[i] = (byte)(MinMax(pixels[i] + pf.B)); 
                    }
                    break;
                case Op.Subtract:
                    for (int i = 0; i < pixels.Length; i += 3) {
                        pixels[i + 2] = (byte)(MinMax(pixels[i + 2] - pf.R));
                        pixels[i + 1] = (byte)(MinMax(pixels[i + 1] - pf.G));
                        pixels[i] = (byte)(MinMax(pixels[i] - pf.B));
                    }
                    break;
                case Op.Multiply:
                    for (int i = 0; i < pixels.Length; i += 3) {
                        pixels[i + 2] = (byte)(MinMax(pixels[i + 2] * Math.Max(1, pf.R)));
                        pixels[i + 1] = (byte)(MinMax(pixels[i + 1] * Math.Max(1, pf.G)));
                        pixels[i] = (byte)(MinMax(pixels[i] * Math.Max(1, pf.B)));
                    }
                    break;
                case Op.Divide:
                    for (int i = 0; i < pixels.Length; i += 3) {
                        pixels[i + 2] = (byte)(MinMax(pixels[i + 2] / Math.Max(1, pf.R)));
                        pixels[i + 1] = (byte)(MinMax(pixels[i + 1] / Math.Max(1, pf.G)));
                        pixels[i] = (byte)(MinMax(pixels[i] / Math.Max(1, pf.B)));
                    }
                    break;
                case Op.Brightness:
                    for (int i = 0; i < pixels.Length; i++) {
                        pixels[i] = (byte)Math.Min(255, Math.Max(0, pixels[i] * (1 + (val / 100))));
                    }
                    break;
                case Op.Grayscale:
                    if (val == 1) {
                        for (int i = 0; i < pixels.Length; i += 3) {
                            byte gray = (byte)((pixels[i] + pixels[i + 1] + pixels[i + 2]) / 3);

                            pixels[i] = gray;
                            pixels[i + 1] = gray;
                            pixels[i + 2] = gray;
                        }
                    } else if (val == 2) {
                        for (int i = 0; i < pixels.Length; i += 3) {
                            byte gray = (byte)((.3 * pixels[i]) + (.59 * pixels[i + 1]) + (.11 * pixels[i + 2]));

                            pixels[i] = gray;
                            pixels[i + 1] = gray;
                            pixels[i + 2] = gray;
                        }
                    }
                    break;
            }
            Marshal.Copy(pixels, 0, memAddress, byteCount);

            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void Smooth(object sender, RoutedEventArgs e) {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            IntPtr memAddress = bmpData.Scan0;
            int byteCount = bmpData.Stride * bmpData.Height;
            byte[] pixels = new byte[byteCount];

            Marshal.Copy(memAddress, pixels, 0, byteCount);
            for (int i = 0; i < imageBitmap.Height; i++) {
                for (int j = 0; j < bmpData.Stride; j+=3) {
                    int r = 0, g = 0, b = 0;
                    for (int k = -1; k <= 1; k++) {
                        int ik = Math.Max(0, Math.Min(imageBitmap.Height - 1, i + k));
                        for (int l = -1; l <= 1; l++) {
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
            Marshal.Copy(pixels, 0, memAddress, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void Median(object sender, RoutedEventArgs e) {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            IntPtr memAddress = bmpData.Scan0;
            int byteCount = bmpData.Stride * bmpData.Height;
            byte[] pixels = new byte[byteCount];

            Marshal.Copy(memAddress, pixels, 0, byteCount);
            for (int i = 0; i < imageBitmap.Height; i++) {
                for (int j = 0; j < bmpData.Stride; j += 3) {
                    List<int> r = [], g = [], b = [];
                    for (int k = -1; k <= 1; k++) {
                        int ik = Math.Max(0, Math.Min(imageBitmap.Height - 1, i + k));
                        for (int l = -1; l <= 1; l++) {
                            int jl = Math.Max(0, Math.Min(j, j + (l * 3)));

                            int idx = (bmpData.Stride * ik) + jl;
                            r.Add(pixels[idx + 2]);
                            g.Add(pixels[idx + 1]);
                            b.Add(pixels[idx]);
                        }
                    }

                    r.Sort((a, b) => a.CompareTo(b));
                    g.Sort((a, b) => a.CompareTo(b));
                    b.Sort((a, b) => a.CompareTo(b));

                    int pIdx = bmpData.Stride * i + j;
                    pixels[pIdx + 2] = (byte)(r[r.Count / 2]);
                    pixels[pIdx + 1] = (byte)(g[g.Count / 2]);
                    pixels[pIdx] = (byte)(b[b.Count / 2]);
                }
            }
            Marshal.Copy(pixels, 0, memAddress, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void EdgeHorizontal(object sender, RoutedEventArgs e) {
            double[,] mask = new double[,] {
                { -1, -2, -1 },
                { 0, 0, 0 },
                { 1, 2, 1 }
            };

            Edge(mask);
        }

        private void EdgeVertical(object sender, RoutedEventArgs e) {
            double[,] mask = new double[,] {
                { -1, 0, 1 },
                { -2, 0, 2 },
                { -1, 0, 1 }
            };

            Edge(mask);
        }

        private void Edge(double[,] mask) {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            IntPtr memAddress = bmpData.Scan0;
            int byteCount = bmpData.Stride * bmpData.Height;
            byte[] pixels = new byte[byteCount];

            double[,] sobel = mask;

            Marshal.Copy(memAddress, pixels, 0, byteCount);

            byte[] resultPixels = new byte[byteCount];

            // uncomment to grayscale image
            //for (int i = 0; i < pixels.Length; i += 3) {
            //    byte gray = (byte)((.3 * pixels[i]) + (.59 * pixels[i + 1]) + (.11 * pixels[i + 2]));
            //    pixels[i] = gray;
            //    pixels[i + 1] = gray;
            //    pixels[i + 2] = gray;
            //}

            for (int i = 0; i < imageBitmap.Height; i++) {
                for (int j = 0; j < bmpData.Stride; j += 3) {
                    double r = 0.0, g = 0.0, b = 0.0;
                    for (int k = -1; k <= 1; k++) {
                        int ik = Math.Max(0, Math.Min(imageBitmap.Height - 1, i + k));
                        for (int l = -1; l <= 1; l++) {
                            int jl = Math.Max(0, Math.Min(j, j + (l * 3)));

                            int idx = (bmpData.Stride * ik) + jl;
                            
                            r += pixels[idx + 2] * sobel[k + 1, l + 1];
                            g += pixels[idx + 1] * sobel[k + 1, l + 1];
                            b += pixels[idx] * sobel[k + 1, l + 1];
                        }
                    }

                    r = Math.Min(255, Math.Max(0, Math.Abs(r)));
                    g = Math.Min(255, Math.Max(0, Math.Abs(g)));
                    b = Math.Min(255, Math.Max(0, Math.Abs(b)));

                    int pIdx = bmpData.Stride * i + j;
                    resultPixels[pIdx + 2] = (byte)r;
                    resultPixels[pIdx + 1] = (byte)g;
                    resultPixels[pIdx] = (byte)b;
                }
            }
            Marshal.Copy(resultPixels, 0, memAddress, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }
       
        private void Sharpen(object sender, RoutedEventArgs e) {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            IntPtr memAddress = bmpData.Scan0;
            int byteCount = bmpData.Stride * bmpData.Height;
            byte[] pixels = new byte[byteCount];

            double[,] mask = new double[,] {
                { 0, -1, 0 },
                { -1, 5, -1 },
                { 0, -1, 0 }
            };

            Marshal.Copy(memAddress, pixels, 0, byteCount);

            byte[] resultPixels = new byte[byteCount];

            for (int i = 0; i < imageBitmap.Height; i++)
            {
                for (int j = 0; j < bmpData.Stride; j += 3)
                {
                    double r = 0.0, g = 0.0, b = 0.0;
                    for (int k = -1; k <= 1; k++)
                    {
                        int ik = Math.Max(0, Math.Min(imageBitmap.Height - 1, i + k));
                        for (int l = -1; l <= 1; l++)
                        {
                            int jl = Math.Max(0, Math.Min(j, j + (l * 3)));

                            int idx = (bmpData.Stride * ik) + jl;

                            r += pixels[idx + 2] * mask[k + 1, l + 1];
                            g += pixels[idx + 1] * mask[k + 1, l + 1];
                            b += pixels[idx] * mask[k + 1, l + 1];
                        }
                    }

                    r = Math.Min(255, Math.Max(0, Math.Abs(r)));
                    g = Math.Min(255, Math.Max(0, Math.Abs(g)));
                    b = Math.Min(255, Math.Max(0, Math.Abs(b)));

                    int pIdx = bmpData.Stride * i + j;
                    resultPixels[pIdx + 2] = (byte)r;
                    resultPixels[pIdx + 1] = (byte)g;
                    resultPixels[pIdx] = (byte)b;
                }
            }
            Marshal.Copy(resultPixels, 0, memAddress, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void Gauss(object sender, RoutedEventArgs e) {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            IntPtr memAddress = bmpData.Scan0;
            int byteCount = bmpData.Stride * bmpData.Height;
            byte[] pixels = new byte[byteCount];

            double[,] mask = new double[,] {
                { 1.0/16, 2.0/16, 1.0/16 },
                { 2.0/16, 4.0/16, 2.0/16 },
                { 1.0/16, 2.0/16, 1.0/16 }
            };

            Marshal.Copy(memAddress, pixels, 0, byteCount);

            byte[] resultPixels = new byte[byteCount];

            for (int i = 0; i < imageBitmap.Height; i++)
            {
                for (int j = 0; j < bmpData.Stride; j += 3)
                {
                    double r = 0.0, g = 0.0, b = 0.0;
                    for (int k = -1; k <= 1; k++)
                    {
                        int ik = Math.Max(0, Math.Min(imageBitmap.Height - 1, i + k));
                        for (int l = -1; l <= 1; l++)
                        {
                            int jl = Math.Max(0, Math.Min(j, j + (l * 3)));

                            int idx = (bmpData.Stride * ik) + jl;

                            r += pixels[idx + 2] * mask[k + 1, l + 1];
                            g += pixels[idx + 1] * mask[k + 1, l + 1];
                            b += pixels[idx] * mask[k + 1, l + 1];
                        }
                    }

                    r = Math.Min(255, Math.Max(0, r));
                    g = Math.Min(255, Math.Max(0, g));
                    b = Math.Min(255, Math.Max(0, b));

                    int pIdx = bmpData.Stride * i + j;
                    resultPixels[pIdx + 2] = (byte)r;
                    resultPixels[pIdx + 1] = (byte)g;
                    resultPixels[pIdx] = (byte)b;
                }
            }
            Marshal.Copy(resultPixels, 0, memAddress, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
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
            if (imageBitmap == null) return;
            pf.R = 0;
            pf.G = 0;
            pf.B = 0;
            pf.Brightness = 0;
            pf.Grayscale = 0;

            Image.Source = imageMain;
            imageBitmap = BitmapImageToBitmap(imageMain);
        }

        private void FilterPoint(object sender, RoutedEventArgs e) {
            if (pf.IsAddition) {
                OperateOnImage(Op.Add);
            } else if (pf.IsSubtraction) {
                OperateOnImage(Op.Subtract);
            } else if (pf.IsMultiplication) {
                OperateOnImage(Op.Multiply);
            } else if (pf.IsDivision) {
                OperateOnImage(Op.Divide);
            }
        }

        private void FilterPointBG(object sender, RoutedEventArgs e) {
            OperateOnImage(Op.Brightness, pf.Brightness);
            OperateOnImage(Op.Grayscale, pf.Grayscale);
        }

        private double MinMax(double value) {
            return Math.Min(255, Math.Max(0, value));
        }
    }
}