using System.ComponentModel;

public class Data : INotifyPropertyChanged
{
    private int? newX, newY;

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