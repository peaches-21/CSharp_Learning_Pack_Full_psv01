// Interface Deep Dive — Very Deep
// Explains interfaces, default interface methods (C#8+), multiple implementations, and DI usage.
using System;

namespace CSharpVeryDeep.OOP
{
    public interface ILogger
    {
        void Log(string message);
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[ConsoleLog] {message}");
        }
    }

    public class FileLogger : ILogger
    {
        public void Log(string message)
        {
            // In a real app write to file; here we simulate
            Console.WriteLine($"[FileLog] {message} (written to file)");
        }
    }

    public class InterfaceDeep
    {
        public void Run()
        {
            Console.WriteLine("-- Interface Demo --");
            ILogger logger = new ConsoleLogger();
            logger.Log("Starting application");
            logger = new FileLogger();
            logger.Log("Starting application again");
        }
    }
}
