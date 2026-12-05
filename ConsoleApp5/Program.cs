using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        int firstNumber = int.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        int secondNumber = int.Parse(Console.ReadLine());


       Console.Write("Enter operation (+, -, *, /): ");
        string operation = Console.ReadLine();
        try
        {
            int result = calculateOpration(firstNumber, secondNumber, operation);
            Console.WriteLine($"The result of {firstNumber} {operation} {secondNumber} is {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

    }
   static int calculateOpration(int firstNumber, int secondNumber, string operation)
    {
        switch (operation)
        {
            case "+":
                return firstNumber + secondNumber;
            case "-":
                return firstNumber - secondNumber;
            case "*":
                return firstNumber * secondNumber;
            case "/":
                if (secondNumber != 0)
                    return firstNumber / secondNumber;
                else
                    throw new DivideByZeroException("Cannot divide by zero.");
            default:
                throw new InvalidOperationException("Invalid operation.");
        }
    }
}
