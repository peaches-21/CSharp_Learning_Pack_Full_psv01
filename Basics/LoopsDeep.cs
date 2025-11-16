// Loops — Very Deep
// Explains for, foreach, while, do-while loop behavior, iterator semantics, and performance tips.
using System;
using System.Collections.Generic;

namespace CSharpVeryDeep.Basics
{
    public class LoopsDeep
    {
        public void DemonstrateLoops()
        {
            Console.WriteLine("--- Loops (Deep) ---\n");

            // for loop: index-based, good for arrays and when index is needed
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"for loop i = {i}");
            }

            Console.WriteLine();

            // foreach loop: works with IEnumerable, safer for collections
            var list = new List<string> { "apple", "banana", "cherry" };
            foreach (var item in list)
            {
                Console.WriteLine($"foreach item = {item}");
            }

            Console.WriteLine();

            // while and do-while
            int counter = 0;
            while (counter < 2)
            {
                Console.WriteLine($"while counter = {counter}");
                counter++;
            }

            Console.WriteLine();

            // Iterator and deferred execution note (IEnumerable)
            Console.WriteLine("Deferred execution example (LINQ style):");
            IEnumerable<int> Generate()
            {
                Console.WriteLine("Generator started");
                yield return 1;
                Console.WriteLine("After 1");
                yield return 2;
                Console.WriteLine("After 2");
            }

            foreach (var n in Generate())
            {
                Console.WriteLine($"Received {n}");
            }

            Console.WriteLine();
            Console.WriteLine("Performance tips:");
            Console.WriteLine(" - Use for loop for arrays to avoid enumerator overhead");
            Console.WriteLine(" - Avoid modifying collection during foreach (use for or collect to list)");
            Console.WriteLine();
        }
    }
}
