using System;

namespace Week4Recursion
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // Exercise 1 is optional because this method deliberately has no base case.
            // Run with: dotnet run -- --unsafe-count
            // Stop debugging as soon as you have observed the repeated calls.
            if (args.Length > 0 && args[0] == "--unsafe-count")
            {
                CountUnsafe(5);
                return;
            }

            Console.WriteLine("WEEK 4 - SIMPLE RECURSION");

            Console.WriteLine("\nExercise 2 and 3 - CountDown and the call stack");
            CountDown(3);

            Console.WriteLine("\nExercise 4 - Range");
            Console.Write("Range(5, 10): ");
            Range(5, 10);
            Console.WriteLine();
            Console.Write("Range(7, 7): ");
            Range(7, 7);
            Console.WriteLine();
            Console.Write("Range(1, 3): ");
            Range(1, 3);
            Console.WriteLine();

            Console.WriteLine("\nExercise 5 - GetNumberString");
            Console.WriteLine("GetNumberString(4): " + GetNumberString(4));

            Console.WriteLine("\nExercise 6 - Multiply using addition");
            Console.WriteLine("Multiply(3, 4): " + Multiply(3, 4) + " (expected 12)");
            Console.WriteLine("Multiply(8, 1): " + Multiply(8, 1) + " (expected 8)");

            Console.WriteLine("\nExercise 7 - Power");
            Console.WriteLine("Power(2, 3): " + Power(2, 3) + " (expected 8)");
            Console.WriteLine("Power(5, 0): " + Power(5, 0) + " (expected 1)");

            Console.WriteLine("\nExercise 8 - Permutations");
            int[] values = { 1, 2, 3 };
            DisplayPermutations(values);

            Console.WriteLine("\nExercise 9 - Staircase ways");
            Console.WriteLine("CountStaircaseWays(5): " + CountStaircaseWays(5) + " (expected 13)");
        }

        // Exercise 1: deliberately unsafe recursive method with no stopping condition.
        // Only run it for the short debugger demonstration described in the worksheet.
        private static void CountUnsafe(int n)
        {
            Console.WriteLine($"n = {n}");
            CountUnsafe(n - 1);
        }

        // Exercise 2: the base case stops the recursion when n reaches zero.
        // Exercise 3: the Returning message is printed while calls unwind.
        private static void CountDown(int n)
        {
            if (n < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "n must be zero or greater.");
            }

            if (n == 0)
            {
                Console.WriteLine("n = 0");
                return;
            }

            Console.WriteLine($"n = {n}");
            CountDown(n - 1);
            Console.WriteLine($"Returning: n = {n}");
        }

        // Exercise 4: display every number from start to stop, inclusive.
        // This first version assumes start is not greater than stop.
        private static void Range(int start, int stop)
        {
            if (start > stop)
            {
                throw new ArgumentException("This version of Range requires start <= stop.");
            }

            if (start == stop)
            {
                Console.Write(start);
            }
            else
            {
                Console.Write(start + ", ");
                Range(start + 1, stop);
            }
        }

        // Exercise 5: each call adds its current n to the string returned by the smaller call.
        private static string GetNumberString(int n)
        {
            if (n < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "n must be zero or greater.");
            }

            if (n == 0)
            {
                return "0";
            }

            return n + " " + GetNumberString(n - 1);
        }

        // Exercise 6: multiply x by a positive y using repeated addition.
        // The worksheet's base case is y == 1.
        private static int Multiply(int x, int y)
        {
            if (y < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(y), "y must be at least 1.");
            }

            if (y == 1)
            {
                return x;
            }

            return x + Multiply(x, y - 1);
        }

        // Exercise 7: a power of zero is one; each recursive call reduces the exponent.
        private static int Power(int x, int y)
        {
            if (y < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(y), "y must be non-negative.");
            }

            if (y == 0)
            {
                return 1;
            }

            return x * Power(x, y - 1);
        }

        // Exercise 8: recursively fix one position, then permute the remaining positions.
        private static void DisplayPermutations(int[] numbers)
        {
            if (numbers == null)
            {
                throw new ArgumentNullException(nameof(numbers));
            }

            Permute(numbers, 0);
        }

        private static void Permute(int[] numbers, int position)
        {
            if (position >= numbers.Length - 1)
            {
                Console.WriteLine(string.Join(", ", numbers));
                return;
            }

            for (int i = position; i < numbers.Length; i++)
            {
                Swap(numbers, position, i);
                Permute(numbers, position + 1);
                Swap(numbers, position, i); // Restore the array for the next choice.
            }
        }

        private static void Swap(int[] numbers, int first, int second)
        {
            int temporary = numbers[first];
            numbers[first] = numbers[second];
            numbers[second] = temporary;
        }

        // Exercise 9: take one, two or three steps, then count the remaining possibilities.
        private static int CountStaircaseWays(int n)
        {
            if (n < 0)
            {
                return 0;
            }

            if (n == 0)
            {
                return 1;
            }

            return CountStaircaseWays(n - 1)
                 + CountStaircaseWays(n - 2)
                 + CountStaircaseWays(n - 3);
        }
    }
}
