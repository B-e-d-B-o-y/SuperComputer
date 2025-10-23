using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        // Лямбда-выражение: принимает строку и символ, возвращает bool
        Func<string, char, bool> containsChar = (str, ch) => str.Contains(ch);

        string inputString = "hello world";
        char searchChar = 'o';

        // Запускаем асинхронный вызов
        Task<bool> task = Task.Run(() => containsChar(inputString, searchChar));

        // Мониторинг выполнения задачи
        while (!task.IsCompleted)
        {
            Console.WriteLine("Метод выполняется...");
            Thread.Sleep(200); // Пауза для эмуляции мониторинга
        }

        // Вывод результата
        Console.WriteLine($"Символ '{searchChar}' " + (await task ? "найден" : "не найден") + " в строке.");
    }
}