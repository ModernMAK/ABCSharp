using System;
using System.Collections.Generic;
using System.Text;
using ABCSharp.FirstAttempt.Tokens;

namespace ABCSharp.FirstAttempt
{
    
    public static class ABCScanner
    {
        public static bool TryParseWhitespace(IList<ManualToken> tokens, out ABCTokenGroup group)
        {
            if (tokens[0].TokenCode != ABCTokenCode.Whitespace)
            {
                group = default;
                return false;
            }

            for (var i = 1; i < tokens.Count; i++)
            {
                if (tokens[i].TokenCode == ABCTokenCode.Whitespace) continue;

                group = new ABCTokenGroup(PopFront(tokens, i), ABCGroupCode.Whitespace);
                return true;
            }

            group = new ABCTokenGroup(PopFront(tokens, tokens.Count), ABCGroupCode.Whitespace);
            return true;
        }

        public static bool TryParseVersionField(IList<ManualToken> tokens, out ABCTokenGroup group)
        {
            //Allowed Grammar
            // PercentSign "abc" (Minus Digit+ (Period Digit+)* ) (Whitespace | EOL) Any*
            group = default;
            if (tokens.Count < 4) //Minimum required count for a Version field
                return false;

            const string ABC = "abc";
            const int MinusIndex = 4; //"%abc-"
            if (tokens[0].TokenCode != ABCTokenCode.PercentSign)
                return false;

            for (var i = 0; i < ABC.Length; i++)
                if (tokens[i + 1].TokenCode != ABCTokenCode.Alpha || tokens[i].Text != ABC[i].ToString())
                    return false;

            if (tokens.Count > 4)
            {
                if (tokens[MinusIndex].TokenCode != ABCTokenCode.Minus)
                {
                    throw new NotImplementedException();
                    // var stripped = PopFront(tokens, MinusIndex);
                    // group = new ABCVersionField(stripped, null, null);
                    // return true;
                }

                var majorStringBuilder = new StringBuilder();
                var minorStringBuilder = new StringBuilder();

                for (var i = MinusIndex + 1; i < tokens.Count; i++)
                {
                    var token = tokens[i];
                    if (token.TokenCode != ABCTokenCode.Numeric)
                        break;
                    majorStringBuilder.Append(token.Text);
                }

                //"." is after the string
                var periodIndex = MinusIndex + majorStringBuilder.Length + 1;
                var hasDecimal = tokens[periodIndex].TokenCode == ABCTokenCode.Period;
                if (hasDecimal)
                {
                    for (var i = periodIndex + 1; i < tokens.Count; i++)
                    {
                        var token = tokens[i];
                        if (token.TokenCode != ABCTokenCode.Numeric)
                            break;
                        minorStringBuilder.Append(token.Text);
                    }
                }
            }
            throw new NotImplementedException();
        }

        public static bool TryParseInformationField(IList<ManualToken> tokens, out ABCTokenGroup group)
        {
            group = default;
            return false;
        }

        public static IList<ManualToken> ReadLine(IEnumerable<ManualToken> tokenStream)
        {
            var buffer = new List<ManualToken>();
            ReadLine(tokenStream, buffer);
            return buffer;
        }


        public static void ReadLine(IEnumerable<ManualToken> tokenStream, IList<ManualToken> buffer)
        {
            foreach (var token in tokenStream)
            {
                buffer.Add(token);
                if (token.TokenCode == ABCTokenCode.EndOfLine)
                    break;
            }
        }

        public static ManualToken[] PopFront(IList<ManualToken> tokens, int count = 0)
        {
            var popped = new ManualToken[count];
            for (var i = 0; i < count; i++)
            {
                popped[i] = tokens[0];
                tokens.RemoveAt(0);
            }

            return popped;
        }

        //Returns [Last-count,Last] instead of [Last,Last-count]
        //IoW it preserves order
        public static ManualToken[] PopEnd(IList<ManualToken> tokens, int count = 0)
        {
            var popped = new ManualToken[count];
            for (var i = 0; i < count; i++)
            {
                popped[i] = tokens[0];
                tokens.RemoveAt(0);
            }

            return popped;
        }
    }
}