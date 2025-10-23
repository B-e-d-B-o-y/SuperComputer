using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Func<string, char, bool> containsChar = (str, ch) => str.Contains(ch);
        string inputString = "hello world";
        char searchChar = 'o';

        Task<bool> task = Task.Run(() => containsChar(inputString, searchChar));
        int timeoutMs = 2000; // Тайм-аут 2 секунды

        Task timeoutTask = Task.Delay(timeoutMs);

        while (!task.IsCompleted && !timeoutTask.IsCompleted)
        {
            Console.WriteLine("Метод выполняется...");
            await Task.Delay(200); // Асинхронная пауза для мониторинга
        }

        if (task.IsCompleted)
        {
            Console.WriteLine($"Символ '{searchChar}' " + (await task ? "найден" : "не найден") + " в строке.");
        }
        else
        {
            Console.WriteLine("Время выполнения задачи истекло (тайм-аут).");
        }
    }
}
