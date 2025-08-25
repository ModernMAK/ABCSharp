using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ABCSharp.SecondAttempt
{
    public class AbstractRegexLexer<TCode>
    {
        public AbstractRegexLexer() : this(new List<KeyValuePair<TCode, Regex>>())
        {
        }

        public AbstractRegexLexer(IList<KeyValuePair<TCode, Regex>> matchers)
        {
            Matchers = matchers;
        }

        public IList<KeyValuePair<TCode, Regex>> Matchers { get; }
        public void AddMatcher(TCode code, Regex regex) => Matchers.Add(new KeyValuePair<TCode, Regex>(code, regex));

        //Offsets are used exclusively 
        public bool TryTokenize(string input, out TCode code, out string value, out int charStart, out int charEnd)
        {
            foreach (var matcherInfo in Matchers)
            {
                var matcher = matcherInfo.Value;
                var match = matcher.Match(input);
                if (!match.Success) continue;

                var g = match.Groups[0];
                code = matcherInfo.Key;
                charStart = g.Index;
                charEnd = charStart + g.Length;
                value = g.Value;
                return true;
            }

            code = default;
            value = default;
            charStart = default;
            charEnd = default;
            return false;
        }
    }
}