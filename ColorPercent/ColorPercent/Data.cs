using System.ComponentModel;

public class Data : INotifyPropertyChanged
{
    private double? _hmin = 60, _hmax = 180, _s = 0, _l = 0, _t = 0;

    private bool[,] structureElementMatrix = new bool[3, 3] {
        { true, true, true }, { true, true, true }, { true, true, true }
    };

    public bool[,] StructureElementMatrix {
        get => structureElementMatrix;
        set {
            structureElementMatrix = value;
            OnPropertyChanged(nameof(StructureElementMatrix));
            OnPropertyChanged(nameof(MatrixSize));
        }
    }

    public double? Hmin {
        get => _hmin;
        set {
            if (_hmin != value) {
                _hmin = value;
                OnPropertyChanged(nameof(Hmin));
            }
        }
    }

    public double? Hmax {
        get => _hmax;
        set {
            if (_hmax != value) {
                _hmax = value;
                OnPropertyChanged(nameof(Hmax));
            }
        }
    }

    public double? S {
        get => _s;
        set {
            if (_s != value) {
                _s = value;
                OnPropertyChanged(nameof(S));
            }
        }
    }

    public double? L {
        get => _l;
        set {
            if (_l != value) {
                _l = value;
                OnPropertyChanged(nameof(L));
            }
        }
    }

    public double? T {
        get => _t;
        set {
            if (_t != value) {
                _t = value;
                OnPropertyChanged(nameof(T));
            }
        }
    }

    public string? MatrixSize {
        get => structureElementMatrix?.GetLength(0) + " x " + structureElementMatrix?.GetLength(0);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}