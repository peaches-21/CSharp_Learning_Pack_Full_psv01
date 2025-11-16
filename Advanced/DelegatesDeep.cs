// Delegates & Callbacks — Very Deep
// Explains multicast delegates, covariance/contravariance, Func/Action/Predicate, and use-cases.
using System;

namespace CSharpVeryDeep.Advanced
{
    public class DelegatesDeep
    {
        // Simple delegate declaration
        public delegate void Notify(string message);

        public void Run()
        {
            Console.WriteLine("-- Delegates Demo --");

            Notify n = Show;
            n += ShowUpper; // multicast delegate
            n("Hello delegates"); // invokes both

            // Func and Action usage
            Action<string> action = (msg) => Console.WriteLine($"Action: {msg}");
            Func<int,int,int> adder = (x,y) => x + y;
            Console.WriteLine($"Func adder(3,4) = {adder(3,4)}");

            // Predicate example
            Predicate<int> isEven = x => x % 2 == 0;
            Console.WriteLine($"Is 4 even? {isEven(4)}");
        }

        private void Show(string msg) => Console.WriteLine(msg);
        private void ShowUpper(string msg) => Console.WriteLine(msg.ToUpper());
    }
}
