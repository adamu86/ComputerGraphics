using System.Windows;
using System.Windows.Controls;

namespace MorphologicalOperators {
    public partial class StructureElementHMWindow : Window {
        private Data d;

        public StructureElementHMWindow(Data d) {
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
            int newSize = d.StructureElementMatrixHM.GetLength(0) - 2;

            if (newSize == 1) return;

            int[,] newMatrix = new int[newSize, newSize];

            for (int i = 0; i < newSize; i++) {
                for (int j = 0; j < newSize; j++) {
                    newMatrix[i, j] = 0;
                }
            }

            d.StructureElementMatrixHM = newMatrix;
            UpdateMatrix();
        }

        private void ExpandMatrixButton_Click(object sender, RoutedEventArgs e) {
            int newSize = d.StructureElementMatrixHM.GetLength(0) + 2;
            int[,] newMatrix = new int[newSize, newSize];

            for(int i = 0; i < newSize; i++) {
                for(int j = 0; j < newSize; j++) {
                    newMatrix[i, j] = 0;
                }
            }

            d.StructureElementMatrixHM = newMatrix;
            UpdateMatrix();
        }

        private void UpdateMatrix() {
            Matrix.RowDefinitions.Clear();
            Matrix.ColumnDefinitions.Clear();
            Matrix.Children.Clear();

            int size = d.StructureElementMatrixHM.GetLength(0);

            for (int i = 0; i < size; i++) {
                Matrix.RowDefinitions.Add(new RowDefinition());
                Matrix.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
            }

            for (int row = 0; row < size; row++) {
                for (int col = 0; col < size; col++) {
                    ComboBox comboBox = new() {
                        SelectedIndex = d.StructureElementMatrixHM[row, col] + 1,
                        Tag = $"{row} {col}"
                    };

                    comboBox.Items.Add(-1);
                    comboBox.Items.Add(0);
                    comboBox.Items.Add(1);

                    Grid.SetRow(comboBox, row);
                    Grid.SetColumn(comboBox, col);

                    Matrix.Children.Add(comboBox);
                }
            }
        }

        private void SaveMatrix() {
            foreach (var element in Matrix.Children) {
                if (element is ComboBox comboBox) {
                    int row = int.Parse(comboBox.Tag.ToString().Split(' ')[0]);
                    int col = int.Parse(comboBox.Tag.ToString().Split(' ')[1]);

                    d.StructureElementMatrixHM[row, col] = (int)comboBox.SelectedItem;
                }
            }
        }
    }
}
