using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ABCSharp.FirstAttempt.Tokens;

namespace ABCSharp.FirstAttempt
{
    public static class ManualLexer
    {
        public static IEnumerable<string> SplitLines(string str)
        {
            using (var reader = new StringReader(str))
                while (reader.Read() != -1)
                    yield return reader.ReadLine();
        }

        public static IEnumerable<string> ToString(this IEnumerable<ManualToken> tokens, bool includeIgnored = false)
        {
            if (!includeIgnored)
                tokens = tokens.Where(token => token.TokenCode != ABCTokenCode.Ignored);

            return tokens.Select(token => token.ToString()).ToList();
        }

        public static IEnumerable<ManualToken> Tokenize(IEnumerable<string> lines)
        {
            // var tokens = new List<AbcToken>();
            var lineIndex = 0;
            foreach (var line in lines)
            {
                var charIndex = 0;
                while (charIndex < line.Length)
                {
                    var partial = line.Substring(charIndex, line.Length - charIndex);
                    if (TryGetToken(partial, out var value, out var code))
                    {
                        var token = new ManualToken(value, code, lineIndex, charIndex);
                        charIndex = token.CharEndPos;
                        yield return token;
                    }
                    else //Ignoring, 
                    {
                        var ignoreIndex = 1;
                        var done = false;
                        while (ignoreIndex < partial.Length)
                        {
                            var ignorePartial = partial.Substring(0, ignoreIndex);
                            var shiftedPartial = partial.Substring(ignoreIndex, partial.Length - ignoreIndex);
                            if (TryGetToken(shiftedPartial, out value, out code))
                            {
                                var ignoreToken = new ManualToken(ignorePartial, ABCTokenCode.Ignored, lineIndex,
                                    charIndex);
                                yield return ignoreToken;

                                var token = new ManualToken(value, code, lineIndex, charIndex + ignoreIndex);
                                charIndex = token.CharEndPos;
                                yield return token;
                                done = true;
                                break;
                            }
                            else
                            {
                                ignoreIndex++;
                            }
                        }

                        //Whole partial should be ignored
                        if (!done)
                        {
                            var ignoreToken = new ManualToken(partial, ABCTokenCode.Ignored, lineIndex, charIndex);
                            yield return ignoreToken;
                            charIndex = line.Length;
                        }
                    }
                }

                var eolToken = new ManualToken("\\n", ABCTokenCode.EndOfLine, lineIndex, charIndex);
                yield return eolToken;
                lineIndex++;
            }
        }

        public static IEnumerable<ManualToken> Tokenize(string abc)
        {
            var lines = SplitLines(abc);
            return Tokenize(lines);
        }

        public static bool TryGetToken(string abc, out string value, out ABCTokenCode tokenCode)
        {
            if (TryGetAlpha(abc, out value, out tokenCode))
                return true;
            if (TryGetNumeric(abc, out value, out tokenCode))
                return true;
            if (TryGetWhitespace(abc, out value, out tokenCode))
                return true;
            if (TryGetSpecial(abc, out value, out tokenCode))
                return true;
            if (TryGetAlpha(abc, out value, out tokenCode))
                return true;
            value = default;
            tokenCode = default;
            return false;
        }

        private static bool TryGetSingle(string abc, out string value, ABCTokenCode tokenCode,
            out ABCTokenCode resultTokenCode,
            Func<string, int, bool> func)
        {
            if (func(abc, 0))
            {
                value = abc[0].ToString();
                resultTokenCode = tokenCode;
                return true;
            }

            value = default;
            resultTokenCode = default;
            return false;
        }


        private static bool TryGetLookahead(string abc, out string value, ABCTokenCode tokenCode,
            out ABCTokenCode resultTokenCode,
            Func<string, int, bool> lookahead)
        {
            if (!lookahead(abc, 0))
            {
                value = default;
                resultTokenCode = default;
                return false;
            }

            for (var i = 1; i < abc.Length; i++)
                if (!lookahead(abc, i))
                {
                    //partial value captured
                    value = abc.Substring(0, i);
                    resultTokenCode = tokenCode;
                    return true;
                }

            //Whole value captured
            value = abc;
            resultTokenCode = tokenCode;
            return true;
        }

        public static bool TryGetAlpha(string abc, out string alpha, out ABCTokenCode tokenCode)
        {
            return TryGetSingle(abc, out alpha, ABCTokenCode.Alpha, out tokenCode, IsAlpha);
        }

