using System;

namespace ABCSharp.Tokens
{
    public class Token
    {
        //ROW
        public int Line { get; set; }

        //COL
        public int Char { get; set; }
        public string Text { get; set; }
    }
}