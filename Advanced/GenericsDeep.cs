// Generics — Very Deep
// Explains generic constraints, variance, benefits (type-safety, reuse), and examples.
using System;

namespace CSharpVeryDeep.Advanced
{
    public class GenericsDeep
    {
        public void Run()
        {
            Console.WriteLine("-- Generics Demo --");

            var box = new Box<string>("hello");
            Console.WriteLine($"Box contains: {box.Value}");

            var repo = new Repository<PersonDto>();
            repo.Add(new PersonDto { Name = "P" });
            Console.WriteLine($"Repo count: {repo.Count}");

            Console.WriteLine();
        }
    }

    public class Box<T>
    {
        public T Value { get; set; }
        public Box(T val) { Value = val; }
    }

    public class Repository<T> where T : class, new()
    {
        private System.Collections.Generic.List<T> _items = new System.Collections.Generic.List<T>();
        public void Add(T item) => _items.Add(item);
        public int Count => _items.Count;
    }

    public class PersonDto
    {
        public string Name { get; set; }
    }
}
