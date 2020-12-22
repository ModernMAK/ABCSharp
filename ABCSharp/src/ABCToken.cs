using System.Collections.Generic;
using System.Linq;

namespace ABCSharp.Tokens
{
    public class ABCToken : CodedToken<ABCTokenCode>
    {
        public ABCToken(string text, ABCTokenCode tokenCode, int linePos, int charPos) : base(text, tokenCode, linePos,
            charPos)
        {
        }
    }

    public enum ABCGroupCode
    {
        Ignoring,
        Whitespace,
        VersionField,

        //The easiest to start with
        HeaderField, //[A-Za-z]:(.*)[some optional stuff prob] eol
    }

    public class ABCTokenGroup : CodedTokenGroup<ABCGroupCode, ABCToken>
    {
        public ABCTokenGroup(IReadOnlyList<ABCToken> tokens, ABCGroupCode code) : base(tokens, code)
        {
        }
    }

    public class ABCVersionField : ABCTokenGroup
    {
        public ABCVersionField(IReadOnlyList<ABCToken> tokens, string[] version) : base(tokens,
            ABCGroupCode.VersionField)
        {
            Version = version;
        }

        public string[] Version { get; }
        public string FullVersion => string.Join(".", Version);
        public string GetVersion(int versionDepth) => Version.Length > versionDepth ? Version[versionDepth] : null;
        public string MajorVersion => GetVersion(0);
        public string MinorVersion => GetVersion(1);
    }
}