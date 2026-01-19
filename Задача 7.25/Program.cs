
using System;
class Program
{
    static void Main()
    {
        /*Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());
        Console.Write("Введите s: ");
        double s = double.Parse(Console.ReadLine());*/

        double h = 1;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"a {i}: ");
            h += double.Parse(Console.ReadLine());
        }

        double e = h / 10;
        Console.WriteLine($"{e:F2}");
    }
}