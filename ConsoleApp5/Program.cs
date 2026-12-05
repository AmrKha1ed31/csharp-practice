using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine());

        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            Console.WriteLine($"The square of {i} is {i * i}");
            sum += i*i;
        }

        Console.WriteLine($"Hello {name}, the sum of squares from 1 to {n} is {sum}");
    }
}
