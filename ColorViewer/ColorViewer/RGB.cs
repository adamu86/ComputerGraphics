using System.ComponentModel;

namespace ColorViewer
{
    public class RGB : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private int r, g, b;

        public int R
        {
            get { return r; }
            set
            {
                if (r != value)
                {
                    r = value;
                    OnPropertyChanged(nameof(R));
                }
            }
        }

        public int G
        {
            get { return g; }
            set
            {
                if (g != value)
                {
                    g = value;
                    OnPropertyChanged(nameof(G));
                }
            }
        }

        public int B
        {
            get { return b; }
            set
            {
                if (b != value)
                {
                    b = value;
                    OnPropertyChanged(nameof(B));
                }
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

            double rN = r / 255.0;
            double gN = g / 255.0;
            double bN = b / 255.0;

            double k = Math.Min(1 - rN, Math.Min(1 - gN, 1 - bN));
            double c = (1 - rN - k) / (1 - k) * 100;
            double m = (1 - gN - k) / (1 - k) * 100;
            double y = (1 - bN - k) / (1 - k) * 100;
            k *= 100;

            if (k == 100)
            {
                c = 0; m = 0; y = 0;
            }

            RGBtoCMYK.Instance.DisplayColor(c, m, y, k);
        }
    }
}
