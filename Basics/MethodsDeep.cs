// Methods & Parameters — Very Deep
// Explains parameter passing, ref/out, default parameters, named args, local functions, and SRP.
using System;

namespace CSharpVeryDeep.Basics
{
    public class MethodsDeep
    {
        public void RunExamples()
        {
            Console.WriteLine("--- Methods & Parameters (Deep) ---\n");

            int sum = Add(3, 5);
            Console.WriteLine($"Add(3,5) = {sum}");

            int value = 10;
            Console.WriteLine($"Before IncrementRef: {value}");
            IncrementRef(ref value);
            Console.WriteLine($"After IncrementRef: {value}");

            int outValue;
            GetCoordinates(out outValue, out int y);
            Console.WriteLine($"Out coords: x={outValue}, y={y}");

            // Local function example
            int Multiply(int x, int y) => x * y;
            Console.WriteLine($"Multiply(4,5) = {Multiply(4,5)}");

            Console.WriteLine();
            Console.WriteLine("Best practices:");
            Console.WriteLine(" - Keep methods small / SRP (Single Responsibility)");
            Console.WriteLine(" - Prefer return values over out parameters for clarity");
            Console.WriteLine();
        }

        private int Add(int x, int y) => x + y;

        private void IncrementRef(ref int x)
        {
            x += 1;
        }

        private void GetCoordinates(out int x, out int y)
        {
            x = 7;
            y = 9;
        }
    }
}
