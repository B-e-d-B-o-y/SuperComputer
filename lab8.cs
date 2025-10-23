using System;
using System.Threading.Tasks;

namespace ScalarProductExample
{
    class Program
    {
        static void Main(string[] args)
        {
            int vectorSize = 10; // Размер векторов

            // Создаем и запускаем задачу для вычисления скалярного произведения
            Task<int> scalarProductTask = Task.Run(() => ComputeScalarProduct(vectorSize));

            // Ждем выполнения задачи и получаем результат
            int result = scalarProductTask.Result;

            Console.WriteLine($"Скалярное произведение двух случайных векторов длины {vectorSize}: {result}");
            Console.ReadKey();
        }

        // Метод создания двух случайных векторов и вычисления их скалярного произведения
        static int ComputeScalarProduct(int size)
        {
            Random rand = new Random();

            int[] vectorA = new int[size];
            int[] vectorB = new int[size];

            // Заполняем векторы случайными числами
            for (int i = 0; i < size; i++)
            {
                vectorA[i] = rand.Next(0, 10); // Числа от 0 до 9
                vectorB[i] = rand.Next(0, 10);
            }

            int scalarProduct = 0;

            // Вычисляем скалярное произведение
            for (int i = 0; i < size; i++)
            {
                scalarProduct += vectorA[i] * vectorB[i];
            }

            return scalarProduct;
        }
    }
}
