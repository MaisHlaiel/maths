using System;

// Create a class named MathOperations
class MathOperations
{
// This method accepts two integer parameters.
// It performs a math operation on the first integer
// and displays the second integer.
public void PerformOperation(int firstNumber, int secondNumber)
{
// Multiply the first number by 2
int result = firstNumber * 2;

// Display the result of the math operation
Console.WriteLine("Result of the math operation: " + result);

// Display the second integer
Console.WriteLine("Second number: " + secondNumber);
}
}