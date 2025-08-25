namespace ABCSharp.SecondAttempt
{
    public enum TokenCode
    {
        Ignored = -1,
        Comment,
        InformationField,
        Version,
        NewLine,
        StylesheetDirective,
        Whitespace,
        NoteArea,
        GraceNoteArea,
        ChordNoteArea,
        SlurNoteArea
    }
}