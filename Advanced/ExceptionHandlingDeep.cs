// Exception Handling — Very Deep
// Explains exception types, custom exceptions, when to catch, rethrowing, and preserving stack trace.
using System;

namespace CSharpVeryDeep.Advanced
{
    public class ExceptionHandlingDeep
    {
        public void Run()
        {
            Console.WriteLine("-- Exception Handling Demo --");

            try
            {
                DangerousOperation();
            }
            catch (CustomAppException ex)
            {
                Console.WriteLine($"Handled CustomAppException: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General exception: {ex.Message}");
                throw; // preserve stack trace
            }
        }

        private void DangerousOperation()
        {
            throw new CustomAppException("Something went wrong in operation");
        }
    }

    public class CustomAppException : Exception
    {
        public CustomAppException(string message) : base(message) { }
    }
}
