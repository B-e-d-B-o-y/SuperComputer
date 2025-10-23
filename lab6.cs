using System;
using System.Threading;

namespace ParameterizedThreadExample
{
    // Класс для передачи параметров потоку
    class MatrixParameters
    {
        public int Rows { get; set; }
        public int Columns { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int rows = 5;    // Размер матрицы (кол-во строк)
            int columns = 5; // Размер матрицы (кол-во столбцов)

            MatrixParameters parameters = new MatrixParameters { Rows = rows, Columns = columns };

            // Создаем поток и указываем метод с параметром типа object
            Thread thread = new Thread(new ParameterizedThreadStart(GenerateRandomBitMatrix));
            thread.Start(parameters);

            thread.Join(); // Ждем завершения потока

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        // Метод для генерации и вывода матрицы случайных бит
        static void GenerateRandomBitMatrix(object obj)
        {
            // Приводим объект параметров к нужному типу
            MatrixParameters parameters = (MatrixParameters)obj;

            int rows = parameters.Rows;
            int columns = parameters.Columns;

            Random rnd = new Random();

            int[,] matrix = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    matrix[r, c] = rnd.Next(0, 2); // 0 или 1
                }
            }

            // Выводим матрицу в консоль
            Console.WriteLine("Generated Random Bit Matrix:");
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    Console.Write(matrix[r, c] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