        public static bool TryGetNumeric(string abc, out string numeric, out ABCTokenCode tokenCode)
        {
            return TryGetSingle(abc, out numeric, ABCTokenCode.Numeric, out tokenCode, IsNumeric);
        }

        public static bool TryGetWhitespace(string abc, out string whitespace, out ABCTokenCode tokenCode)
        {
            return TryGetSingle(abc, out whitespace, ABCTokenCode.Whitespace, out tokenCode, IsWhitespace);
        }

        public static bool IsAlpha(string abc, int index = 0) => char.IsLetter(abc, index);
        public static bool IsNumeric(string abc, int index = 0) => char.IsDigit(abc, index);
        public static bool IsWhitespace(string abc, int index = 0) => char.IsWhiteSpace(abc, index);

        public static bool TryGetSpecial(string abc, out string value, out ABCTokenCode tokenCode)
        {
            var symbol = abc[0];
            if (TryGetSpecial(symbol, out tokenCode))
            {
                value = symbol.ToString();
                return true;
            }

            value = default;
            return false;
        }

        public static bool TryGetSpecial(char symbol, out ABCTokenCode tokenCode)
        {
            //Comment Names are arbitrary, if it's not in a group, check the others
            switch (symbol)
            {
                //Carets
                case '^':
                    tokenCode = ABCTokenCode.Caret;
                    return true;
                case '<':
                    tokenCode = ABCTokenCode.LeftCaret;
                    return true;
                case '>':
                    tokenCode = ABCTokenCode.RightCaret;
                    return true;
                //Brackets & Parens
                case '(':
                    tokenCode = ABCTokenCode.LeftParen;
                    return true;
                case ')':
                    tokenCode = ABCTokenCode.RightParen;
                    return true;
                case '[':
                    tokenCode = ABCTokenCode.LeftSquareBracket;
                    return true;
                case ']':
                    tokenCode = ABCTokenCode.RightSquareBracket;
                    return true;
                case '{':
                    tokenCode = ABCTokenCode.LeftCurlyBracket;
                    return true;
                case '}':
                    tokenCode = ABCTokenCode.RightCurlyBracket;
                    return true;
                //Math-likes
                case '=':
                    tokenCode = ABCTokenCode.EqualSign;
                    return true;
                case '+':
                    tokenCode = ABCTokenCode.Plus;
                    return true;
                case '-':
                    tokenCode = ABCTokenCode.Minus;
                    return true;
                case '*':
                    tokenCode = ABCTokenCode.Asterisk;
                    return true;
                case '%':
                    tokenCode = ABCTokenCode.PercentSign;
                    return true;
                //Slashes
                case '\\':
                    tokenCode = ABCTokenCode.BackwardSlash;
                    return true;
                case '/':
                    tokenCode = ABCTokenCode.ForwardSlash;
                    return true;
                // Boolean-Likes
                case '&':
                    tokenCode = ABCTokenCode.Ampersand;
                    return true;
                case '|':
                    tokenCode = ABCTokenCode.Pipe;
                    return true;
                case '?':
                    tokenCode = ABCTokenCode.QuestionMark;
                    return true;
                case '!':
                    tokenCode = ABCTokenCode.ExclamationPoint;
                    return true;
                // Punctuation
                case ':':
                    tokenCode = ABCTokenCode.Colon;
                    return true;
                case ';':
                    tokenCode = ABCTokenCode.SemiColon;
                    return true;
                case '.':
                    tokenCode = ABCTokenCode.Period;
                    return true;
                case ',':
                    tokenCode = ABCTokenCode.Comma;
                    return true;
                case '\'':
                    tokenCode = ABCTokenCode.Apostrophe;
                    return true;
                case '"':
                    tokenCode = ABCTokenCode.DoubleQuote;
                    return true;

                //Unique Charachters
                case '_':
                    tokenCode = ABCTokenCode.Underscore;
                    return true;
                case '~':
                    tokenCode = ABCTokenCode.Tilde;
                    return true;
                case '#':
                    tokenCode = ABCTokenCode.Hashtag;
                    return true;
                case '@':
                    tokenCode = ABCTokenCode.AtSign;
                    return true;
                case '`':
                    tokenCode = ABCTokenCode.Backtick;
                    return true;
                case '$':
                    tokenCode = ABCTokenCode.DollarSign;
                    return true;
                default:
                    tokenCode = default;
                    return false;
            }
        }
    }
}