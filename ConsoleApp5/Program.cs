using System;
using System.Diagnostics.CodeAnalysis;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Enter the size of array: ");
        int size = int.Parse(Console.ReadLine());

        int[] a = new int[size];
        double sum = 0;
        for (int i = 0; i < size; i++)
        {
            Console.WriteLine($"Enter element number {i + 1}:");
            int number = int.Parse(Console.ReadLine());

            a[i] = number;
            sum += number;
        }

        for (int i = size - 1; i >= 0; i--)
        {
            Console.WriteLine(a[i]);
        }
        double average = sum / size;
        Console.WriteLine($"Average: {average}");
    }
}