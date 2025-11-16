// Collections — Very Deep
// Discusses arrays, List<T>, Dictionary<K,V>, HashSet, Queue, Stack, and when to use each.
using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpVeryDeep.Basics
{
    public class CollectionsDeep
    {
        public void RunCollectionsDemo()
        {
            Console.WriteLine("--- Collections (Deep) ---\n");

            // Array: fixed size, fast indexing
            int[] arr = new int[] {1,2,3};

            // List<T>: dynamic array, commonly used
            var list = new List<string> { "A", "B", "C" };
            list.Add("D");
            Console.WriteLine($"List Count: {list.Count}");
            Console.WriteLine("List contents: " + string.Join(",", list));

            // Dictionary: key-value lookup O(1) average
            var map = new Dictionary<string, int>();
            map["apple"] = 3;
            map.TryGetValue("banana", out int bananaCount);
            Console.WriteLine($"apple count: {map["apple"]}, banana: {bananaCount}");

            // HashSet: unique items, membership O(1)
            var set = new HashSet<int> {1,2,3};
            set.Add(2); // ignored, already present

            // Queue & Stack
            var q = new Queue<string>();
            q.Enqueue("first");
            q.Enqueue("second");
            Console.WriteLine($"Queue Dequeue: {q.Dequeue()}"); // FIFO

            var s = new Stack<string>();
            s.Push("bottom");
            s.Push("top");
            Console.WriteLine($"Stack Pop: {s.Pop()}"); // LIFO

            // LINQ usage for collections (deferred execution)
            var evens = arr.Where(x => x % 2 == 0).ToList();
            Console.WriteLine("Evens: " + string.Join(",", evens));

            Console.WriteLine();
            Console.WriteLine("When to use each:");
            Console.WriteLine(" - Use List<T> for general ordered collections");
            Console.WriteLine(" - Use Dictionary<K,V> for fast lookups by key");
            Console.WriteLine(" - Use HashSet for uniqueness and set operations");
            Console.WriteLine();
        }
    }
}
