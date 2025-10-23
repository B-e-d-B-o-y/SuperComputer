using System;
using System.Collections.Generic;

// Объявляем пользовательский тип делегата с нужной сигнатурой
public delegate void MyDelegate(Func<int> funcParam, List<float> listParam);

class Program
{
    static void Method1(Func<int> f, List<float> list)
    {
        Console.WriteLine("Method1 called");
        int val = f();
        Console.WriteLine($"Func returned: {val}");
        Console.WriteLine("List contents:");
        foreach (var item in list)
        {
            Console.WriteLine(item);
        }
    }

    static void Method2(Func<int> f, List<float> list)
    {
        Console.WriteLine("Method2 called");
        int val = f();
        Console.WriteLine($"Func returned squared: {val * val}");
        Console.WriteLine("List sum:");
        float sum = 0;
        foreach (var item in list)
            sum += item;
        Console.WriteLine(sum);
    }

    static int ReturnNumber()
    {
        return 5;
    }

    static void Main()
    {
        MyDelegate del = null;

        // Подписываем методы на делегат
        del += Method1;
        del += Method2;

        // Создаём Func и список
        Func<int> func = ReturnNumber;
        List<float> floats = new List<float> { 1.1f, 2.2f, 3.3f };

        // Вызываем все методы через делегат
        del(func, floats);
    }
}