using Microsoft.Win32;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace MorphologicalOperators {
    public partial class MainWindow : Window {
        private readonly OpenFileDialog dialog = new();
        private BitmapImage? imageMain;
        private Bitmap? imageBitmap;
        private Data d;

        public MainWindow() {
            InitializeComponent();
            d = new Data();
            DataContext = d;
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
            if (imageBitmap == null || !d.Size.HasValue || d.StructureElementMatrix == null) return;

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

            for (int i = 0; i < height; i++) {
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
            if (imageBitmap == null || !d.Size.HasValue || d.StructureElementMatrix == null) return;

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

        private void HitButton_Click(object? s, RoutedEventArgs? e) {
            if (imageBitmap == null || !d.Size.HasValue || d.StructureElementMatrix == null) return;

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
                    bool hitMatch = true;
                    for (int ky = -size; ky <= size; ky++) {
                        int ik = Math.Max(0, Math.Min(height, i + ky));
                        for (int kx = -size; kx <= size; kx++) {
                            int jl = Math.Max(0, Math.Min(width, j + (kx * 3)));

                            int idx = (bmpData.Stride * ik) + jl;

                            if (d.StructureElementMatrix[ky + size, kx + size]) {
                                if (pixels[idx] < 128 || pixels[idx + 1] < 128 || pixels[idx + 2] < 128) {
                                    hitMatch = false;
                                    break;
                                }
                            }
                        }
                        if (!hitMatch) break;
                    }

                    int index = bmpData.Stride * i + j;

                    result[index] = result[index + 1] = result[index + 2] = hitMatch ? (byte)255 : pixels[index];
                }
            }
            Marshal.Copy(result, 0, memAddress, byteCount);
            imageBitmap.UnlockBits(bmpData);
            Image.Source = BitmapToBitmapImage(imageBitmap);
        }

        private void MissButton_Click(object? s, RoutedEventArgs? e) {
            if (imageBitmap == null || !d.Size.HasValue || d.StructureElementMatrix == null) return;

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
                    bool missMatch = true;
                    for (int ky = -size; ky <= size; ky++) {
                        int ik = Math.Max(0, Math.Min(height, i + ky));
                        for (int kx = -size; kx <= size; kx++) {
                            int jl = Math.Max(0, Math.Min(width, j + (kx * 3)));

                            int idx = (bmpData.Stride * ik) + jl;

                            if (d.StructureElementMatrix[ky + size, kx + size]) {
                                if (pixels[idx] >= 128 || pixels[idx + 1] >= 128 || pixels[idx + 2] >= 128) {
                                    missMatch = false;
                                    break;
                                }
                            }
                        }
                        if (!missMatch) break;
                    }

                    int index = bmpData.Stride * i + j;

                    result[index] = result[index + 1] = result[index + 2] = missMatch ? (byte)255 : pixels[index];
                }
            }
            Marshal.Copy(result, 0, memAddress, byteCount);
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

        private void ResetImageButton_Click(object sender, RoutedEventArgs e) {
            if (imageMain == null || imageBitmap == null) return;

            Image.Source = imageMain;
            imageBitmap = BitmapImageToBitmap(imageMain);
        }

        private void StructureElementButton_Click(object sender, RoutedEventArgs e) {
            StructureElementWindow sew = new(d);
            sew.Show();
        }
    }
}