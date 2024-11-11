using System.ComponentModel;

public class Data : INotifyPropertyChanged
{
    private int? degree, newX, newY, selectedX, selectedY;

    public int? Degree
    {
        get => degree;
        set
        {
            if (degree != value)
            {
                degree = value;
                OnPropertyChanged(nameof(Degree));
            }
        }
    }

    public int? NewX
    {
        get => newX;
        set
        {
            if (newX != value)
            {
                newX = value;
                OnPropertyChanged(nameof(NewX));
            }
        }
    }

    public int? NewY
    {
        get => newY;
        set
        {
            if (newY != value)
            {
                newY = value;
                OnPropertyChanged(nameof(NewY));
            }
        }
    }

    public int? SelectedX {
        get => selectedX;
        set {
            if (selectedX != value) {
                selectedX = value;
                OnPropertyChanged(nameof(SelectedX));
            }
        }
    }

    public int? SelectedY {
        get => selectedY;
        set {
            if (selectedY != value) {
                selectedY = value;
                OnPropertyChanged(nameof(SelectedY));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}