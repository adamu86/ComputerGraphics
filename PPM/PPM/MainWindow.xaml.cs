using System.IO;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Media;
using System.Windows.Shapes;
using Color = System.Drawing.Color;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace PPM
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        [DllImport("Kernel32")]
        public static extern void AllocConsole();

        [DllImport("Kernel32", SetLastError = true)]
        public static extern void FreeConsole();
        public MainWindow()
        {
            InitializeComponent();
            AllocConsole();
        }
        private void OpenFile(object sender, EventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.FileName = "Document";
            dialog.Filter = "PPM P3 or P6 (.ppm)|*.ppm";

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                List<string> param = [];

                int picInfoIdx = 0;
                foreach (string line in File.ReadAllLines(dialog.FileName))
                {
                    if (!line.StartsWith('#') && picInfoIdx < 3) {
                        param.Add(line);
                        ++picInfoIdx;

                        if (picInfoIdx == 3) break;
                    }
                }

                string format = param[0]; // P3 lub P6
                int width = Int32.Parse(param[1].Split(' ')[0]);
                int height = Int32.Parse(param[1].Split(' ')[1]);
                int maxColor = Int32.Parse(param[2]);

                if (format == "P3")
                {
                    LoadPPMP3(dialog.FileName, width, height);
                }
                else if (format == "P6")
                {
                    LoadPPMP6(dialog.FileName, width, height);
                }
                else
                {

                }
            }
        }









        private void LoadPPMP6(string filename, int width, int height)
        {
            List<Color> colors = [];
            byte[] bytes = File.ReadAllBytes(filename);

            int pictureInfoIndex = 0;
            int startFrom = 0;
            foreach (string line in File.ReadAllLines(filename))
            {
                if (!line.StartsWith('#') && pictureInfoIndex < 3)
                {
                    startFrom += line.Length;
                    ++pictureInfoIndex;
                }

                if (line.StartsWith('#'))
                {
                    startFrom += line.Length;
                }

                startFrom += 1;

                if (pictureInfoIndex == 3) break;
            }

            int pixelDataIndex = startFrom;

            for (int i = pixelDataIndex; i < bytes.Length; i += 3)
            {
                if (i + 2 < bytes.Length)
                {
                    byte r = bytes[i];
                    byte g = bytes[i + 1];
                    byte b = bytes[i + 2];

                    colors.Add(Color.FromArgb(r, g, b));
                }
            }

            Bitmap bitmap = new(width, height);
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

            Image.Source = BitmapToImageSource(bitmap);
        }


        private void LoadPPMP3(string filename, int width, int height)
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

            Bitmap bitmap = new(width, height);
            for (int idx = 0, x = 0; x < bitmap.Height; x++)
            {
                for (int y = 0; y < bitmap.Width; y++)
                {
                    bitmap.SetPixel(y, x, colors[idx++]);
                }
            }

            Image.Source = BitmapToImageSource(bitmap);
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