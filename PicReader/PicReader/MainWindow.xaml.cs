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
        private OpenFileDialog openDialog = new();
        private SaveFileDialog saveDialog = new();
        private BitmapImage imageFromBitmap;
        private double zoom = 1.0;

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

                if (Path.GetExtension(openDialog.FileName).ToLower() == ".ppm")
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

                    string format = param[0]; // P3 lub P6
                    int width = Int32.Parse(param[1].Split(' ')[0]);
                    int height = Int32.Parse(param[1].Split(' ')[1]);
                    int maxColor = Int32.Parse(param[2]);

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
                else if (Path.GetExtension(openDialog.FileName).ToLower() == ".jpg" ||
                        Path.GetExtension(openDialog.FileName).ToLower() == ".jpeg" ||
                        Path.GetExtension(openDialog.FileName).ToLower() == ".png")
                {
                    try
                    {

                        imageFromBitmap = new BitmapImage(new Uri(openDialog.FileName));
                        Image.Source = imageFromBitmap;
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show("Nieobsługiwany lub uszkodzony plik");
                    }
                }
                else
                {
                    MessageBox.Show("Nieobsługiwany format pliku");
                }


            } 
            else
            {
                MessageBox.Show("Nie wybrano pliku");
            }
        }

        private void MouseMove(object sender, MouseEventArgs e)
        {
            Point point = e.GetPosition(Image);
            int pointX = (int)(point.X * imageFromBitmap.PixelWidth / Image.Source.Width);
            int pointY = (int)(point.Y * imageFromBitmap.PixelHeight/Image.Source.Height);

            Bitmap imageToBitmap = BitmapImageToBitmap(imageFromBitmap);

            Color color = imageToBitmap.GetPixel(pointX, pointY);

            R.Content = color.R;
            G.Content = color.G;
            B.Content = color.B;

            X.Content = pointX;
            Y.Content = pointY;
        }

        private void MouseDown(object sender, MouseEventArgs e)
        {
            Clipboard.SetText("rgb(" + R.Content + ", " + G.Content + ", " + B.Content + ")");
        }

        private void SaveFile(object sender, EventArgs e)
        {
            if (imageFromBitmap == null)
            {
                MessageBox.Show("Nie wybrano obrazka");
                return;
            }

            saveDialog.Title = "Zapisz obraz jako";
            saveDialog.FileName = "obraz";
            saveDialog.Filter = "JPEG (*.jpeg)|*.jpeg";

            bool? result = saveDialog.ShowDialog();

            if (result == true)
            {
                JpegBitmapEncoder jpeg = new JpegBitmapEncoder();
                jpeg.QualityLevel = Convert.ToInt32(Slider.Value);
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

        private void OnMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta > 0)
            {
                zoom += 0.1;
            }
            else
            {
                if (zoom > 0.2)
                {
                    zoom -= 0.1;
                }
            }

            Image.LayoutTransform = new ScaleTransform(zoom, zoom);
            e.Handled = true;
        }

        private void LoadPPMP6(string filename, Bitmap bitmap, int maxColor)
        {
            FileStream stream = new(filename, FileMode.Open, FileAccess.Read);
            StreamReader reader = new(stream);
            List<Color> colors = [];

            int pictureInfoIndex = 0;
            int startFrom = 0;

            string line;
            while((line = reader.ReadLine()) != null && pictureInfoIndex < 3)
            {
                if (!line.StartsWith('#') && pictureInfoIndex < 3)
                {
                    startFrom += line.Length;
                    ++pictureInfoIndex;
                }

                if (line.StartsWith('#')) startFrom += line.Length;
                startFrom += 1;
            }

            byte[] bytes = File.ReadAllBytes(filename);

            for (int i = startFrom; i < bytes.Length; i += 3)
            {
                int r = (int)bytes[i];
                int g = (int)bytes[i + 1];
                int b = (int)bytes[i + 2];

                r = (r < maxColor ? r : maxColor);
                g = (g < maxColor ? g : maxColor);
                b = (b < maxColor ? b : maxColor);

                colors.Add(Color.FromArgb(r, g, b));
            }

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
                    int r = Int32.Parse(colorsValues[j]);
                    int g = Int32.Parse(colorsValues[j + 1]);
                    int b = Int32.Parse(colorsValues[j + 2]);

                    r = (r < maxColor ? r : maxColor);
                    g = (g < maxColor ? g : maxColor);
                    b = (b < maxColor ? b : maxColor);

                    colors.Add(Color.FromArgb(r, g, b));
                }
            }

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
            using MemoryStream outStream = new MemoryStream();
            BitmapEncoder enc = new BmpBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bitmapImage));
            enc.Save(outStream);
            Bitmap bmp = new(outStream);

            return new Bitmap(bmp);
        }
    }
}