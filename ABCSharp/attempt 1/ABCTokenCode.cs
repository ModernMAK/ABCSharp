namespace ABCSharp.FirstAttempt.Tokens
{
    //Raw codes, without syntax
    public enum ABCTokenCode
    {
        Ignored = -1,

        //Standard
        Alpha, //ABCabc
        Numeric, //123
        Whitespace, //' '
        
        //Carets
        Caret,
        LeftCaret, //Less Than - a bit ambiguous
        RightCaret, //Greater Than - a bit ambiguous
        
        //Brackets & Parens
        LeftParen, RightParen, // Paren
        LeftSquareBracket, RightSquareBracket, // Square
        LeftCurlyBracket, RightCurlyBracket, // Curly
        
        //Math-likes
        EqualSign,
        Plus,
        Minus,
        PercentSign,
        Asterisk,

        // Slashes
        ForwardSlash, // '/'
        BackwardSlash, // '\' 
        
        //Boolean-Likes
        Pipe,
        ExclamationPoint, //!
        QuestionMark,
        Ampersand,
        
        //Punctuation
        Comma,
        SemiColon,
        Colon,
        Period, //.
        Apostrophe, // '
        DoubleQuote, // "

        //Unique Characters
        Underscore,
        Tilde, //~
        Hashtag,
        AtSign,
        Backtick, // `
        DollarSign,
        
        //Special Characters
        EndOfLine,
    }
}