using System.Globalization;
using NetGenCalendar.Core.Models;

namespace NetGenCalendar.Core.Converters
{
    /// <summary>Converts calendar date labels to Unix seconds at midnight UTC.</summary>
    public static class UnixCalendar
    {
        /// <summary>
        /// Interprets the date components as a label in the selected calendar. Time and
        /// DateTimeKind are ignored. Use the component overload for a 13th-month label
        /// or any label that cannot be represented by DateTime.
        /// </summary>
        public static long ToUnixTimeSeconds(DateTime date, CalendarType calendarType = CalendarType.Gregorian) =>
            ToUnixTimeSeconds((CalendarDay)date.Day, (CalendarMonth)date.Month, date.Year, calendarType);

        /// <summary>
        /// Converts a forward calendar label to Unix seconds at the start of its Gregorian
        /// reference day in UTC. Years must be within the DateTime-supported range.
        /// </summary>
        public static long ToUnixTimeSeconds(CalendarDay day, CalendarMonth month, long year,
            CalendarType calendarType = CalendarType.Gregorian)
        {
            DateTime gregorian = ToGregorianDate(day, month, year, calendarType, CalendarDirection.Forward);
            return new DateTimeOffset(gregorian.Year, gregorian.Month, gregorian.Day, 0, 0, 0, TimeSpan.Zero)
                .ToUnixTimeSeconds();
        }

        internal static DateTime ToGregorianDate(DateTime date, CalendarType calendarType, CalendarDirection direction) =>
            ToGregorianDate((CalendarDay)date.Day, (CalendarMonth)date.Month, date.Year, calendarType, direction);

        internal static DateTime ToGregorianDate(CalendarDay day, CalendarMonth month, long year,
            CalendarType calendarType, CalendarDirection direction)
        {
            if (year < 1 || year > 9999)
                throw new ArgumentOutOfRangeException(nameof(year));
            if (day < CalendarDay.Day1 || day > CalendarDay.Day31)
                throw new ArgumentOutOfRangeException(nameof(day));
            if (month < CalendarMonth.Month1 || month > CalendarMonth.Month13)
                throw new ArgumentOutOfRangeException(nameof(month));

            int y = (int)year;
            int m = (int)month;
            int d = (int)day;
            DateTime gregorian;

            switch (calendarType)
            {
                case CalendarType.Gregorian:
                    gregorian = new DateTime(y, m, d);
                    break;
                case CalendarType.Julian:
                    gregorian = new JulianCalendar().ToDateTime(y, m, d, 0, 0, 0, 0);
                    break;
                case CalendarType.Fixed:
                case CalendarType.Mirrored:
                case CalendarType.Sol:
                case CalendarType.SolMirror:
                    bool leap = FixedCalendar.IsLeapYear(y);
                    CalendarType layout = calendarType == CalendarType.SolMirror
                        ? (leap ? CalendarType.Mirrored : CalendarType.Sol)
                        : calendarType;
                    int leapMonth = layout == CalendarType.Fixed ? 6 : direction == CalendarDirection.Forward ? 1 : 13;
                    int yearMonth = layout == CalendarType.Sol ? 7 :
                        layout == CalendarType.Mirrored && direction == CalendarDirection.Reverse ? 1 : 13;
                    bool isLeapDay = d == 29 && leap && m == leapMonth;
                    bool isYearDay = d == 29 && m == yearMonth;
                    if (d > 28 && !isLeapDay && !isYearDay)
                        throw new ArgumentOutOfRangeException(nameof(day), "The day is not valid for this calendar month and year.");

                    var label = new ConvertedCalendarDate(calendarType, direction,
                        new DateTime(y, 1, 1), y, m, d, isLeapDay, isYearDay);
                    gregorian = (calendarType, direction) switch
                    {
                        (CalendarType.Fixed, CalendarDirection.Forward) => FixedCalendar.ToGregorian(label),
                        (CalendarType.Fixed, CalendarDirection.Reverse) => FixedCalendar.ToGregorianDown(label),
                        (CalendarType.Mirrored, CalendarDirection.Forward) => MirrorCalendar.ToGregorian(label),
                        (CalendarType.Mirrored, CalendarDirection.Reverse) => MirrorCalendar.ToGregorianDown(label),
                        (CalendarType.Sol, CalendarDirection.Forward) => SolCalendar.ToGregorian(label),
                        (CalendarType.Sol, CalendarDirection.Reverse) => SolCalendar.ToGregorianDown(label),
                        (CalendarType.SolMirror, CalendarDirection.Forward) => SolMirrorCalendar.ToGregorian(label),
                        (CalendarType.SolMirror, CalendarDirection.Reverse) => SolMirrorCalendar.ToGregorianDown(label),
                        _ => throw new ArgumentOutOfRangeException(nameof(direction))
                    };
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(calendarType));
            }

            return gregorian;
        }
    }
}
