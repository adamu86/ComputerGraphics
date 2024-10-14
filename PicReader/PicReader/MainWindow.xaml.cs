using System.IO;
using System.Drawing;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using Microsoft.Win32;
using System.Drawing.Imaging;
using System.Windows.Controls;
using System.Windows.Input;
using Color = System.Drawing.Color;
using Point = System.Windows.Point;

namespace PicReader
{
    public partial class MainWindow : Window
    {
        private readonly OpenFileDialog openDialog = new();
        private readonly SaveFileDialog saveDialog = new();
        private BitmapImage imageFromBitmap;
        private double zoom = 1.0;
        private bool isDragging = false;
        private Point initialMousePosition;

        public MainWindow()
        {
            InitializeComponent();
            this.WindowState = WindowState.Maximized;
            Slider.Value = 100;
            Slider.Minimum = 1;
        }

        private void OpenFile(object sender, EventArgs e)
        {
            openDialog.Title = "Otwórz plik";
            openDialog.FileName = "Dokument";
            openDialog.Filter = "Wszystkie pliki (*.*)|*.*";

            bool? result = openDialog.ShowDialog();

            if (result == true)
            {

                if (Path.GetExtension(openDialog.FileName).ToLower().Equals(".ppm"))
                {
                    List<string> param = [];

                    int picInfoIdx = 0;
                    foreach (string line in File.ReadAllLines(openDialog.FileName))
                    {
                        if (!line.StartsWith('#') && picInfoIdx < 3)
                        {
                            param.Add(line);
                            ++picInfoIdx;

                            if (picInfoIdx == 3) break;
                        }
                    }

                    string format;
                    int width, height, maxColor;

                    try
                    {
                        format = param[0].Split(' ')[0];
                        width = Int32.Parse(param[1].Split(' ')[0]);
                        height = Int32.Parse(param[1].Split(' ')[1]);

                        if (param[2].Split(' ').Length > 1)
                        {
                            MessageBox.Show("Uszkodzony plik");
                            return;
                        } 
                        else
                        {
                            maxColor = Int32.Parse(param[2].Split(' ')[0]);
                        }
                    } 
                    catch (Exception)
                    {
                        MessageBox.Show("Uszkodzony plik");
                        return;
                    }

                    Bitmap bitmap = new(width, height);

                    if (format == "P3")
                    {
                        LoadPPMP3(openDialog.FileName, bitmap, maxColor);
                    }
                    else if (format == "P6")
                    {
                        LoadPPMP6(openDialog.FileName, bitmap, maxColor);
                    }
                }
                else if (Path.GetExtension(openDialog.FileName).ToLower().Equals(".jpg")||
                        Path.GetExtension(openDialog.FileName).ToLower().Equals(".jpeg"))              
                {
                    try
                    {
                        imageFromBitmap = new BitmapImage(new Uri(openDialog.FileName));
                        Image.Source = imageFromBitmap;
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Nieobsługiwany lub uszkodzony plik");
                    }
                }
                else
                {
                    MessageBox.Show("Nieobsługiwany format pliku");
                    return;
                }

                if (imageFromBitmap != null && imageFromBitmap.PixelWidth > 0)
                {
                    zoom = (this.Width - 400) / imageFromBitmap.Width;

                    Image.LayoutTransform = new ScaleTransform(zoom, zoom);
                }
            } 
            else
            {
                MessageBox.Show("Nie wybrano pliku");
            }
        }

        private void MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                var delta = e.GetPosition(Image) - initialMousePosition;

