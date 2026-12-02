using System;

namespace Week2Lab;

public static class RpnCalculator
{
    public static int Evaluate(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            throw new ArgumentException("Enter an RPN expression", nameof(expression));
        }

        IntStack values = new IntStack();
        string[] tokens = expression.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string token in tokens)
        {
            if (int.TryParse(token, out int number))
            {
                values.Push(number);
            }
            else if (token == "<>")
            {
                values.Exchange();
            }
            else if (token == "+" || token == "-" || token == "*" || token == "/")
            {
                if (values.Count() < 2)
                {
                    throw new InvalidOperationException("An operator needs two values on the stack");
                }

                int right = values.Pop();
                int left = values.Pop();
                int result;

                switch (token)
                {
                    case "+":
                        result = left + right;
                        break;
                    case "-":
                        result = left - right;
                        break;
                    case "*":
                        result = left * right;
                        break;
                    default:
                        if (right == 0)
                        {
                            throw new DivideByZeroException("Cannot divide by zero");
                        }
                        result = left / right;
                        break;
                }

                values.Push(result);
            }
            else
            {
                throw new FormatException("Unknown token: " + token);
            }
        }

        if (values.Count() != 1)
        {
            throw new InvalidOperationException("The expression must leave exactly one value on the stack");
        }

        return values.Pop();
    }

    public static void Run()
    {
        Console.WriteLine();
        Console.WriteLine("RPN Calculator");
        Console.WriteLine("Enter numbers and operators separated by spaces.");
        Console.WriteLine("Operators: +  -  *  /  <> (exchange top two values)");
        Console.WriteLine("Example: 5 3 - 2 *   gives 4");
        Console.WriteLine("Type q to return to the main menu.");

        while (true)
        {
            Console.Write("RPN> ");
            string expression = Console.ReadLine();

            if (expression == null || expression.Trim().ToLower() == "q")
            {
                return;
            }

            try
            {
                Console.WriteLine("Result: " + Evaluate(expression));
            }
            catch (Exception error)
            {
                Console.WriteLine("Error: " + error.Message);
            }
        }
    }
}
