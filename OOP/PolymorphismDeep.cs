// Polymorphism — Very Deep
// Demonstrates compile-time (overloading) vs runtime (overriding) polymorphism.
using System;

namespace CSharpVeryDeep.OOP
{
    public class MathOps
    {
        // Compile-time polymorphism (method overloading)
        public int Add(int x, int y) => x + y;
        public double Add(double x, double y) => x + y;
    }

    public class Shape
    {
        public virtual void Draw() => Console.WriteLine("Drawing shape");
    }

    public class Circle : Shape
    {
        public override void Draw() => Console.WriteLine("Drawing circle");
    }

    public class PolymorphismDeep
    {
        public void Run()
        {
            Console.WriteLine("-- Polymorphism Demo --");

            var ops = new MathOps();
            Console.WriteLine($"Add int: {ops.Add(2,3)}; Add double: {ops.Add(2.5,3.1)}");

            Shape s = new Circle();
            s.Draw(); // runtime polymorphism
        }
    }
}
