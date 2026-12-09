namespace NetGenCalendar.Core.Models
{
    /// <summary>
    /// Year, month and day in a specified calendar; the calendar is determined by the source.
    /// </summary>
    public readonly record struct CalendarDateParts(int Year, int Month, int Day);
}
