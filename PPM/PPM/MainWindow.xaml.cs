using System.IO;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Windows;
using System.Windows.Media.Imaging;
using Color = System.Drawing.Color;
using System.Windows.Media;
using Microsoft.Win32;

namespace PPM
{
    public partial class MainWindow : Window
    {
        OpenFileDialog openDialog = new OpenFileDialog();
        SaveFileDialog saveDialog = new SaveFileDialog();
        BitmapImage imageFromBitmap;

        public MainWindow()
        {
            InitializeComponent();
            this.WindowState = WindowState.Maximized;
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
                        LoadPPMP3(openDialog.FileName, bitmap);
                    }
                    else if (format == "P6")
                    {
                        LoadPPMP6(openDialog.FileName, bitmap);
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
                MessageBox.Show("Nie wybrano pliku.");
            }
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
                jpeg.Frames.Add(BitmapFrame.Create(imageFromBitmap));
                using (Stream stm = File.Create(saveDialog.FileName))
                {
                    jpeg.Save(stm);
                }
            }
            else
            {
                MessageBox.Show("Nie zapisano pliku");
            }
        }

        private void LoadPPMP6(string filename, Bitmap bitmap)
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

            imageFromBitmap = BitmapToImageSource(bitmap);
            Image.Source = imageFromBitmap;
        }

        private void LoadPPMP3(string filename, Bitmap bitmap)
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

            imageFromBitmap = BitmapToImageSource(bitmap);
            Image.Source = imageFromBitmap;
        }

        private BitmapImage BitmapToImageSource(Bitmap bitmap)
        {
            using MemoryStream memory = new();
            bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Bmp);
            memory.Position = 0;
            BitmapImage bitmapimage = new();
            bitmapimage.BeginInit();
            bitmapimage.StreamSource = memory;
            bitmapimage.CacheOption = BitmapCacheOption.OnLoad;
            bitmapimage.EndInit();

            return bitmapimage;
        }
    }
}