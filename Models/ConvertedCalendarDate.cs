using NetGenCalendar.Core.Extensions;

namespace NetGenCalendar.Core.Models
{
    /// <summary>
    /// A calendar label and its corresponding Gregorian day, identified by UTC-midnight Unix seconds.
    /// </summary>
    public sealed record ConvertedCalendarDate
    {
        public CalendarType CalendarType { get; }
        public CalendarDirection Direction { get; }
        public int Year { get; }
        public int Month { get; }
        public int Day { get; }
        public bool IsLeapDay { get; }
        public bool IsYearDay { get; }

        /// <summary>The calendar's own year-month-day label, not necessarily a Gregorian date.</summary>
        public string Date => FormattableString.Invariant($"{Year:D4}-{Month:D2}-{Day:D2}");

        /// <summary>Unix seconds at the start of the corresponding Gregorian day in UTC.</summary>
        public long UnixSeconds { get; }

        /// <summary>
        /// Creates a calendar label from a Unix timestamp, normalized to the start of its UTC day.
        /// </summary>
        public ConvertedCalendarDate(long unixSeconds, CalendarType calendarType, CalendarDirection direction = CalendarDirection.Forward)
        {
            var converted = unixSeconds.ToCalendarDate(calendarType, direction);
            CalendarType = converted.CalendarType;
            Direction = converted.Direction;
            Year = converted.Year;
            Month = converted.Month;
            Day = converted.Day;
            IsLeapDay = converted.IsLeapDay;
            IsYearDay = converted.IsYearDay;
            UnixSeconds = converted.UnixSeconds;
        }

        internal ConvertedCalendarDate(CalendarType calendarType, CalendarDirection direction, DateTime gregorian,
            int year, int month, int day, bool isLeapDay = false, bool isYearDay = false)
        {
            CalendarType = calendarType;
            Direction = direction;
            Year = year;
            Month = month;
            Day = day;
            IsLeapDay = isLeapDay;
            IsYearDay = isYearDay;
            UnixSeconds = new DateTimeOffset(gregorian.Year, gregorian.Month, gregorian.Day, 0, 0, 0, TimeSpan.Zero).ToUnixTimeSeconds();
        }

        internal ConvertedCalendarDate WithReference(DateTime gregorian, CalendarDirection direction) =>
            new ConvertedCalendarDate(CalendarType, direction, gregorian, Year, Month, Day, IsLeapDay, IsYearDay);

        internal ConvertedCalendarDate WithCalendarType(CalendarType calendarType) =>
            new ConvertedCalendarDate(calendarType, Direction, DateTimeOffset.FromUnixTimeSeconds(UnixSeconds).UtcDateTime,
                Year, Month, Day, IsLeapDay, IsYearDay);

        /// <summary>Returns the Gregorian date corresponding to this label.</summary>
        public DateOnly ToGregorianDate() => DateOnly.FromDateTime(DateTimeOffset.FromUnixTimeSeconds(UnixSeconds).UtcDateTime);

        /// <summary>Returns the proleptic Julian calendar date corresponding to this label.</summary>
        public CalendarDateParts ToJulianDate()
        {
            DateTime date = DateTimeOffset.FromUnixTimeSeconds(UnixSeconds).UtcDateTime;
            var calendar = new System.Globalization.JulianCalendar();
            return new CalendarDateParts(calendar.GetYear(date), calendar.GetMonth(date), calendar.GetDayOfMonth(date));
        }

        /// <summary>
        /// Returns the Gregorian reference date using the converter for this calendar and direction.
        /// </summary>
        public DateOnly ToGregorianDate(Func<ConvertedCalendarDate, DateTime> toGregorian)
        {
            ArgumentNullException.ThrowIfNull(toGregorian);
            return DateOnly.FromDateTime(toGregorian(this));
        }

        /// <summary>
        /// Returns the proleptic Julian calendar date for the same day. The converter must
        /// match this date's calendar and direction. Dates before the Julian calendar's
        /// supported range cannot be represented.
        /// </summary>
        public CalendarDateParts ToJulianDate(Func<ConvertedCalendarDate, DateTime> toGregorian)
        {
            ArgumentNullException.ThrowIfNull(toGregorian);
            DateTime date = toGregorian(this);
            var calendar = new System.Globalization.JulianCalendar();
            return new CalendarDateParts(calendar.GetYear(date), calendar.GetMonth(date), calendar.GetDayOfMonth(date));
        }

        /// <summary>
        /// Returns Unix seconds at midnight UTC for this date. The converter must match
        /// the calendar and counting direction used to interpret this date.
        /// </summary>
        public long ToUnixTimeSeconds(Func<ConvertedCalendarDate, DateTime> toGregorian)
        {
            ArgumentNullException.ThrowIfNull(toGregorian);

            DateTime date = toGregorian(this);
            var midnightUtc = new DateTimeOffset(date.Year, date.Month, date.Day, 0, 0, 0, TimeSpan.Zero);
            return midnightUtc.ToUnixTimeSeconds();
        }

        public override string ToString()
        {
            if (IsLeapDay) return $"{Year}-LeapDay";
            if (IsYearDay) return $"{Year}-YearDay";
            return $"{Year}-{Month:D2}-{Day:D2}";
        }
    }

    /// <summary>
    /// Month names for the Fixed Calendar (Sol is the 7th month).
    /// </summary>
    public static class FixedCalendarMonths
    {
        public static readonly string[] Names =
        {
        "", // 0 unused
        "January", "February", "March", "April", "May", "June",
        "Sol",
        "July", "August", "September", "October", "November", "December"
    };

        public const int Sol = 7;
    }
}
