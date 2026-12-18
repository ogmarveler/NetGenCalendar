using System.Globalization;
using NetGenCalendar.Core.Extensions;
using NetGenCalendar.Core.Models;

namespace NetGenCalendar.Core.Converters
{
    /// <summary>Converts between Unix seconds and calendar date labels.</summary>
    public static class UnixCalendar
    {
        /// <summary>
        /// Converts Unix seconds to a proleptic Gregorian date in UTC, including dates
        /// outside the DateTime range. Years use astronomical numbering, with year zero.
        /// </summary>
        public static ExtendedCalendarDateParts ToDateParts(long unixSeconds)
        {
            const long secondsPerDay = 86400;
            const long daysFromYearOneToUnixEpoch = 719162;
            const long daysPer400Years = 146097;  // Gregorian leap year rule: 365*400 + 400/4 - 400/100 + 400/400

            long days = Math.DivRem(unixSeconds, secondsPerDay, out long secondsInDay);
            if (secondsInDay < 0)
                days--;

            long daysSinceYearOne = days + daysFromYearOneToUnixEpoch;
            long cycles = Math.DivRem(daysSinceYearOne, daysPer400Years, out long dayOfCycle);
            if (dayOfCycle < 0)
            {
                cycles--;
                dayOfCycle += daysPer400Years;
            }

            DateTime dateInCycle = new DateTime(1, 1, 1).AddDays(dayOfCycle);
            long year = cycles * 400 + dateInCycle.Year;
            return new ExtendedCalendarDateParts(year, dateInCycle.Month, dateInCycle.Day);
        }

        /// <summary>
        /// Converts Unix seconds to a UTC date and time in a 13-month calendar. Supports
        /// the full range of Unix seconds and uses astronomical year numbering. The
        /// direction selects the calendar's labels; it does not change the time of day.
        /// </summary>
        public static CalendarDateTimeParts ToCalendarDateTime(long unixSeconds, CalendarType calendarType,
            CalendarDirection direction = CalendarDirection.Forward)
        {
            if (calendarType != CalendarType.Fixed && calendarType != CalendarType.Mirrored &&
                calendarType != CalendarType.Sol && calendarType != CalendarType.SolMirror)
                throw new ArgumentOutOfRangeException(nameof(calendarType), "A 13-month calendar is required.");

            ExtendedCalendarDateParts gregorian = ToDateParts(unixSeconds);
            long yearInCycle = (gregorian.Year - 1) % 400;
            if (yearInCycle < 0)
                yearInCycle += 400;

            // Calendar layouts repeat with the Gregorian leap-year cycle.
            var representative = new DateTime((int)yearInCycle + 1, gregorian.Month, gregorian.Day);
            ConvertedCalendarDate date = representative.ToCalendarDate(calendarType, direction);

            int secondsInDay = (int)(unixSeconds % 86400);
            if (secondsInDay < 0)
                secondsInDay += 86400;

            return new CalendarDateTimeParts(calendarType, direction, gregorian.Year, date.Month, date.Day,
                secondsInDay / 3600, secondsInDay % 3600 / 60, secondsInDay % 60,
                date.IsLeapDay, date.IsYearDay);
        }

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

        internal static DateTime ToGregorianDate(DateTime date, CalendarType calendarType, CalendarDirection direction) => ToGregorianDate((CalendarDay)date.Day, (CalendarMonth)date.Month, date.Year, calendarType, direction);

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
