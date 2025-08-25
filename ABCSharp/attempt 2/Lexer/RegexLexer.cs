using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ABCSharp.SecondAttempt
{
    public class RegexLexer : AbstractRegexLexer<TokenCode>
    {
        public static readonly Regex Whitespace = new Regex(@"^(\s+)");
        public static readonly Regex Comment = new Regex(@"^(?<![%\\])(%[^%].*)");
        public static readonly Regex InformationField = new Regex(@"^([A-Za-z\+]):(.*)");
        public static readonly Regex Version = new Regex(@"^%abc(?:-((?:\d*\.?)*))?");
        public static readonly Regex StylesheetDirective = new Regex(@"^(?<![%\\])(%%[^%].*)");
        private const string GraceNoteRaw = @"{\/?\s*(?:(?:[A-Ga-g](\d*(?:\/\d+|\/\/|\/)?)|[<>])+\s*)+}";
        public static readonly Regex GraceNoteArea = new Regex(@"^" + GraceNoteRaw);

        private const string NoteAreaRaw =
            @"(?:(?:\^\^|\^|=|_|__)?([A-Ga-g][',]*|[ZzXx])(?:\d*(?:\/\d+|\/\/|\/)?)|[<>])+";

        public static readonly Regex NoteArea = new Regex($@"^({NoteAreaRaw})");
        private static readonly string ChordNoteRaw = $@"^(\[\s*{NoteAreaRaw}\s*\])";
        public static readonly Regex ChordNoteArea = new Regex(@"^" + ChordNoteRaw);
        private static readonly string SlurNoteRaw = $@"^(\(\s*{NoteAreaRaw}\s*\))";
        public static readonly Regex SlurNoteArea = new Regex(@"^" + SlurNoteRaw);

        public static RegexLexer CreateDefault()
        {
            var lexer = new RegexLexer();
            //This is a special comment; it must come before normal comments
            lexer.AddMatcher(TokenCode.Version, Version);

            lexer.AddMatcher(TokenCode.Whitespace, Whitespace);

            lexer.AddMatcher(TokenCode.Comment, Comment);
            lexer.AddMatcher(TokenCode.StylesheetDirective, StylesheetDirective);

            lexer.AddMatcher(TokenCode.InformationField, InformationField);

            lexer.AddMatcher(TokenCode.NoteArea, NoteArea);
            lexer.AddMatcher(TokenCode.ChordNoteArea, ChordNoteArea);
            lexer.AddMatcher(TokenCode.SlurNoteArea, SlurNoteArea);
            lexer.AddMatcher(TokenCode.GraceNoteArea, GraceNoteArea);

            return lexer;
        }

        [Obsolete]
        public static IEnumerable<string> ToString(IEnumerable<CodedToken<TokenCode>> tokens,
            bool includeIgnored = false)
        {
            if (!includeIgnored)
                tokens = tokens.Where(token => token.TokenCode != TokenCode.Ignored);
            return tokens.Select(token => token.ToString()).ToList();
        }

        public static void WriteLine(IEnumerable<CodedToken<TokenCode>> tokens, bool includeIgnored = false,
            string newLineSymbol = null)

        {
            foreach (var token in tokens)
            {
                if (token.TokenCode == TokenCode.Ignored && !includeIgnored)
                    continue;
                if (token.TokenCode == TokenCode.NewLine && newLineSymbol != null)
                {
                    var subToken =
                        new CodedToken<TokenCode>(newLineSymbol, token.TokenCode, token.LinePos, token.CharPos);
                    Console.Out.WriteLine(subToken);
                }
                else
                    Console.Out.WriteLine(token);
            }
        }

        public static IEnumerable<string> SplitLines(string str)
        {
            using (var reader = new StringReader(str))
                while (reader.Peek() != -1)
                    yield return reader.ReadLine();
        }

        public IEnumerable<CodedToken<TokenCode>> Tokenize(string abc)
        {
            var lineIndex = 0;
            foreach (var line in SplitLines(abc))
            {
                foreach (var token in TokenizeLine(line, lineIndex))
                {
                    yield return token;
                }

                lineIndex++;
            }
        }

        public IEnumerable<CodedToken<TokenCode>> TokenizeLine(string line, int lineIndex)
        {
            var charIndex = 0;
            while (line.Length > 0)
            {
                yield return Tokenize(ref line, lineIndex, ref charIndex);
            }

            yield return new CodedToken<TokenCode>(Environment.NewLine, TokenCode.NewLine, lineIndex, charIndex);
        }

        public CodedToken<TokenCode> Tokenize(ref string line, int lineIndex, ref int charIndex)
        {
            if (TryTokenize(ref line, lineIndex, ref charIndex, out var token)) return token;

            token = new CodedToken<TokenCode>(line, TokenCode.Ignored, lineIndex, charIndex);
            charIndex += line.Length;
            line = "";
            return token;
        }


        public bool TryTokenize(ref string line, int lineIndex, ref int charIndex, out CodedToken<TokenCode> token)
        {
            if (base.TryTokenize(line, out var code, out var value, out var charStart, out var charEnd))
            {
                if (charStart != 0)
                {
                    value = line.Substring(0, charStart);
                    line = line.Substring(charStart);
                    token = new CodedToken<TokenCode>(value, TokenCode.Ignored, lineIndex, charIndex);
                }
                else
                {
                    line = line.Substring(charEnd);
                    token = new CodedToken<TokenCode>(value, code, lineIndex, charIndex);
                }

                charIndex += value.Length;
                return true;
            }

            token = default;
            return false;
        }
    }
}