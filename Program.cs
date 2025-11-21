using System;
using System.Diagnostics;

class Program
{
    static bool IsPrime(int n)
    {
        if (n <= 1) 
            return false;
        if (n % 2 == 0) 
            return n == 2;

        int limit = (int)Math.Sqrt(n);

        for (int i = 3; i <= limit; i += 2)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }

    static long Measure(int n)
    {
        Stopwatch sw = Stopwatch.StartNew();
        bool result = IsPrime(n);
        sw.Stop();
        return sw.ElapsedMilliseconds;
    }

    static void Main()
    {
        int[] values = { 100000, 1000000, 10000000 };

        Console.WriteLine("     Производительность");
        Console.WriteLine("   n\t\tВремя (ms)");


        foreach (int n in values)
        {
            long time = Measure(n);
            Console.WriteLine($"{n}\t\t{time}");
        }

        int max = 2147483647;
        Console.WriteLine("\nПроверка числа 2147483647 (int.MaxValue):");

        long tOptimized = Measure(max);
        Console.WriteLine($"Число простое: {IsPrime(max)}");
        Console.WriteLine($"Время: {tOptimized} мс");

        Console.WriteLine("\nРабота завершена.");
    }
}
