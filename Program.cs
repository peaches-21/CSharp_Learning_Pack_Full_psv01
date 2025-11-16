// ===========================================================
// C# Very Deep Learning Project - Program.cs
// Entry point. Demonstrates how to run various deep-dive examples.
// ===========================================================
using System;
using System.Threading.Tasks;
using CSharpVeryDeep.Basics;
using CSharpVeryDeep.OOP;
using CSharpVeryDeep.Advanced;
using CSharpVeryDeep.RealExamples;
using CSharpVeryDeep.Utilities;

namespace CSharpVeryDeep
{
    class Program
    {
        // Main is async to allow awaiting deep async demos easily.
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== C# Very Deep Learning Project ===\n");

            // BASICS
            var vars = new VariablesDeepExample();
            vars.DemonstrateVariables();

            var cond = new ConditionsDeep();
            cond.ShowConditions();

            var loops = new LoopsDeep();
            loops.DemonstrateLoops();

            var methods = new MethodsDeep();
            methods.RunExamples();

            var coll = new CollectionsDeep();
            coll.RunCollectionsDemo();

            Console.WriteLine("\n--- OOP (Deep) ---\n");
            var person = new PersonDeep("Priyanka", 28);
            person.Introduce();

            var inheritanceDemo = new InheritanceDeep();
            inheritanceDemo.Run();

            var polyDemo = new PolymorphismDeep();
            polyDemo.Run();

            var interfaceDemo = new InterfaceDeep();
            interfaceDemo.Run();

            var encapsulationDemo = new EncapsulationDeep();
            encapsulationDemo.Run();

            Console.WriteLine("\n--- Advanced (Deep) ---\n");
            var del = new DelegatesDeep();
            del.Run();

            var ev = new EventsDeep();
            ev.Run();

            var gen = new GenericsDeep();
            gen.Run();

            var linq = new LinqDeep();
            linq.Run();

            var asyncDemo = new AsyncAwaitDeep();
            await asyncDemo.RunAsync();

            var exDemo = new ExceptionHandlingDeep();
            exDemo.Run();

            Console.WriteLine("\n--- Real Examples ---\n");
            var fileIo = new FileIODeep();
            fileIo.RunDemo();

            var httpDemo = new HttpClientDeep();
            await httpDemo.RunDemoAsync();

            Console.WriteLine("\nProject utilities demo:");
            Console.WriteLine(ExtensionsDeep.Repeat("Hi ", 3));

            Console.WriteLine("\n=== End of demos ===");
        }
    }
}
