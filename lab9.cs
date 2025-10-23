using System;
using System.Threading.Tasks;

namespace ContinuationTasksExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int rows = rnd.Next(3, 10); // Случайный размер строк 3..9
            int cols = rnd.Next(3, 10); // Случайный размер столбцов

            // Начальная задача генерации матрицы
            Task<int[,]> generateMatrixTask = Task.Run(() => GenerateMatrix(rows, cols));

            // Задача продолжения для суммы четных элементов, кратных 4
            Task<int> sumEvenDiv4Task = generateMatrixTask.ContinueWith(task =>
            {
                return SumEvenDivisibleBy4(task.Result);
            });

            // Задача продолжения для поиска максимума среди элементов, кратных 3
            Task<int> maxDiv3Task = generateMatrixTask.ContinueWith(task =>
            {
                return MaxDivisibleBy3(task.Result);
            });

            // Задача продолжения для поиска минимального элемента
            Task<int> minElementTask = generateMatrixTask.ContinueWith(task =>
            {
                return MinElement(task.Result);
            });

            // Ожидаем завершения всех задач продолжения
            Task.WaitAll(sumEvenDiv4Task, maxDiv3Task, minElementTask);

            // Вывод результатов
            Console.WriteLine($"Размер матрицы: {rows}x{cols}");
            Console.WriteLine($"Сумма четных элементов, делящихся на 4: {sumEvenDiv4Task.Result}");
            Console.WriteLine($"Максимум среди элементов, делящихся на 3: {maxDiv3Task.Result}");
            Console.WriteLine($"Минимальный элемент матрицы: {minElementTask.Result}");
        }

        // Метод генерации матрицы случайных чисел 1..99
        static int[,] GenerateMatrix(int rows, int cols)
        {
            Random rnd = new Random();
            int[,] matrix = new int[rows, cols];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    matrix[r, c] = rnd.Next(1, 100);
            return matrix;
        }

        static int SumEvenDivisibleBy4(int[,] matrix)
        {
            int sum = 0;
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (matrix[r, c] % 2 == 0 && matrix[r, c] % 4 == 0)
                        sum += matrix[r, c];
            return sum;
        }

        static int MaxDivisibleBy3(int[,] matrix)
        {
            int max = int.MinValue;
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            bool found = false;
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (matrix[r, c] % 3 == 0)
                    {
                        if (!found || matrix[r, c] > max)
                        {
                            max = matrix[r, c];
                            found = true;
                        }
                    }
            return found ? max : int.MinValue;
        }

        static int MinElement(int[,] matrix)
        {
            int min = int.MaxValue;
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (matrix[r, c] < min)
                        min = matrix[r, c];
            return min;
        }
    }
}
