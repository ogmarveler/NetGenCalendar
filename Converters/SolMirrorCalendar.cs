using NetGenCalendar.Core.Models;

namespace NetGenCalendar.Core.Converters
{
    /// <summary>
    /// <->
    /// Uses Sol in normal years and Mirrored in leap years. Month lengths are symmetric
    /// in both directions: 07/29 in normal years, and 01/29 and 13/29 in leap years.
    /// </summary>
    /// <remarks>
    /// Input labels default to Gregorian. Component overloads support 13th-month and other
    /// labels that DateTime cannot represent. Gregorian and Julian inputs are never reversed.
    /// </remarks>
    public static class SolMirrorCalendar
    {
        /// <summary>Converts a forward calendar label to a Sol Mirror date. Time and DateTimeKind are ignored.</summary>
        public static ConvertedCalendarDate ToSolMirror(DateTime date, CalendarType calendarType) =>
            ToSolMirror(UnixCalendar.ToGregorianDate(date, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a Sol Mirror date.</summary>
        public static ConvertedCalendarDate ToSolMirror(CalendarDay day, CalendarMonth month, long year, CalendarType calendarType = CalendarType.Gregorian) =>
            ToSolMirror(UnixCalendar.ToGregorianDate(day, month, year, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a counting-down Sol Mirror date. Time and DateTimeKind are ignored.</summary>
        public static ConvertedCalendarDate ToSolMirrorDown(DateTime date, CalendarType calendarType) =>
            ToSolMirrorDown(UnixCalendar.ToGregorianDate(date, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a counting-down Sol Mirror date.</summary>
        public static ConvertedCalendarDate ToSolMirrorDown(CalendarDay day, CalendarMonth month, long year, CalendarType calendarType = CalendarType.Gregorian) =>
            ToSolMirrorDown(UnixCalendar.ToGregorianDate(day, month, year, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to Gregorian. Time and DateTimeKind are ignored.</summary>
        public static DateTime ToGregorian(DateTime date, CalendarType calendarType = CalendarType.Gregorian) =>
            UnixCalendar.ToGregorianDate(date, calendarType, CalendarDirection.Forward);

        /// <summary>Converts a forward calendar label to Gregorian.</summary>
        public static DateTime ToGregorian(CalendarDay day, CalendarMonth month, long year, CalendarType calendarType = CalendarType.Gregorian) =>
            UnixCalendar.ToGregorianDate(day, month, year, calendarType, CalendarDirection.Forward);

        /// <summary>Converts a counting-down calendar label to Gregorian. Time and DateTimeKind are ignored.</summary>
        public static DateTime ToGregorianDown(DateTime date, CalendarType calendarType = CalendarType.Gregorian) =>
            UnixCalendar.ToGregorianDate(date, calendarType, CalendarDirection.Reverse);

        /// <summary>Converts a counting-down calendar label to Gregorian.</summary>
        public static DateTime ToGregorianDown(CalendarDay day, CalendarMonth month, long year, CalendarType calendarType = CalendarType.Gregorian) =>
            UnixCalendar.ToGregorianDate(day, month, year, calendarType, CalendarDirection.Reverse);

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
