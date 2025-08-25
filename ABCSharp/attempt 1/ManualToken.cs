using System.Collections.Generic;

namespace ABCSharp.FirstAttempt.Tokens
{
    public class ManualToken : CodedToken<ABCTokenCode>
    {
        public ManualToken(string text, ABCTokenCode tokenCode, int linePos, int charPos) : base(text, tokenCode,
            linePos,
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

    public class ABCTokenGroup : CodedTokenGroup<ABCGroupCode, ManualToken>
    {
        public ABCTokenGroup(IReadOnlyList<ManualToken> tokens, ABCGroupCode code) : base(tokens, code)
        {
        }
    }

    public class ABCVersionField : ABCTokenGroup
    {
        public ABCVersionField(IReadOnlyList<ManualToken> tokens, string[] version) : base(tokens,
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