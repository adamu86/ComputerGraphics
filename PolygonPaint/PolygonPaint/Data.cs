using System.ComponentModel;

public class Data : INotifyPropertyChanged
{
    private int? newX, newY, moveX, moveY;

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

    public int? MoveX
    {
        get => moveX;
        set
        {
            if (moveX != value)
            {
                moveX = value;
                OnPropertyChanged(nameof(MoveX));
            }
        }
    }

    public int? MoveY
    {
        get => moveY;
        set
        {
            if (moveY != value)
            {
                moveY = value;
                OnPropertyChanged(nameof(MoveY));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}