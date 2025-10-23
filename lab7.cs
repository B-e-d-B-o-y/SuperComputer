using System;
using System.Collections.Generic;
using System.Threading;

namespace ThreadPoolExample
{
    // 1. Класс-элемент с строкой и символом
    public class StringItem
    {
        public string Text { get; set; }
        public char CharacterToFind { get; set; }

        public StringItem(string text, char character)
        {
            Text = text;
            CharacterToFind = character;
        }
    }

    // 2. Класс менеджера для обработки коллекции с использованием пула потоков
    public class StringCollectionProcessor
    {
        private List<StringItem> items;
        private int delayMilliseconds;

        public StringCollectionProcessor(List<StringItem> items, int delayMilliseconds)
        {
            this.items = items;
            this.delayMilliseconds = delayMilliseconds;
        }

        // Метод, запускающий обработку всех элементов
        public void ProcessAll()
        {
            foreach (var item in items)
            {
                // Используем ThreadPool для асинхронной обработки
                ThreadPool.QueueUserWorkItem(ProcessItem, item);
            }
        }

        // Метод, выполняемый в пуле потоков для обработки одного элемента
        private void ProcessItem(object state)
        {
            StringItem item = (StringItem)state;

            // Искусственная задержка
            Thread.Sleep(delayMilliseconds);

            bool contains = item.Text.Contains(item.CharacterToFind);

            Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId}: " +
                              $"String '{item.Text}' " +
                              $"{(contains ? "contains" : "does not contain")} '{item.CharacterToFind}' " +
                              $"(Delay: {delayMilliseconds} ms)");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var items = new List<StringItem>
            {
                new StringItem("hello", 'e'),
                new StringItem("world", 'a'),
                new StringItem("thread", 't'),
                new StringItem("pool", 'p'),
                new StringItem("example", 'z')
            };

            // Варьируем задержку для наблюдения за поведением
            int[] delays = { 100, 500, 1000 };

            foreach (int delay in delays)
            {
                Console.WriteLine($"\nProcessing with delay {delay} ms:");
                StringCollectionProcessor processor = new StringCollectionProcessor(items, delay);
                processor.ProcessAll();

                // Нужно подождать, чтобы все задачи завершились, иначе Main завершится
                // Используем простую задержку, чтобы упростить демонстрацию
                Thread.Sleep(delay * items.Count + 500);
            }

            Console.WriteLine("Processing complete. Press any key to exit.");
            Console.ReadKey();
        }
    }
}
