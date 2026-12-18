namespace NetGenCalendar.Core.Models
{
    /// <summary>
    /// Year, month and day in a calendar with an extended year range. Years use
    /// astronomical numbering: year zero precedes year one.
    /// </summary>
    public readonly record struct ExtendedCalendarDateParts(long Year, int Month, int Day);
}
