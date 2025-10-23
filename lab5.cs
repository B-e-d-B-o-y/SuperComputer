using System;
using System.Threading;

namespace ThreadMatrixExample
{
    // Объявление делегата для метода преобразования матрицы
    delegate void MatrixTransformDelegate(int[,] matrix, int threadId);

    class Program
    {
        static void Main(string[] args)
        {
            int matrixSize = 5; // Размер квадратной матрицы
            int threadCount = 3; // Количество потоков
            Thread[] threads = new Thread[threadCount];

            // Создаем несколько различных матриц и запускаем их обработку в отдельных потоках
            for (int i = 0; i < threadCount; i++)
            {
                int[,] matrix = GenerateRandomMatrix(matrixSize);
                int threadId = i + 1;

                MatrixTransformDelegate transformDelegate = new MatrixTransformDelegate(MatrixTransform);

                // Создаем поток с запуском метода через делегат BeginInvoke
                threads[i] = new Thread(() =>
                {
                    Console.WriteLine($"Thread {threadId} started.");
                    transformDelegate(matrix, threadId);
                    Console.WriteLine($"Thread {threadId} finished.");
                });

                threads[i].Start();
            }

            // Ожидаем завершения всех потоков
            foreach (var thread in threads)
            {
                thread.Join();
            }

            Console.WriteLine("All threads completed.");
            Console.ReadLine();
        }

        // Метод для создания случайной матрицы
        static int[,] GenerateRandomMatrix(int size)
        {
            Random rnd = new Random();
            int[,] matrix = new int[size, size];
            for (int row = 0; row < size; row++)
                for (int col = 0; col < size; col++)
                    matrix[row, col] = rnd.Next(1, 20);
            return matrix;
        }

        // Метод преобразования матрицы: элементы кратные 3 заменяем на квадрат элемента
        static void MatrixTransform(int[,] matrix, int threadId)
        {
            int size = matrix.GetLength(0);

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    int value = matrix[row, col];
                    if (value % 3 == 0)
                    {
                        matrix[row, col] = value * value;
                    }
                }
            }

            // Выводим в консоль результат трансформации для просмотра (это можно адаптировать)
            Console.WriteLine($"Thread {threadId} transformed matrix:");
            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    Console.Write(matrix[row, col] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}
