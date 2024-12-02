using System.ComponentModel;

public class Data : INotifyPropertyChanged
{
    private int? _r, _g, _b, _tolerance;

    public int? R
    {
        get => _r;
        set
        {
            if (_r == value) return;
            _r = value;
            OnPropertyChanged(nameof(R));
        }
    }

    public int? G
    {
        get => _g;
        set
        {
            if (_g == value) return;
            _g = value;
            OnPropertyChanged(nameof(G));
        }
    }

    public int? B
    {
        get => _b;
        set
        {
            if (_b == value) return;
            _b = value;
            OnPropertyChanged(nameof(B));
        }
    }
    
    public int? Tolerance
    {
        get => _tolerance;
        set
        {
            if (_tolerance == value) return;
            _tolerance = value;
            OnPropertyChanged(nameof(Tolerance));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}