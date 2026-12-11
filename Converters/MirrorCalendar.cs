using NetGenCalendar.Core.Models;

namespace NetGenCalendar.Core.Converters
{
    /// <summary>
    /// <-- -->
    /// Thirteen-month calendar with Year Day at 13/29 forward and 01/29 in reverse.
    /// Leap Year Days are 01/29 and 13/29.
    /// </summary>
    /// <remarks>
    /// Input labels default to Gregorian. Component overloads support 13th-month and other
    /// labels that DateTime cannot represent. Gregorian and Julian inputs are never reversed.
    /// </remarks>
    public static class MirrorCalendar
    {
        /// <summary>Converts a forward calendar label to a Mirrored date. Time and DateTimeKind are ignored.</summary>
        public static ConvertedCalendarDate ToMirrored(DateTime date, CalendarType calendarType) =>
            ToMirrored(UnixCalendar.ToGregorianDate(date, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a Mirrored date.</summary>
        public static ConvertedCalendarDate ToMirrored(CalendarDay day, CalendarMonth month, long year, CalendarType calendarType = CalendarType.Gregorian) =>
            ToMirrored(UnixCalendar.ToGregorianDate(day, month, year, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a counting-down Mirrored date. Time and DateTimeKind are ignored.</summary>
        public static ConvertedCalendarDate ToMirroredDown(DateTime date, CalendarType calendarType) =>
            ToMirroredDown(UnixCalendar.ToGregorianDate(date, calendarType, CalendarDirection.Forward));

        /// <summary>Converts a forward calendar label to a counting-down Mirrored date.</summary>
        public static ConvertedCalendarDate ToMirroredDown(CalendarDay day, CalendarMonth month, long year, CalendarType calendarType = CalendarType.Gregorian) =>
            ToMirroredDown(UnixCalendar.ToGregorianDate(day, month, year, calendarType, CalendarDirection.Forward));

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
        /// Converts a Gregorian date to a Mirrored Calendar date.
        /// </summary>
        public static ConvertedCalendarDate ToMirrored(DateTime gregorian)
        {
            int year = gregorian.Year;
            int doy = gregorian.DayOfYear;
            bool isLeap = FixedCalendar.IsLeapYear(year);

            // Leap years: Leap Day is 01/29 (Gregorian day 29); later days shift back by one
            if (isLeap && doy == 29)
                return new ConvertedCalendarDate(CalendarType.Mirrored, CalendarDirection.Forward, gregorian, year, 1, 29, isLeapDay: true);

            if (isLeap && doy > 29)
                doy--;

            // Year Day (13/29) is always the final day of the year
            if (doy > 364)
                return new ConvertedCalendarDate(CalendarType.Mirrored, CalendarDirection.Forward, gregorian, year, 13, 29, isYearDay: true);

            int month = (doy - 1) / 28 + 1;
            int day = (doy - 1) % 28 + 1;

            return new ConvertedCalendarDate(CalendarType.Mirrored, CalendarDirection.Forward, gregorian, year, month, day);
        }

        /// <summary>
        /// Counting down starts at position 1 on Gregorian December 31. Year Day is
        /// 1/29 in every year; Leap Day is 13/29 in leap years.
        /// </summary>
        public static ConvertedCalendarDate ToMirroredDown(DateTime gregorian)
        {
            int year = gregorian.Year;
            bool isLeap = FixedCalendar.IsLeapYear(year);
            int len = isLeap ? 366 : 365;
            int position = len + 1 - gregorian.DayOfYear;

            if (position == 29)
                return new ConvertedCalendarDate(CalendarType.Mirrored, CalendarDirection.Reverse, gregorian, year, 1, 29, isYearDay: true);

            if (isLeap && position == 366)
                return new ConvertedCalendarDate(CalendarType.Mirrored, CalendarDirection.Reverse, gregorian, year, 13, 29, isLeapDay: true);

            int regularDay = position > 29 ? position - 1 : position;
            int month = (regularDay - 1) / 28 + 1;
            int day = (regularDay - 1) % 28 + 1;
            return new ConvertedCalendarDate(CalendarType.Mirrored, CalendarDirection.Reverse, gregorian, year, month, day);
        }

        /// <summary>
        /// Converts a counting-down Mirrored Calendar date back to Gregorian.
        /// </summary>
        public static DateTime ToGregorianDown(ConvertedCalendarDate mirroredDate)
        {
            ValidateDate(mirroredDate, CalendarDirection.Reverse);
            int len = FixedCalendar.IsLeapYear(mirroredDate.Year) ? 366 : 365;
            int position = mirroredDate.IsYearDay ? 29 : mirroredDate.IsLeapDay ? 366 :
                (mirroredDate.Month - 1) * 28 + mirroredDate.Day + (mirroredDate.Month > 1 ? 1 : 0);
            return new DateTime(mirroredDate.Year, 1, 1).AddDays(len - position);
        }

        /// <summary>
        /// Converts a Mirrored Calendar date back to Gregorian.
        /// </summary>
        public static DateTime ToGregorian(ConvertedCalendarDate mirroredDate)
        {
            ValidateDate(mirroredDate, CalendarDirection.Forward);
            return ToGregorianCore(mirroredDate);
        }

        private static void ValidateDate(ConvertedCalendarDate date, CalendarDirection direction)
        {
            ArgumentNullException.ThrowIfNull(date);
            if (date.CalendarType != CalendarType.Mirrored || date.Direction != direction)
                throw new ArgumentException("The date must use the Mirrored calendar and the matching direction.", nameof(date));
        }

        private static DateTime ToGregorianCore(ConvertedCalendarDate mirroredDate)
        {
            if (mirroredDate.IsLeapDay)
                return new DateTime(mirroredDate.Year, 1, 29);

            if (mirroredDate.IsYearDay)
                return new DateTime(mirroredDate.Year, 12, 31);

            int doy = (mirroredDate.Month - 1) * 28 + mirroredDate.Day;

            if (FixedCalendar.IsLeapYear(mirroredDate.Year) && doy >= 29)
                doy++;

            return new DateTime(mirroredDate.Year, 1, 1).AddDays(doy - 1);
        }
    }
}
