using System;
using System.IO;
using System.Net.Mime;
using System.Runtime.InteropServices;
using ABCSharp;
using ABCSharp.Tokens;

namespace Driver
{
    internal class Program
    {
        private const byte v1 = 1;
        private const byte v2 = 2;

        public static void Main(string[] args)
        {
            var V = v2;
            var wd = "";
            var song = "test.abc";

            var path = Path.Combine(wd, song);

            using (var file = File.Open(path, FileMode.Open, FileAccess.Read))
            {
                using (var reader = new StreamReader(file))
                {
                    Console.Out.WriteLine("Reading...");
                    var abc = reader.ReadToEnd();
                    if (V == v1)
                    {
                        Console.Out.WriteLine("Parsing...");
                        var parser = TuneParser.FromABC(abc);
                    }
                    else if (V == v2)
                    {
                        Console.Out.WriteLine("Lexing...");
                        var tokens = ABCLexer.Tokenize(abc);
                        var prints = tokens.ToString(includeIgnored:false);
                        var print = string.Join("\n", prints);
                        Console.Out.WriteLine("Tokens...");
                        Console.Out.WriteLine(print);
                        Console.Out.WriteLine();
                    }

                    Console.Out.WriteLine("Done");
                    Console.Out.WriteLine("Press Any Key To Continue...");
                    Console.In.ReadLine();
                }
            }
        }
    }
}