namespace ABCSharp.FirstAttempt.Tokens
{
    public class CodedToken<TCode>
    {
        public CodedToken(string text, TCode tokenCode, int linePos, int charPos)
        {
            TokenCode = tokenCode;
            Text = text;
            CharPos = charPos;
            LinePos = linePos;
        }

        public TCode TokenCode { get; }
        public int LinePos { get; }
        public int CharPos { get; }
        public int CharStartPos => CharPos;
        public int CharEndPos => CharPos + Text.Length;
        public string Text { get; }

        public override string ToString()
        {
            return $"@({LinePos}, {CharStartPos})\t'{Text}'\t{TokenCode}";
        }
    }
}