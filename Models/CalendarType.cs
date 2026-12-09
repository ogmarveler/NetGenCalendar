namespace NetGenCalendar.Core.Models
{
    /// <summary>The calendar used to interpret a date label.</summary>
    public enum CalendarType
    {
        Gregorian = 1,
        Julian,
        Fixed,
        Mirrored,
        Sol,
        SolMirror
    }

    /// <summary>The direction used to assign a 13-month calendar's positional labels.</summary>
    public enum CalendarDirection
    {
        Forward = 1,
        Reverse
    }
}
