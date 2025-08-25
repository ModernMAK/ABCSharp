using System.Collections.Generic;

namespace ABCSharp.FirstAttempt.Tokens
{
    public class CodedTokenGroup<TGroupCode, TToken>
    {
        public CodedTokenGroup(IReadOnlyList<TToken> tokens, TGroupCode code)
        {
            GroupCode = code;
            Tokens = tokens;
        }

        public TGroupCode GroupCode { get; }
        public IReadOnlyList<TToken> Tokens { get; }
    }
}