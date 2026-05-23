using System;

namespace BasicCalculator
{
    class Program
    {
        static void Main(string[] join)
        {
            Console.WriteLine("=== C# Basic Calculator ===");

            // 1. Get the first number
            Console.Write("Enter the first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            // 2. Get the operator
            Console.Write("Enter an operator (+, -, *, /, %): ");
            char op = Convert.ToChar(Console.ReadLine());

            // 3. Get the second number
            Console.Write("Enter the second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double result = 0;
            bool validOperation = true;

            // 4. Perform the calculation based on the operator
            switch (op)
            {
                case '+':
                    result = num1 + num2;
                    break;
                case '-':
                    result = num1 - num2;
                    break;
                case '*':
                    result = num1 * num2;
                    break;
                case '/':
                    // Check for division by zero
                    if (num2 != 0)
                    {
                        result = num1 / num2;
                    }
                    else
                    {
                        Console.WriteLine("\nError: Division by zero is not allowed.");
                        validOperation = false;
                    }
                    break;
                case '%':
                    // Check for modulus by zero
                    if (num2 != 0)
                    {
                        result = num1 % num2;
                    }
                    else
                    {
                        Console.WriteLine("\nError: Modulus by zero is not allowed.");
                        validOperation = false;
                    }
                    break;
                default:
                    Console.WriteLine("\nError: Invalid operator entered.");
                    validOperation = false;
                    break;
            }

            // 5. Display the result
            if (validOperation)
            {
                Console.WriteLine($"\nResult: {num1} {op} {num2} = {result}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
