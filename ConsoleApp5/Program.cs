using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Enter the size of array: ");
        int size = int.Parse(Console.ReadLine());
 if (size <1)
 {
            Console.WriteLine("the zise sholud be bigger than 0");
 }
     else {  
         
         int[] array = new int[size];
        double sum = 0;
        for (int i = 0; i < size; i++)
        {
            Console.WriteLine($"Enter element number {i + 1}:");
            int number = int.Parse(Console.ReadLine());

            array[i] = number;
            sum += number;
        }

        for (int i = size - 1; i >= 0; i--)
        {
            Console.WriteLine(array[i]);
        }
       Console.WriteLine($"Average: {CalculateAverage(sum, size)}");

    }
    }
    static double CalculateAverage(double sum, int size)
    {
      return sum/size;
    }
}
