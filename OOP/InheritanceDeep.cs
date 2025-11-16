// Inheritance — Very Deep
// Shows base classes, virtual methods, sealed classes, and the Liskov Substitution Principle (LSP).
using System;

namespace CSharpVeryDeep.OOP
{
    public class Animal
    {
        public virtual void Speak()
        {
            Console.WriteLine("Animal sound");
        }
    }

    public class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Dog barks: Woof!");
        }
    }

    public class Cat : Animal
    {
        public sealed override void Speak()
        {
            Console.WriteLine("Cat meows: Meow!");
        }
    }

    public class InheritanceDeep
    {
        public void Run()
        {
            Console.WriteLine("-- Inheritance Demo --");
            Animal a1 = new Dog();
            Animal a2 = new Cat();

            a1.Speak(); // Dog implementation
            a2.Speak(); // Cat implementation

            Console.WriteLine("Notes: Liskov Substitution Principle -> derived types should be substitutable for base types.");
        }
    }
}
