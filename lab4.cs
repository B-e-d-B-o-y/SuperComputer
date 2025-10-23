using System;
using System.Text;
using System.Threading.Tasks;

namespace AsyncCallbackExample
{
    class Program
    {
        // Метод шифрования
        static string Encrypt(string input, int shift)
        {
            StringBuilder sb = new StringBuilder(input.Length);
            foreach (char c in input)
            {
                char shifted = (char)(c + shift);
                sb.Append(shifted);
            }
            return sb.ToString();
        }

        // Асинхронная версия с Task.Run
        static Task<string> EncryptAsync(string input, int shift)
        {
            return Task.Run(() => Encrypt(input, shift));
        }

        static async Task Main(string[] args)
        {
            string original = "Hello, World!";
            int shift = 3;

            Console.WriteLine($"Original string: {original}");

            // Запуск асинхронного шифрования с ожиданием результата
            string encrypted = await EncryptAsync(original, shift);

            Console.WriteLine($"Encrypted string: {encrypted}");
        }
    }
}