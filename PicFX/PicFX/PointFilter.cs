using PicFX;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Controls;

public class PointFilter : INotifyPropertyChanged {
    private double r, g, b, brightness, grayscale;
    private bool isAddition = true, isSubtraction, isMultiplication, isDivision;

    public double R {
        get => r;
        set {
            r = value;
            OnPropertyChanged(nameof(R));
        }
    }

    public double G {
        get => g;
        set {
            g = value;
            OnPropertyChanged(nameof(G));
        }
    }

    public double B {
        get => b;
        set {
            b = value;
            OnPropertyChanged(nameof(B));
        }
    }

    public double Brightness {
        get => brightness;
        set {
            brightness = value;
            OnPropertyChanged(nameof(Brightness));
        }
    }

    public double Grayscale {
        get => grayscale;
        set {
            grayscale = value;
            OnPropertyChanged(nameof(Grayscale));
        }
    }

    public bool IsAddition {
        get => isAddition;
        set {
            isAddition = value;
            OnPropertyChanged(nameof(IsAddition));
        }
    }

    public bool IsSubtraction {
        get => isSubtraction;
        set {
            isSubtraction = value;
            OnPropertyChanged(nameof(IsSubtraction));
        }
    }

    public bool IsMultiplication {
        get => isMultiplication;
        set {
            isMultiplication = value;
            OnPropertyChanged(nameof(IsMultiplication));
        }
    }

    public bool IsDivision {
        get => isDivision;
        set {
            isDivision = value;
            OnPropertyChanged(nameof(IsDivision));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName) {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
