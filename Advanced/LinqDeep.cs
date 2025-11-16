// LINQ — Very Deep
// Explains query vs method syntax, deferred execution, expression trees, IQueryable vs IEnumerable.
using System;
using System.Linq;
using System.Collections.Generic;

namespace CSharpVeryDeep.Advanced
{
    public class LinqDeep
    {
        public void Run()
        {
            Console.WriteLine("-- LINQ Demo --");

            var numbers = Enumerable.Range(1, 10);
            // deferred execution: query not evaluated until iterated
            var query = numbers.Where(n => n % 2 == 0).Select(n => n * n);

            Console.WriteLine("Query defined, now enumerating:");
            foreach (var x in query)
            {
                Console.WriteLine(x);
            }

            // Method vs query syntax
            var q2 = from n in numbers
                     where n % 2 == 1
                     select n * 10;
            Console.WriteLine("Query syntax results: " + string.Join(",", q2));
        }
    }
}
