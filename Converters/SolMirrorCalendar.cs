using NetGenCalendar.Core.Models;

namespace NetGenCalendar.Core.Converters
{
    /// <summary>
    /// <->
    /// Uses Sol in normal years and Mirrored in leap years. Month lengths are symmetric
    /// in both directions: 07/29 in normal years, and 01/29 and 13/29 in leap years.
    /// </summary>
    public static class SolMirrorCalendar
    {
        public static ConvertedCalendarDate ToSolMirror(DateTime gregorian)
        {
            var date = FixedCalendar.IsLeapYear(gregorian.Year)
                ? MirrorCalendar.ToMirrored(gregorian)
                : SolCalendar.ToSol(gregorian);
            return date.WithCalendarType(CalendarType.SolMirror);
        }

        public static ConvertedCalendarDate ToSolMirrorDown(DateTime gregorian)
        {
            var date = FixedCalendar.IsLeapYear(gregorian.Year)
                ? MirrorCalendar.ToMirroredDown(gregorian)
                : SolCalendar.ToSolDown(gregorian);
            return date.WithCalendarType(CalendarType.SolMirror);
        }

        public static DateTime ToGregorian(ConvertedCalendarDate date)
        {
            ValidateDate(date, CalendarDirection.Forward);
            return FixedCalendar.IsLeapYear(date.Year)
                ? MirrorCalendar.ToGregorian(date.WithCalendarType(CalendarType.Mirrored))
                : SolCalendar.ToGregorian(date.WithCalendarType(CalendarType.Sol));
        }

        public static DateTime ToGregorianDown(ConvertedCalendarDate date)
        {
            ValidateDate(date, CalendarDirection.Reverse);
            return FixedCalendar.IsLeapYear(date.Year)
                ? MirrorCalendar.ToGregorianDown(date.WithCalendarType(CalendarType.Mirrored))
                : SolCalendar.ToGregorianDown(date.WithCalendarType(CalendarType.Sol));
        }

        private static void ValidateDate(ConvertedCalendarDate date, CalendarDirection direction)
        {
            ArgumentNullException.ThrowIfNull(date);
            if (date.CalendarType != CalendarType.SolMirror || date.Direction != direction)
                throw new ArgumentException("The date must use the SolMirror calendar and the matching direction.", nameof(date));
        }
    }
}
