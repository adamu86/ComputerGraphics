using System.ComponentModel;

public class Data : INotifyPropertyChanged {
    private bool[,]? structureElementMatrix = new bool[3,3] { 
        { true, true, true }, { true, true, true }, { true, true, true }
    };
    private int? size = 3;

    public bool[,]? StructureElementMatrix {
        get => structureElementMatrix;
        set {
            if (structureElementMatrix == value) return;
            structureElementMatrix = value;
            OnPropertyChanged(nameof(StructureElementMatrix));
            OnPropertyChanged(nameof(MatrixSize));
        }
    }

    public int? Size {
        get => size;
        set {
            if (size == value) return;
            size = value;
            OnPropertyChanged(nameof(Size));
        }
    }

    public string? MatrixSize {
        get => structureElementMatrix?.GetLength(0) + " x " + structureElementMatrix?.GetLength(0);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName) {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}