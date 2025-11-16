// Async/Await — Very Deep
// Explains Task, Task<T>, ConfigureAwait, synchronization context, deadlocks, and best practices.
using System;
using System.Threading.Tasks;

namespace CSharpVeryDeep.Advanced
{
    public class AsyncAwaitDeep
    {
        public async Task RunAsync()
        {
            Console.WriteLine("-- Async/Await Demo --");

            // Simulate asynchronous work returning a value
            var resultTask = GetNumberAsync();
            Console.WriteLine("Doing other work while waiting...");
            int result = await resultTask;
            Console.WriteLine($"Async result: {result}");
        }

        private async Task<int> GetNumberAsync()
        {
            await Task.Delay(500); // emulate I/O
            return 42;
        }
    }
}
