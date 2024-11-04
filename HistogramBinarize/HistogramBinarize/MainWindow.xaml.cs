using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Controls;

namespace HistogramBinarize {
    public partial class MainWindow : Window {
        private readonly OpenFileDialog dialog = new();
        private BitmapImage imageMain;
        private Bitmap imageBitmap;

        [DllImport("Kernel32")]
        public static extern void AllocConsole();

        [DllImport("Kernel32", SetLastError = true)]
        public static extern void FreeConsole();
        private HB hb;

        public MainWindow() {
            InitializeComponent();
            AllocConsole();
            hb = new();
            DataContext = hb;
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
                    } catch (Exception) {
                        MessageBox.Show("Nieobsługiwany format lub uszkodzony plik");
                    }
                } else {
                    MessageBox.Show("Nieobsługiwany format");
                }
            }
        }

        private void Apply(object sender, RoutedEventArgs e) {
            if (hb.IsExpand) {
                ExpandHistogram();
            } else if (hb.IsEqualize) {
                EqualizeHistogram();
            } else if (hb.IsManual) {
                ManualBinarise();
            } else if (hb.IsPercentBlackSelection) {
                PercentBlackSelectionBinarise();
            } else if (hb.IsMeanIterativeSelection) {
                MeanIterativeSelectionBinarise();
            } else if (hb.IsEntropySelection) {
                EntropySelectionBinarize();
            }
        }

        private void ExpandHistogram() {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            int byteCount = Math.Abs(bmpData.Stride * bmpData.Height);
            byte[] pixels = new byte[byteCount];
            int rMin = 255, rMax = 0, gMin = 255, gMax = 0, bMin = 255, bMax = 0;

            Marshal.Copy(bmpData.Scan0, pixels, 0, byteCount);     
            for (int i = 0; i < pixels.Length; i += 3) {
                int r = pixels[i + 2];
                int g = pixels[i + 1];
                int b = pixels[i];

                if (r < rMin) rMin = r;
                if (r > rMax) rMax = r;

                if (g < gMin) gMin = g;
                if (g > gMax) gMax = g;

                if (b < bMin) bMin = b;
                if (b > bMax) bMax = b;
            }
            for (int i = 0; i < pixels.Length; i += 3) {
                int r = ((pixels[i + 2] - rMin) * 255 / (rMax - rMin));
                int g = ((pixels[i + 1] - gMin) * 255 / (gMax - gMin));
                int b = ((pixels[i] - bMin) * 255 / (bMax - bMin));

                pixels[i + 2] = (byte)Math.Min(255, Math.Max(0, r));
                pixels[i + 1] = (byte)Math.Min(255, Math.Max(0, g));
                pixels[i] = (byte)Math.Min(255, Math.Max(0, b));
            }
            Marshal.Copy(pixels, 0, bmpData.Scan0, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void EqualizeHistogram() {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            int byteCount = Math.Abs(bmpData.Stride * bmpData.Height);
            int pixelCount = (imageBitmap.Width * imageBitmap.Height);
            byte[] pixels = new byte[byteCount];

            int[] rH = new int[256], gH = new int[256], bH = new int[256];
            float[] pR = new float[256], pG = new float[256], pB = new float[256];

            Marshal.Copy(bmpData.Scan0, pixels, 0, byteCount);
            for (int i = 0; i < pixels.Length; i += 3) {
                rH[pixels[i + 2]]++;
                gH[pixels[i + 1]]++;
                bH[pixels[i]]++;
            }

            for (int i = 0; i < 256; i++) {
                pR[i] = rH[i] / (float)pixelCount;
                pG[i] = gH[i] / (float)pixelCount;
                pB[i] = bH[i] / (float)pixelCount;
            }

            for (int i = 0; i < pixels.Length; i+=3) {
                float sumR = 0, sumG = 0, sumB = 0;

                for (int j = 0; j < pixels[i + 2]; j++) {
                    sumR += pR[j];
                }

                for (int j = 0; j < pixels[i + 1]; j++) {
                    sumG += pG[j];
                }

                for (int j = 0; j < pixels[i]; j++) {
                    sumB += pB[j];
                }

                pixels[i + 2] = (byte)Math.Min(255, Math.Max(0, sumR * 255));
                pixels[i + 1] = (byte)Math.Min(255, Math.Max(0, sumG * 255));
                pixels[i] = (byte)Math.Min(255, Math.Max(0, sumB * 255));
            }

            Marshal.Copy(pixels, 0, bmpData.Scan0, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void ManualBinarise() {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            int byteCount = Math.Abs(bmpData.Stride * bmpData.Height);
            byte[] pixels = new byte[byteCount];

            Marshal.Copy(bmpData.Scan0, pixels, 0, byteCount);
            for (int i = 0; i < pixels.Length; i += 3) {
                int brightness = (byte)((pixels[i + 2] * 0.299) + (pixels[i + 1] * 0.587) + (pixels[i] * 0.114));

                int newValue = brightness >= hb.ManualValue ? 255 : 0;

                pixels[i + 2] = (byte)newValue;
                pixels[i + 1] = (byte)newValue;
                pixels[i] = (byte)newValue;
            }

            Marshal.Copy(pixels, 0, bmpData.Scan0, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void PercentBlackSelectionBinarise() {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            int byteCount = Math.Abs(bmpData.Stride * bmpData.Height);
            byte[] pixels = new byte[byteCount];

            int[] h = new int[256];
            int pixelCount = imageBitmap.Width * imageBitmap.Height;

            Marshal.Copy(bmpData.Scan0, pixels, 0, byteCount);

            for (int i = 0; i < pixels.Length; i += 3) {
                int brightness = (int)((pixels[i + 2] * 0.299) + (pixels[i + 1] * 0.587) + (pixels[i] * 0.114));
                h[brightness]++;
            }

            int K, sum = 0;
            for (K = 0; K < 256; K++) {
                sum += h[K];
                if (sum >= (pixelCount * (hb.PBSValue / 100))) {
                    break;
                }
            }

            for (int i = 0; i < pixels.Length; i += 3) {
                int brightness = (int)((pixels[i + 2] * 0.299) + (pixels[i + 1] * 0.587) + (pixels[i] * 0.114));
                int newValue = brightness >= K ? 255 : 0;

                pixels[i + 2] = (byte)newValue;
                pixels[i + 1] = (byte)newValue;
                pixels[i] = (byte)newValue;
            }

            Marshal.Copy(pixels, 0, bmpData.Scan0, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void MeanIterativeSelectionBinarise() {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            int byteCount = Math.Abs(bmpData.Stride * bmpData.Height);
            byte[] pixels = new byte[byteCount];

            int[] h = new int[256];
            int pixelCount = imageBitmap.Width * imageBitmap.Height;

            Marshal.Copy(bmpData.Scan0, pixels, 0, byteCount);
            for (int i = 0; i < pixels.Length; i += 3) {
                int brightness = (int)((pixels[i + 2] * 0.299) + (pixels[i + 1] * 0.587) + (pixels[i] * 0.114));
                h[brightness]++;
            }

            byte Tk = 0, Tk_1;
            int N = 255;
            double TbNum, TbDen, TwNum, TwDen;

            do {
                Tk_1 = Tk;
                TbNum = TbDen = TwNum = TwDen = 0;

                for (int i = 0; i <= Tk_1; i++) {
                    TbNum += (i * h[i]);
                }
                for (int i = 0; i <= Tk_1; i++) {
                    TbDen += h[i];
                }

                for (int j = Tk_1 + 1; j <= N; j++) {
                    TwNum += (j * h[j]);
                }
                for (int j = Tk_1 + 1; j <= N; j++) {
                    TwDen += h[j];
                }

                if (TbDen == 0 || TwDen == 0) continue;

                double Tb = (TbNum / (double)TbDen);
                double Tw = (TwNum / (double)TwDen);

                Tk = (byte)((Tb + Tw) / 2);
            } while (Tk != Tk_1);

            for (int i = 0; i < pixels.Length; i += 3) {
                int brightness = (int)((pixels[i + 2] * 0.299) + (pixels[i + 1] * 0.587) + (pixels[i] * 0.114));
                int newValue = brightness >= Tk ? 255 : 0;

                pixels[i + 2] = (byte)newValue;
                pixels[i + 1] = (byte)newValue;
                pixels[i] = (byte)newValue;
            }

            Marshal.Copy(pixels, 0, bmpData.Scan0, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void EntropySelectionBinarize() {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            int byteCount = Math.Abs(bmpData.Stride * bmpData.Height);
            byte[] pixels = new byte[byteCount];

            int[] h = new int[256]; 
            float[] p = new float[256];
            int pixelCount = imageBitmap.Width * imageBitmap.Height;

            Marshal.Copy(bmpData.Scan0, pixels, 0, byteCount);
            for (int i = 0; i < pixels.Length; i += 3) {
                int brightness = (int)((pixels[i + 2] * 0.299) + (pixels[i + 1] * 0.587) + (pixels[i] * 0.114));
                h[brightness]++;
            }

            for (int i = 0; i < 256; i++) {
                p[i] = h[i] / (float)pixelCount;
            }

            double obEntropy = 0, bgEntropy = 0;
            double maxEntropy = double.MinValue;
            int threshold = 0;

            for (int i = 0; i < 256; i++) {
                obEntropy = bgEntropy = 0;
                float obProb = 0, bgProb = 0;

                for (int j = 0; j < i; j++) {
                    bgProb += p[j];
                }

                for (int j = i; j < 256; j++) {
                    obProb += p[j];
                }

                for (int j = 0; j < i; j++) {
                    if (bgProb > 0 && p[j] > 0) {
                        bgEntropy -= (p[j] / bgProb) * Math.Log2(p[j] / bgProb);
                    }
                }

                for (int j = i; j < 256; j++) {
                    if (obProb > 0 && p[j] > 0) {
                        obEntropy -= (p[j] / obProb) * Math.Log2(p[j] / obProb);
                    }
                }

                if ((obEntropy + bgEntropy) > maxEntropy) {
                    maxEntropy = (obEntropy + bgEntropy);
                    threshold = i;
                }
            }

            for (int i = 0; i < pixels.Length; i += 3) {
                int brightness = (int)((pixels[i + 2] * 0.299) + (pixels[i + 1] * 0.587) + (pixels[i] * 0.114));
                int newValue = brightness >= maxEntropy ? 255 : 0;

                pixels[i + 2] = (byte)newValue;
                pixels[i + 1] = (byte)newValue;
                pixels[i] = (byte)newValue;
            }

            Marshal.Copy(pixels, 0, bmpData.Scan0, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void Reset(object sender, RoutedEventArgs e) {
            if (imageBitmap == null) return;
            Image.Source = imageMain;
            imageBitmap = BitmapImageToBitmap(imageMain);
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
    }
}