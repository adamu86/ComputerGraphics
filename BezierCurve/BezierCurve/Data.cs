using System.ComponentModel;

public class Data : INotifyPropertyChanged
{
    private int? degree = 10, newX, newY;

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

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}