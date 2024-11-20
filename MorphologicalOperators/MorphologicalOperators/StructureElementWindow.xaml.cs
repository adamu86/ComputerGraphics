using System.Windows;
using System.Windows.Controls;

namespace MorphologicalOperators {
    public partial class StructureElementWindow : Window {
        private Data d;

        public StructureElementWindow(Data d) {
            InitializeComponent();
            this.d = d;
            DataContext = d;

            UpdateMatrix();
        }

        private void SaveMatrixButton_Click(object sender, RoutedEventArgs e) {
            SaveMatrix();
            this.Close();
        }

        private void ShrinkMatrixButton_Click(object sender, RoutedEventArgs e) {
            int newSize = d.StructureElementMatrix.GetLength(0) - 2;

            if (newSize == 1) return;

            bool[,] newMatrix = new bool[newSize, newSize];

            for (int i = 0; i < newSize; i++) {
                for (int j = 0; j < newSize; j++) {
                    newMatrix[i, j] = false;
                }
            }

            d.StructureElementMatrix = newMatrix;
            UpdateMatrix();
        }

        private void ExpandMatrixButton_Click(object sender, RoutedEventArgs e) {
            int newSize = d.StructureElementMatrix.GetLength(0) + 2;
            bool[,] newMatrix = new bool[newSize, newSize];

            for(int i = 0; i < newSize; i++) {
                for(int j = 0; j < newSize; j++) {
                    newMatrix[i, j] = false;
                }
            }

            d.StructureElementMatrix = newMatrix;
            UpdateMatrix();
        }

        private void UpdateMatrix() {
            Matrix.RowDefinitions.Clear();
            Matrix.ColumnDefinitions.Clear();
            Matrix.Children.Clear();

            int size = d.StructureElementMatrix.GetLength(0);

            for (int i = 0; i < size; i++) {
                Matrix.RowDefinitions.Add(new RowDefinition());
                Matrix.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
            }

            for (int row = 0; row < size; row++) {
                for (int col = 0; col < size; col++) {
                    CheckBox checkBox = new() { 
                        IsChecked = d.StructureElementMatrix[row, col],
                        Tag = $"{row} {col}"
                    };

                    Grid.SetRow(checkBox, row);
                    Grid.SetColumn(checkBox, col);

                    Matrix.Children.Add(checkBox);
                }
            }
        }

        private void SaveMatrix() {
            foreach (var element in Matrix.Children) {
                if (element is CheckBox checkBox) {
                    int row = int.Parse(checkBox.Tag.ToString().Split(' ')[0]);
                    int col = int.Parse(checkBox.Tag.ToString().Split(' ')[1]);

                    d.StructureElementMatrix[row, col] = checkBox.IsChecked ?? false;
                }
            }
        }
    }
}
