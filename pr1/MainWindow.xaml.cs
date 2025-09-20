using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace pr1
{
    public partial class MainWindow : Window
    {
        private double[,] originalMatrix;

        public MainWindow()
        {
            InitializeComponent();
        }

        private double[,] CreateRandomMatrix(int rows, int cols)
        {
            double[,] matrix = new double[rows, cols];
            Random random = new Random();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Math.Round(random.NextDouble() * 100 - 50, 2);
                }
            }
            return matrix;
        }

        private double[,] RemoveMatrixColumn(double[,] matrix, int columnIndex)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (cols <= 1)
            {
                MessageBox.Show("Нельзя удалить столбец из матрицы с одним столбцом", "Ошибка");
                return null;
            }

            
            double[,] resultMatrix = new double[rows, cols - 1];

            for (int i = 0; i < rows; i++)
            {
                int newColIndex = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (j != columnIndex)
                    {
                        resultMatrix[i, newColIndex] = matrix[i, j];
                        newColIndex++;
                    }
                }
            }

            return resultMatrix;
        }

        private void DisplayMatrixInDataGrid(double[,] matrix, DataGrid dataGrid)
        {
            if (matrix == null)
            {
                dataGrid.ItemsSource = null;
                return;
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            DataTable table = new DataTable();

            for (int j = 0; j < cols; j++)
            {
                table.Columns.Add($"Столбец {j}", typeof(string));
            }

            for (int i = 0; i < rows; i++)
            {
                DataRow row = table.NewRow();
                for (int j = 0; j < cols; j++)
                {
                    row[j] = matrix[i, j].ToString("F2");
                }
                table.Rows.Add(row);
            }
            dataGrid.ItemsSource = table.DefaultView;
        }

        private void btnCreateMatrix_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int rows = int.Parse(tbrows.Text);
                int cols = int.Parse(tbcolumn.Text);

                if (rows <= 0 || cols <= 0)
                {
                    MessageBox.Show("Количество строк и столбцов должно быть больше 0", "Ошибка");
                    return;
                }

                originalMatrix = CreateRandomMatrix(rows, cols);
                DisplayMatrixInDataGrid(originalMatrix, dataGridOriginal);

            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректные целые числа для строк и столбцов", "Ошибка");
            }
        }

        private void btnDeleteColumn_Click(object sender, RoutedEventArgs e)
        {
            if (originalMatrix == null)
            {
                MessageBox.Show("Сначала создайте матрицу", "Ошибка");
                return;
            }

            try
            {
                int k = int.Parse(tbremove.Text);
                int cols = originalMatrix.GetLength(1);

                if (k < 0 || k >= cols)
                {
                    MessageBox.Show($"Введите номер столбца от 0 до {cols - 1}", "Ошибка");
                    return;
                }

                double[,] resultMatrix = RemoveMatrixColumn(originalMatrix, k);

                if (resultMatrix != null)
                {
                    DisplayMatrixInDataGrid(resultMatrix, dataGridResult);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректный номер столбца", "Ошибка");
            }
        }
    }
}