                if ((Image.ActualWidth * zoom) > 400)
                {
                    var position = Image.Margin;
                    position.Left += delta.X;
                    position.Top += delta.Y;
                    Image.Margin = position;
                }
            } 
            else
            {
                Point point = e.GetPosition(Image);
                int pointX = (int)(point.X * imageFromBitmap.PixelWidth / Image.Source.Width);
                int pointY = (int)(point.Y * imageFromBitmap.PixelHeight / Image.Source.Height);

                Bitmap imageToBitmap = BitmapImageToBitmap(imageFromBitmap);

                Color color = imageToBitmap.GetPixel(pointX, pointY);

                R.Content = color.R;
                G.Content = color.G;
                B.Content = color.B;

                X.Content = pointX;
                Y.Content = pointY;
            }
        }

        private void MouseDown(object sender, MouseEventArgs e)
        {
            Clipboard.SetText("rgb(" + R.Content + ", " + G.Content + ", " + B.Content + ")");

            if (e.LeftButton == MouseButtonState.Pressed)
            {
                isDragging = true;
                initialMousePosition = e.GetPosition(Image);
                Image.CaptureMouse();
            }
        }

        private void MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
            Image.ReleaseMouseCapture();
        }

        private void SaveFile(object sender, EventArgs e)
        {
            if (imageFromBitmap == null)
            {
                MessageBox.Show("Nie wybrano obrazka");
                return;
            }

            saveDialog.Title = "Zapisz obraz jako";
            saveDialog.FileName = "";
            saveDialog.Filter = "JPEG (*.jpeg)|*.jpeg";

            bool? result = saveDialog.ShowDialog();

            if (result == true)
            {
                JpegBitmapEncoder jpeg = new()
                {
                    QualityLevel = Convert.ToInt32(Slider.Value)
                };

                jpeg.Frames.Add(BitmapFrame.Create(imageFromBitmap));
                using (Stream stm = File.Create(saveDialog.FileName))
                {
                    jpeg.Save(stm);
                }

                Image.Source = null;
                imageFromBitmap = null;

                MessageBox.Show("Zapisano obraz");
            }
            else
            {
                MessageBox.Show("Nie zapisano pliku");
            }
        }

        private void MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta > 0)
            {
                zoom += 100 / imageFromBitmap.Width;
            }
            else
            {
                if (zoom > 100 / imageFromBitmap.Width)
                {
                    zoom -= 100 / imageFromBitmap.Width;
                }
            }

            Image.LayoutTransform = new ScaleTransform(zoom, zoom);
            e.Handled = true;
        }

        private void LoadPPMP6(string filename, Bitmap bitmap, int maxColor)
        {
            using FileStream stream = new(filename, FileMode.Open, FileAccess.Read);
            using StreamReader reader = new(stream);

            List<Color> colors = [];

            int pictureInfoIndex = 0;
            int startFrom = 0;

            string line;
            while ((line = reader.ReadLine()) != null && pictureInfoIndex < 3)
            {
                if (!line.StartsWith('#') && pictureInfoIndex < 3)
                {
                    startFrom += line.Length;
                    ++pictureInfoIndex;
                }

                if (line.StartsWith('#')) startFrom += line.Length;
                startFrom += 1;
            }

            stream.Seek(startFrom, SeekOrigin.Begin);

            byte[] bytes = new byte[bitmap.Width * bitmap.Height * 3];

            stream.Read(bytes, 0, bytes.Length);

            for (int i = 0; i < bytes.Length; i += 3)
            {
                if (i+2 < bytes.Length)
                {
                    int r = (int)bytes[i];
                    int g = (int)bytes[i + 1];
                    int b = (int)bytes[i + 2];

                    byte scaledR = (byte)((r * 255) / maxColor);
                    byte scaledG = (byte)((g * 255) / maxColor);
                    byte scaledB = (byte)((b * 255) / maxColor);

                    colors.Add(Color.FromArgb(scaledR, scaledG, scaledB));
                }
            }

            if (colors.Count == 0)
            {
                MessageBox.Show("Pusty obraz");
                return;
            };

            for (int idx = 0, x = 0; x < bitmap.Height; x++)
            {
                for (int y = 0; y < bitmap.Width; y++)
                {
                    if (idx < colors.Count)
                    {
                        bitmap.SetPixel(y, x, colors[idx++]);
                    }
                }
            }

            imageFromBitmap = BitmapToBitmapImage(bitmap);
            Image.Source = imageFromBitmap;
        }

        private void LoadPPMP3(string filename, Bitmap bitmap, int maxColor)
        {
            List<string> lines = [];
            List<Color> colors = [];

            foreach (string line in File.ReadAllLines(filename))
            {
                if (!line.StartsWith('#'))
                {
                    lines.Add(line);
                }
            }

            for (int i = 3; i < lines.Count; i++)
            {
                List<string> colorsValues = lines[i].Split(new char[] { ' ', '\n' }, StringSplitOptions.RemoveEmptyEntries).ToList();

                for (int j = 0; j < colorsValues.Count; j += 3)
                {
                    if (i+2 < colorsValues.Count)
                    {
                        int r = Int32.Parse(colorsValues[j]);
                        int g = Int32.Parse(colorsValues[j + 1]);
                        int b = Int32.Parse(colorsValues[j + 2]);

                        byte scaledR = (byte)((r * 255) / maxColor);
                        byte scaledG = (byte)((g * 255) / maxColor);
                        byte scaledB = (byte)((b * 255) / maxColor);

                        colors.Add(Color.FromArgb(scaledR, scaledG, scaledB));
                    }
                }
            }

            if (colors.Count == 0)
            {
                MessageBox.Show("Pusty obraz");
                return;
            };

            for (int idx = 0, x = 0; x < bitmap.Height; x++)
            {
                for (int y = 0; y < bitmap.Width; y++)
                {
                    if (idx < colors.Count)
                    {
                        bitmap.SetPixel(y, x, colors[idx++]);
                    }
                }
            }

            imageFromBitmap = BitmapToBitmapImage(bitmap);
            Image.Source = imageFromBitmap;
        }

        private void SliderChange(object sender, EventArgs e) 
        {
            SliderValue.Content = Math.Floor(Slider.Value);
        }

        private BitmapImage BitmapToBitmapImage(Bitmap bitmap)
        {
            using MemoryStream memory = new();
            bitmap.Save(memory, ImageFormat.Bmp);
            memory.Position = 0;
            BitmapImage bmp = new();
            bmp.BeginInit();
            bmp.StreamSource = memory;
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.EndInit();

            return bmp;
        }

        private Bitmap BitmapImageToBitmap(BitmapImage bitmapImage)
        {
            using MemoryStream outStream = new();
            BitmapEncoder enc = new BmpBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bitmapImage));
            enc.Save(outStream);
            Bitmap bmp = new(outStream);

            return new Bitmap(bmp);
        }
    }
}