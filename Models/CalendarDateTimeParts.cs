namespace NetGenCalendar.Core.Models
{
    /// <summary>
    /// A UTC date and time in a 13-month calendar. The year uses astronomical numbering,
    /// with year zero preceding year one. Time is expressed to whole-second precision.
    /// </summary>
    public readonly record struct CalendarDateTimeParts(
        CalendarType CalendarType,
        CalendarDirection Direction,
        long Year,
        int Month,
        int Day,
        int Hour,
        int Minute,
        int Second,
        bool IsLeapDay,
        bool IsYearDay);
}