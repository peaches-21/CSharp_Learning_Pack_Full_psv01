// Conditions & Branching — Very Deep
// Explains boolean logic, short-circuiting, switch patterns, guard clauses, and pitfalls.
using System;

namespace CSharpVeryDeep.Basics
{
    public class ConditionsDeep
    {
        public void ShowConditions()
        {
            Console.WriteLine("--- Conditions & Branching (Deep) ---\n");

            bool isAdmin = false;
            bool isOwner = true;

            // Short-circuit behavior: && and || evaluate left-to-right
            if (isAdmin || isOwner)
            {
                Console.WriteLine("Access allowed (admin or owner)");
            }
            else
            {
                Console.WriteLine("Access denied");
            }

            int score = 85;
            // switch expression example (C# 8+ patterns)
            var grade = score switch
            {
                >= 90 => 'A',
                >= 80 => 'B',
                >= 70 => 'C',
                _ => 'F'
            };
            Console.WriteLine($"Score: {score} => Grade: {grade}\n");

            // Guard clause usage
            ProcessUser(null); // demonstrates null-check guard

            void ProcessUser(string userName)
            {
                if (string.IsNullOrWhiteSpace(userName))
                {
                    Console.WriteLine("Invalid user - guard clause exited early.");
                    return;
                }
                Console.WriteLine($"Processing user: {userName}");
            }

            Console.WriteLine("Common mistakes:");
            Console.WriteLine(" - Using == with floating point results can be unreliable");
            Console.WriteLine(" - Not handling null/empty strings (use string.IsNullOrWhiteSpace)");
            Console.WriteLine();
        }
    }
}
