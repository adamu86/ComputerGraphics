using PicFX;
using System.ComponentModel;
using System.Diagnostics;

public class PointFilter : INotifyPropertyChanged {
    private double add;
    private double substract;
    private double multiply;
    private double divide;
    private double brightness;
    private double grayscale;

    public double Add {
        get => add;
        set {
            add = value;
            OnPropertyChanged(nameof(Add));
        }
    }

    public double Subtract {
        get => substract;
        set {
            substract = value;
            OnPropertyChanged(nameof(Subtract));
        }
    }

    public double Multiply {
        get => multiply;
        set {
            multiply = value;
            OnPropertyChanged(nameof(Multiply));
        }
    }

    public double Divide {
        get => divide;
        set {
            divide = value;
            OnPropertyChanged(nameof(Divide));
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

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName) {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        switch (propertyName) {
            case nameof(Add):
                MainWindow.Instance.OperateOnImage(Op.Add, add);
                break;
            case nameof(Subtract):
                MainWindow.Instance.OperateOnImage(Op.Subtract, substract);
                break;
            case nameof(Multiply):
                MainWindow.Instance.OperateOnImage(Op.Multiply, multiply);
                break;
            case nameof(Divide):
                MainWindow.Instance.OperateOnImage(Op.Divide, divide);
                break;
            case nameof(Brightness):
                MainWindow.Instance.OperateOnImage(Op.Brightness, brightness);
                break;
            case nameof(Grayscale):
                MainWindow.Instance.OperateOnImage(Op.Grayscale, grayscale);
                break;

        }
    }
}
