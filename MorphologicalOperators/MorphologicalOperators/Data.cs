using System.ComponentModel;

public class Data : INotifyPropertyChanged {
    private bool[,] structureElementMatrix = new bool[3,3] { 
        { true, true, true }, { true, true, true }, { true, true, true }
    };
    private int[,] structureElementMatrixHM = new int[3, 3] {
        { 0, 0, 0 }, { 0, 1, 0 }, { 0, 0, 0 }
    };


    public bool[,]? StructureElementMatrix {
        get => structureElementMatrix;
        set {
            if (structureElementMatrix == value) return;
            structureElementMatrix = value;
            OnPropertyChanged(nameof(StructureElementMatrix));
            OnPropertyChanged(nameof(MatrixSize));
        }
    }

    public int[,]? StructureElementMatrixHM {
        get => structureElementMatrixHM;
        set {
            if (structureElementMatrixHM == value) return;
            structureElementMatrixHM = value;
            OnPropertyChanged(nameof(StructureElementMatrixHM));
            OnPropertyChanged(nameof(MatrixSize));
        }
    }

    public string? MatrixSize {
        get => structureElementMatrix?.GetLength(0) + " x " + structureElementMatrix?.GetLength(0);
    }

    public string? MatrixSizeHM {
        get => structureElementMatrixHM?.GetLength(0) + " x " + structureElementMatrixHM?.GetLength(0);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName) {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}