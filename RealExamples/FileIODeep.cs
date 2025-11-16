// File I/O — Very Deep
// Explains streams, using statements, async file operations, and encoding concerns.
using System;
using System.IO;
using System.Threading.Tasks;

namespace CSharpVeryDeep.RealExamples
{
    public class FileIODeep
    {
        private readonly string _path = Path.Combine(Path.GetTempPath(), "verydeep_demo.txt");

        public void RunDemo()
        {
            Console.WriteLine("-- File I/O Demo --");

            // Write sync
            File.WriteAllText(_path, "Line1\nLine2\n");
            Console.WriteLine($"Wrote to {_path}");

            // Read sync
            var content = File.ReadAllText(_path);
            Console.WriteLine("Content read (sync):\n" + content);

            // Append using stream and async
            AppendTextAsync("Appended line\n").GetAwaiter().GetResult();
            Console.WriteLine("Appended text (async) and re-reading...");

            var newContent = File.ReadAllText(_path);
            Console.WriteLine(newContent);
        }

        private async Task AppendTextAsync(string text)
        {
            using (var sw = new StreamWriter(_path, append: true))
            {
                await sw.WriteLineAsync(text);
                await sw.FlushAsync();
            }
        }
    }
}
