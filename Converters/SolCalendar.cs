using NetGenCalendar.Core.Models;

namespace NetGenCalendar.Core.Converters
{
    /// <summary>
    /// <->
    /// Thirteen-month calendar with Year Day at 07/29 in every year.
    /// Leap Day is 01/29 in the forward direction and 13/29 in the reverse direction.
    /// </summary>
    /// <remarks>
    /// Input labels default to Gregorian. Component overloads support 13th-month and other
    /// labels that DateTime cannot represent. Gregorian and Julian inputs are never reversed.
    /// </remarks>
    public static class SolCalendar
    {
        /// <summary>Converts a forward calendar label to a Sol date. Time and DateTimeKind are ignored.</summary>
        public static ConvertedCalendarDate ToSol(DateTime date, CalendarType calendarType) =>
            ToSol(UnixCalendar.ToGregorianDate(date, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a Sol date.</summary>
        public static ConvertedCalendarDate ToSol(CalendarDay day, CalendarMonth month, long year, CalendarType calendarType = CalendarType.Gregorian) =>
            ToSol(UnixCalendar.ToGregorianDate(day, month, year, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a counting-down Sol date. Time and DateTimeKind are ignored.</summary>
        public static ConvertedCalendarDate ToSolDown(DateTime date, CalendarType calendarType) =>
            ToSolDown(UnixCalendar.ToGregorianDate(date, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a counting-down Sol date.</summary>
        public static ConvertedCalendarDate ToSolDown(CalendarDay day, CalendarMonth month, long year, CalendarType calendarType = CalendarType.Gregorian) =>
            ToSolDown(UnixCalendar.ToGregorianDate(day, month, year, calendarType, CalendarDirection.Forward));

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

        /// <summary>Returns the month length in the forward direction.</summary>
        public static int GetMonthLength(int year, int month) =>
            GetMonthLength(year, month, CalendarDirection.Forward);

        /// <summary>Returns the month length for the specified counting direction.</summary>
        public static int GetMonthLength(int year, int month, CalendarDirection direction)
        {
            if (month < 1 || month > 13)
                throw new ArgumentOutOfRangeException(nameof(month));
            if (direction != CalendarDirection.Forward && direction != CalendarDirection.Reverse)
                throw new ArgumentOutOfRangeException(nameof(direction));

            if (month == FixedCalendarMonths.Sol)
                return 29;

            int leapMonth = direction == CalendarDirection.Forward ? 1 : 13;
            return FixedCalendar.IsLeapYear(year) && month == leapMonth ? 29 : 28;
        }

        public static ConvertedCalendarDate ToSol(DateTime gregorian) =>
            ToSolCore(gregorian, gregorian.DayOfYear, CalendarDirection.Forward);

        private static ConvertedCalendarDate ToSolCore(DateTime gregorian, int remaining, CalendarDirection direction)
        {
            int year = gregorian.Year;
            for (int month = 1; month <= 13; month++)
            {
                int length = GetMonthLength(year, month, direction);
                if (remaining <= length)
                {
                    bool isYearDay = month == FixedCalendarMonths.Sol && remaining == 29;
                    bool isLeapDay = remaining == 29 && !isYearDay;
                    return new ConvertedCalendarDate(CalendarType.Sol, direction, gregorian, year, month, remaining, isLeapDay, isYearDay);
                }
                remaining -= length;
            }

            throw new InvalidOperationException("Day of year exceeds calendar length.");
        }

        public static DateTime ToGregorian(ConvertedCalendarDate date)
        {
            ValidateDate(date, CalendarDirection.Forward);
            return ToGregorianCore(date);
        }

        private static void ValidateDate(ConvertedCalendarDate date, CalendarDirection direction)
        {
            ArgumentNullException.ThrowIfNull(date);
            if (date.CalendarType != CalendarType.Sol || date.Direction != direction)
                throw new ArgumentException("The date must use the Sol calendar and the matching direction.", nameof(date));
        }

        private static DateTime ToGregorianCore(ConvertedCalendarDate date)
        {
            int doy = date.Day;
            for (int month = 1; month < date.Month; month++)
                doy += GetMonthLength(date.Year, month, date.Direction);

            return new DateTime(date.Year, 1, 1).AddDays(doy - 1);
        }

        /// <summary>
        /// Counting-down conversion: the last Gregorian day of the year is position 1.
        /// The leap day, when present, is 13/29.
        /// </summary>
        public static ConvertedCalendarDate ToSolDown(DateTime gregorian)
        {
            int len = FixedCalendar.IsLeapYear(gregorian.Year) ? 366 : 365;
            return ToSolCore(gregorian, len + 1 - gregorian.DayOfYear, CalendarDirection.Reverse);
        }

        public static DateTime ToGregorianDown(ConvertedCalendarDate date)
        {
            ValidateDate(date, CalendarDirection.Reverse);
            int len = FixedCalendar.IsLeapYear(date.Year) ? 366 : 365;
            int position = ToGregorianCore(date).DayOfYear;
            return new DateTime(date.Year, 1, 1).AddDays(len - position);
        }
    }
}
