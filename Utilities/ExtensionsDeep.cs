// Utilities & Extension Methods — Very Deep
// Explains extension methods, when to use them, and examples.
using System;
using System.Text;

namespace CSharpVeryDeep.Utilities
{
    public static class ExtensionsDeep
    {
        // Adds a Repeat method to string
        public static string Repeat(this string s, int times)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < times; i++) sb.Append(s);
            return sb.ToString();
        }
    }
}
