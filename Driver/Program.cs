using System;
using System.IO;
using ABCSharp.PyabcPort;
using ABCSharp.FirstAttempt;
using ABCSharp.SecondAttempt;

namespace Driver
{
    internal class Program
    {
        private const byte v1 = 1;
        private const byte v2 = 2;
        private const byte v3 = 3;

        public static void Main(string[] args)
        {
            var V = v3;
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
                        var tokens = ManualLexer.Tokenize(abc);
                        var prints = tokens.ToString(false);
                        var print = string.Join("\n", prints);
                        Console.Out.WriteLine("Tokens...");
                        Console.Out.WriteLine(print);
                        Console.Out.WriteLine();
                    }
                    else if (V == v3)
                    {
                        Console.Out.WriteLine("Lexing...");
                        var lexer = RegexLexer.CreateDefault();
                        var tokens = lexer.Tokenize(abc);
                        Console.Out.WriteLine("Tokens...");
                        RegexLexer.WriteLine(tokens, true, "\\n");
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