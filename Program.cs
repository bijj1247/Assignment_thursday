using System;

class Program
{
    // Function demonstrating in and out
    static void CalculateSquare(in int number, out int square)
    {
        square = number * number;
    }

    //TryParse demonstration
    static void TryParseExample()
    {
        //string input = "123";
        int result;
        bool flag = int.TryParse(Console.ReadLine(), out result);
        if (flag)
        {
            Console.WriteLine("NUmber: " + result);
        }
        else
        {
            Console.WriteLine("Invalid Number");
        }
    }

    // function demonstrating params array
    static void SumNumbers(params int[] numbers)
    {
        int sum = 0;

        foreach (int n in numbers)
        {
            sum += n;
        }

        Console.WriteLine("Sum = " + sum);
    }

    static void Main()
    {
        // Calling IN + OUT function
        int num = 6;
        int square;

        CalculateSquare(in num, out square);

        Console.WriteLine("Original Number: " + num);
        Console.WriteLine("Square: " + square);

        Console.WriteLine("Try Parse REsult:");

        // Calling TryParse function
        TryParseExample();

        Console.WriteLine("Params function exampple:");

        // Calling params function
        SumNumbers(20,30,50);
        SumNumbers(1, 2, 3, 4, 5);
        SumNumbers(5,5);
    }
}