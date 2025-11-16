// Classes & Objects — Very Deep
// Explains class anatomy, constructors, properties, methods, immutability vs mutability.
using System;

namespace CSharpVeryDeep.OOP
{
    public class PersonDeep
    {
        // Private backing field example
        private int _age;

        // Public property with validation
        public int Age
        {
            get => _age;
            set
            {
                if (value < 0) throw new ArgumentException("Age cannot be negative");
                _age = value;
            }
        }

        // Auto-property
        public string Name { get; private set; }

        // Constructor
        public PersonDeep(string name, int age)
        {
            Name = name;
            Age = age;
        }

        // Method
        public void Introduce()
        {
            Console.WriteLine($"Hello, I am {Name} and I am {Age} years old.");
        }
    }
}
