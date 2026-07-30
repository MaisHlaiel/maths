using System;

class Program
{
    static void Main(string[] args)
    {
        MathOperations math = new MathOperations();

        math.PerformOperation(5, 10);

        math.PerformOperation(secondNumber: 20, firstNumber: 7);
    }
}