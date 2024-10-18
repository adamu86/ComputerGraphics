using System.ComponentModel;

namespace ColorViewer
{
    public class CMYK : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private double c, m, y, k;

        public double C
        {
            get { return c; }
            set
            {
                if (c != value)
                {
                    c = Math.Round(value, 3);
                    OnPropertyChanged(nameof(C));
                }
            }
        }

        public double M
        {
            get { return m; }
            set
            {
                if (m != value)
                {
                    m = Math.Round(value, 3);
                    OnPropertyChanged(nameof(M));
                }
            }
        }

        public double Y
        {
            get { return y; }
            set
            {
                if (y != value)
                {
                    y = Math.Round(value, 3);
                    OnPropertyChanged(nameof(Y));
                }
            }
        }

        public double K
        {
            get { return k; }
            set
            {
                if (k != value)
                {
                    k = Math.Round(value, 3);
                    OnPropertyChanged(nameof(K));
                }
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

            CMYKtoRGB.Instance.DisplayColor(c, m, y, k);
        }
    }
}
