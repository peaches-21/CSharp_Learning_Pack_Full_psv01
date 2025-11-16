// Variables & Data Types — Very Deep
// This file explains value vs reference types, stack vs heap, boxing/unboxing,
// immutability of strings, and memory/performance considerations.
using System;

namespace CSharpVeryDeep.Basics
{
    public class VariablesDeepExample
    {
        public void DemonstrateVariables()
        {
            Console.WriteLine("--- Variables & Data Types (Deep) ---\n");

            // Value types: stored directly in the stack (example sizes are platform-dependent)
            int age = 30;                   // 32-bit signed integer
            double salary = 55000.75;       // 64-bit floating point
            bool isActive = true;           // boolean

            // Reference types: variable holds a reference to an object in the heap
            string name = "Priyanka";     // string is immutable and a reference type
            int[] scores = new int[] { 90, 85, 88 };

            Console.WriteLine("Primitive/value types:");
            Console.WriteLine($"age: {age} (value type)\n salary: {salary}\n isActive: {isActive}\n");

            Console.WriteLine("Reference types (object references):");
            Console.WriteLine($"name: {name} (string)\n scores length: {scores.Length}\n");

            // Memory behavior demonstration
            int a = 5;
            int b = a; // copy of value
            b = 10;
            Console.WriteLine($"After copying value types -> a = {a}, b = {b} (independent copies)");

            int[] arr1 = {1,2,3};
            int[] arr2 = arr1; // reference copy
            arr2[0] = 99;
            Console.WriteLine($"After copying reference types -> arr1[0] = {arr1[0]}, arr2[0] = {arr2[0]} (same object)");

            // Boxing and unboxing
            object boxed = a; // boxing: value type to object (heap allocation)
            int unboxed = (int)boxed; // unboxing: explicit cast back
            Console.WriteLine($"boxed (object) contains: {boxed}, unboxed: {unboxed}\n");

            // Best practices notes
            Console.WriteLine("Best Practices:");
            Console.WriteLine(" - Prefer value types for small, short-lived data (performance)");
            Console.WriteLine(" - Avoid excessive boxing/unboxing in hot loops");
            Console.WriteLine(" - Use immutable types (like string) carefully to avoid unexpected allocations\n");
        }
    }
}
