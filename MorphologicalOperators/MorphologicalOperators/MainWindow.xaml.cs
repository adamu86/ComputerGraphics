using Microsoft.Win32;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace MorphologicalOperators {
    public partial class MainWindow : Window {
        private readonly OpenFileDialog dialog = new();
        private BitmapImage? imageMain;
        private Bitmap? imageBitmap;
        private Data d;

        [DllImport("Kernel32")]
        public static extern void AllocConsole();

        [DllImport("Kernel32", SetLastError = true)]
        public static extern void FreeConsole();

        public MainWindow() {
            InitializeComponent();
            d = new Data();
            DataContext = d;

            AllocConsole();
        }

        private void LoadImageButton_Click(object sender, RoutedEventArgs e) {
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

        private void DilateButton_Click(object? s, RoutedEventArgs? e) {
            if (imageBitmap == null || d.StructureElementMatrix == null) return;

            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            IntPtr memAddress = bmpData.Scan0;
            int byteCount = bmpData.Stride * bmpData.Height;
            byte[] pixels = new byte[byteCount];
            byte[] result = new byte[byteCount];

            Marshal.Copy(memAddress, pixels, 0, byteCount); 
            int size = (d.StructureElementMatrix.GetLength(0) - 1) / 2;

            int height = imageBitmap.Height - 1;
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
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void ErodeButton_Click(object? s, RoutedEventArgs? e) {
            if (imageBitmap == null || d.StructureElementMatrix == null) return;

            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            IntPtr memAddress = bmpData.Scan0;
            int byteCount = bmpData.Stride * bmpData.Height;
            byte[] pixels = new byte[byteCount];
            byte[] result = new byte[byteCount];

            Marshal.Copy(memAddress, pixels, 0, byteCount);
            int size = (d.StructureElementMatrix.GetLength(0) - 1) / 2;

            int height = imageBitmap.Height - 1;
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
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void OpeningButton_Click(object? s, RoutedEventArgs? e) {
            ErodeButton_Click(null, null);
            DilateButton_Click(null, null);
        }

        private void ClosingButton_Click(object? s, RoutedEventArgs? e) {
            DilateButton_Click(null, null);
            ErodeButton_Click(null, null);
        }

        private void HitOrMissButton_Click(object? s, RoutedEventArgs? e) {
            if (imageBitmap == null || d.StructureElementMatrixHM == null) return;

            BinariseButton_Click(null, null);

            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            IntPtr memAddress = bmpData.Scan0;
            int byteCount = bmpData.Stride * bmpData.Height;
            byte[] pixels = new byte[byteCount];
            byte[] result = new byte[byteCount];

            Marshal.Copy(memAddress, pixels, 0, byteCount);
            int size = (d.StructureElementMatrixHM.GetLength(0) - 1) / 2;

            int height = imageBitmap.Height - 1;
            int width = bmpData.Stride - (size + 1) * 3;

            for (int i = 0; i <= height; i++) {
                for (int j = 0; j <= width; j += 3) {
                    bool match = true;
                    for (int ky = -size; ky <= size; ky++) {
                        int ik = Math.Max(0, Math.Min(height, i + ky));

                        for (int kx = -size; kx <= size; kx++) {
                            int jl = Math.Max(0, Math.Min(width, j + (kx * 3)));
                            int idx = (bmpData.Stride * ik) + jl;

                            int hitOrMiss = d.StructureElementMatrixHM[ky + size, kx + size];

                            if (hitOrMiss == 1 && (pixels[idx] != 255)) {
                                match = false;
                                break;
                            }
                            if (hitOrMiss == -1 && (pixels[idx] != 0)) {
                                match = false;
                                break;
                            }
                        }
                        if (!match) break;
                    }

                    int index = bmpData.Stride * i + j;
                    byte value = match ? (byte)255 : (byte)0;

                    result[index] = value;
                    result[index + 1] = value;
                    result[index + 2] = value;
                }
            }

            Marshal.Copy(result, 0, memAddress, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void ApplyHitOrMiss(int[,] matrix, Color color) {
            Bitmap resultBitmap = new(imageBitmap.Width, imageBitmap.Height);

            int width = imageBitmap.Width;
            int height = imageBitmap.Height;

            for (int y = 0; y < height; y++) {
                for (int x = 0; x < width; x++) {
                    bool match = true;
                    for (int ky = -1; ky <= 1; ky++) {
                        int ik = Math.Max(0, Math.Min(height - 1, y + ky));

                        for (int kx = -1; kx <= 1; kx++) {
                            int jl = Math.Max(0, Math.Min(width - 1, x + kx));

                            Color pixelColor = imageBitmap.GetPixel(jl, ik);

                            int hitOrMiss = matrix[ky + 1, kx + 1];

                            if ((hitOrMiss == 1 && pixelColor.R != 255) ||
                                (hitOrMiss == -1 && pixelColor.R != 0)) {
                                match = false;
                                break;
                            }
                        }
                        if (!match) break;
                    }

                    Color newColor = match ? color : imageBitmap.GetPixel(x, y);
                    resultBitmap.SetPixel(x, y, newColor);
                }
            }

            imageBitmap = resultBitmap;
        }


        private void ThinningButton_Click(object? s, RoutedEventArgs? e) {
            if (imageBitmap == null) return;

            int[][,] matrixes = [
                new int[,] { {  1,  1,  1 }, {  0,  1,  0 }, { -1, -1, -1 } },
                new int[,] { {  1,  0, -1 }, {  1,  1, -1 }, {  1,  0, -1 } },
                new int[,] { { -1, -1, -1 }, {  0,  1,  0 }, {  1,  1,  1 } },
                new int[,] { { -1,  0,  1 }, { -1,  1,  1 }, { -1,  0,  1 } },
                new int[,] { {  1,  1,  0 }, {  1,  1, -1 }, {  0, -1, -1 } },
                new int[,] { {  0, -1, -1 }, {  1,  1, -1 }, {  1,  1,  0 } },
                new int[,] { { -1, -1,  0 }, { -1,  1,  1 }, {  0,  1,  1 } },
                new int[,] { {  0,  1,  1 }, { -1,  1,  1 }, { -1, -1,  0 } }
            ];

            for (int i = 0; i < 8; i++) {
                ApplyHitOrMiss(d.StructureElementMatrixHM, Color.Black);
                d.RotateMatrix90DegCounterClockwise();
            }
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void ThickeningButton_Click(object? s, RoutedEventArgs? e) {
            if (imageBitmap == null) return;

            int[][,] matrixes = [
                new int[,] { {  1, 1,  0 }, { 1, -1, 0 }, {  1,  0, -1 } },
                new int[,] { {  0, 0, -1 }, { 1, -1, 0 }, {  1,  1,  1 } },
                new int[,] { { -1, 0,  1 }, { 0, -1, 1 }, {  0,  1,  1 } },
                new int[,] { {  1, 1,  1 }, { 0, -1, 1 }, {  -1, 0,  0 } },
                new int[,] { {  1, 1,  0 }, { 1, -1, 0 }, {  1,  0, -1 } },
                new int[,] { {  0, 0, -1 }, { 1, -1, 0 }, {  1,  1,  1 } },
                new int[,] { { -1, 0,  1 }, { 0, -1, 1 }, {  0,  1,  1 } },
                new int[,] { {  1, 1,  1 }, { 0, -1, 1 }, { -1,  0,  0 } },
            ];

            for (int i = 0; i < 8; i++) {
                ApplyHitOrMiss(matrixes[i], Color.White);
            }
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

        private void ResetImageButton_Click(object sender, RoutedEventArgs e) {
            if (imageMain == null || imageBitmap == null) return;

            Image.Source = imageMain;
            imageBitmap = BitmapImageToBitmap(imageMain);
        }

        private void StructureElementButton_Click(object sender, RoutedEventArgs e) {
            StructureElementWindow sew = new(d);
            sew.Show();
        }

        private void StructureElementHMButton_Click(object sender, RoutedEventArgs e) {
            StructureElementHMWindow sew = new(d);
            sew.Show();
        }

        private void BinariseButton_Click(object? s, RoutedEventArgs? e) {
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
                    TbDen += h[i];
                }

                for (int j = Tk_1 + 1; j <= N; j++) {
                    TwNum += (j * h[j]);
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

        private void GrayscaleButton_Click(object? s, RoutedEventArgs? e) {
            if (imageBitmap == null) return;
            Rectangle rect = new(0, 0, imageBitmap.Width, imageBitmap.Height);
            BitmapData bmpData = imageBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            int byteCount = Math.Abs(bmpData.Stride * bmpData.Height);
            byte[] pixels = new byte[byteCount];

            int[] h = new int[256];
            int pixelCount = imageBitmap.Width * imageBitmap.Height;

            Marshal.Copy(bmpData.Scan0, pixels, 0, byteCount);
            for (int i = 0; i < pixels.Length; i += 3) {
                byte gray = (byte)((.3 * pixels[i]) + (.59 * pixels[i + 1]) + (.11 * pixels[i + 2]));
                pixels[i] = gray;
                pixels[i + 1] = gray;
                pixels[i + 2] = gray;
            }
            Marshal.Copy(pixels, 0, bmpData.Scan0, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }
    }
}