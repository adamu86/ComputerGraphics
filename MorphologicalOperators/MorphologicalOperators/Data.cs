using System.ComponentModel;

public class Data : INotifyPropertyChanged {
    private bool[,] structureElementMatrix = new bool[3,3] { 
        { true, true, true }, { true, true, true }, { true, true, true }
    };

    private int[,] structureElementMatrixHM = new int[3, 3] {
        { 1, 1, 1 }, 
        { 0, 1, 0 }, 
        { -1, -1, -1 }
    };

    public bool[,] StructureElementMatrix {
        get => structureElementMatrix;
        set {
            structureElementMatrix = value;
            OnPropertyChanged(nameof(StructureElementMatrix));
            OnPropertyChanged(nameof(MatrixSize));
        }
    }

    public int[,] StructureElementMatrixHM {
        get => structureElementMatrixHM;
        set {
            structureElementMatrixHM = value;
            OnPropertyChanged(nameof(StructureElementMatrixHM));
            OnPropertyChanged(nameof(MatrixSizeHM));
        }
    }

    public void RotateMatrix90DegCounterClockwise() {
        int rows = structureElementMatrixHM.GetLength(0);
        int cols = structureElementMatrixHM.GetLength(1);
        int[,] rotatedMatrix = new int[cols, rows];

        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                rotatedMatrix[cols - j - 1, i] = structureElementMatrixHM[i, j];
            }
        }

        StructureElementMatrixHM = rotatedMatrix;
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