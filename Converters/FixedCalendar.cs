using NetGenCalendar.Core.Models;

namespace NetGenCalendar.Core.Converters
{
    /// <summary>
    /// --> -->
    /// Conversion methods between Gregorian and the Fixed (International Fixed) Calendar.
    /// Leap Day is placed after June 28 (near the June solstice).
    /// Year Day is placed after December 28.
    /// </summary>
    /// <remarks>
    /// Input labels default to Gregorian. Component overloads support 13th-month and other
    /// labels that DateTime cannot represent. Gregorian and Julian inputs are never reversed.
    /// </remarks>
    public static class FixedCalendar
    {
        /// <summary>Converts a forward calendar label to a Fixed Calendar date. Time and DateTimeKind are ignored.</summary>
        public static ConvertedCalendarDate ToFixed(DateTime date, CalendarType calendarType) =>
            ToFixed(UnixCalendar.ToGregorianDate(date, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a Fixed Calendar date.</summary>
        public static ConvertedCalendarDate ToFixed(CalendarDay day, CalendarMonth month, long year, CalendarType calendarType = CalendarType.Gregorian) =>
            ToFixed(UnixCalendar.ToGregorianDate(day, month, year, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a counting-down Fixed date. Time and DateTimeKind are ignored.</summary>
        public static ConvertedCalendarDate ToFixedDown(DateTime date, CalendarType calendarType) =>
            ToFixedDown(UnixCalendar.ToGregorianDate(date, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a counting-down Fixed date.</summary>
        public static ConvertedCalendarDate ToFixedDown(CalendarDay day, CalendarMonth month, long year, CalendarType calendarType = CalendarType.Gregorian) =>
            ToFixedDown(UnixCalendar.ToGregorianDate(day, month, year, calendarType, CalendarDirection.Forward));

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

        /// <summary>
        /// Converts a Gregorian date to a Fixed Calendar date.
        /// </summary>
        public static ConvertedCalendarDate ToFixed(DateTime gregorian)
        {
            int year = gregorian.Year;
            int doy = gregorian.DayOfYear;          // 1-based
            bool isLeap = IsLeapYear(year);

            // Leap Day follows fixed June 28 (day 168), i.e. Gregorian day-of-year 169 in a leap year (June 17)
            const int leapDayDoy = 169;

            if (isLeap && doy == leapDayDoy)
                return new ConvertedCalendarDate(CalendarType.Fixed, CalendarDirection.Forward, gregorian, year, 6, 29, isLeapDay: true);

            if (isLeap && doy > leapDayDoy)
                doy--;

            // Year Day is the final day
            if (doy > 364)
                return new ConvertedCalendarDate(CalendarType.Fixed, CalendarDirection.Forward, gregorian, year, 13, 29, isYearDay: true);

            int month = (doy - 1) / 28 + 1;
            int day = (doy - 1) % 28 + 1;

            return new ConvertedCalendarDate(CalendarType.Fixed, CalendarDirection.Forward, gregorian, year, month, day);
        }

        /// <summary>
        /// Counting-down conversion: day 1 of the Fixed year is Dec 31 and the count runs back to Jan 1.
        /// Labels follow the same positional layout as an up year.
        /// </summary>
        public static ConvertedCalendarDate ToFixedDown(DateTime gregorian)
        {
            int len = IsLeapYear(gregorian.Year) ? 366 : 365;
            var position = new DateTime(gregorian.Year, 1, 1).AddDays(len - gregorian.DayOfYear);
            return ToFixed(position).WithReference(gregorian, CalendarDirection.Reverse);
        }

        /// <summary>
        /// Converts a counting-down Fixed Calendar date back to Gregorian.
        /// </summary>
        public static DateTime ToGregorianDown(ConvertedCalendarDate fixedDate)
        {
            ValidateDate(fixedDate, CalendarDirection.Reverse);
            int len = IsLeapYear(fixedDate.Year) ? 366 : 365;
            int position = ToGregorianCore(fixedDate).DayOfYear;
            return new DateTime(fixedDate.Year, 1, 1).AddDays(len - position);
        }

        /// <summary>
        /// Converts a Fixed Calendar date back to Gregorian.
        /// </summary>
        public static DateTime ToGregorian(ConvertedCalendarDate fixedDate)
        {
            ValidateDate(fixedDate, CalendarDirection.Forward);
            return ToGregorianCore(fixedDate);
        }

        private static void ValidateDate(ConvertedCalendarDate date, CalendarDirection direction)
        {
            ArgumentNullException.ThrowIfNull(date);
            if (date.CalendarType != CalendarType.Fixed || date.Direction != direction)
                throw new ArgumentException("The date must use the Fixed calendar and the matching direction.", nameof(date));
        }

        private static DateTime ToGregorianCore(ConvertedCalendarDate fixedDate)
        {
            if (fixedDate.IsLeapDay)
                return new DateTime(fixedDate.Year, 1, 1).AddDays(168);   // day-of-year 169

            if (fixedDate.IsYearDay)
                return new DateTime(fixedDate.Year, 12, 31);

            int doy = (fixedDate.Month - 1) * 28 + fixedDate.Day;

            bool isLeap = IsLeapYear(fixedDate.Year);
            if (isLeap && fixedDate.Month > 6)
                doy++;

            return new DateTime(fixedDate.Year, 1, 1).AddDays(doy - 1);
        }

        /// <summary>
        /// Gregorian leap-year rule (same as used by the Fixed Calendar).
        /// </summary>
        public static bool IsLeapYear(int year)
        {
            return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
        }

        /// <summary>
        /// Returns the month name (1–13, 7 = Sol).
        /// </summary>
        public static string GetMonthName(int month)
        {
            if (month < 1 || month > 13)
                throw new ArgumentOutOfRangeException(nameof(month));
            return FixedCalendarMonths.Names[month];
        }
    }
}