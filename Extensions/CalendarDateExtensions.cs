using System.Globalization;
using NetGenCalendar.Core.Converters;
using NetGenCalendar.Core.Models;

namespace NetGenCalendar.Core.Extensions
{
    public static class CalendarDateExtensions
    {
        /// <summary>
        /// Converts the supplied Gregorian date to a calendar label. The date's calendar
        /// components are used as supplied; its time and DateTimeKind are ignored.
        /// Gregorian and Julian labels support the forward direction only.
        /// </summary>
        public static ConvertedCalendarDate ToCalendarDate(this DateTime date, CalendarType calendarType, CalendarDirection direction = CalendarDirection.Forward)
        {
            if (direction != CalendarDirection.Forward && direction != CalendarDirection.Reverse)
                throw new ArgumentOutOfRangeException(nameof(direction));

            if (direction == CalendarDirection.Reverse && (calendarType == CalendarType.Gregorian || calendarType == CalendarType.Julian))
                throw new ArgumentException("Reverse labels are only supported by the 13-month calendars.", nameof(direction));

            switch (calendarType)
            {
                case CalendarType.Gregorian:
                    return new ConvertedCalendarDate(calendarType, direction, date, date.Year, date.Month, date.Day);
                case CalendarType.Julian:
                    var julian = new JulianCalendar();
                    return new ConvertedCalendarDate(calendarType, direction, date, julian.GetYear(date), julian.GetMonth(date), julian.GetDayOfMonth(date));
                case CalendarType.Fixed:
                    return direction == CalendarDirection.Forward ? FixedCalendar.ToFixed(date) : FixedCalendar.ToFixedDown(date);
                case CalendarType.Mirrored:
                    return direction == CalendarDirection.Forward ? MirrorCalendar.ToMirrored(date) : MirrorCalendar.ToMirroredDown(date);
                case CalendarType.Sol:
                    return direction == CalendarDirection.Forward ? SolCalendar.ToSol(date) : SolCalendar.ToSolDown(date);
                case CalendarType.SolMirror:
                    return direction == CalendarDirection.Forward ? SolMirrorCalendar.ToSolMirror(date) : SolMirrorCalendar.ToSolMirrorDown(date);
                default:
                    throw new ArgumentOutOfRangeException(nameof(calendarType));
            }
        }

        /// <summary>
        /// Converts a Unix timestamp to a calendar label using its UTC date. The result's
        /// UnixSeconds is normalized to midnight UTC at the beginning of that date.
        /// </summary>
        public static ConvertedCalendarDate ToCalendarDate(this long unixSeconds, CalendarType calendarType, CalendarDirection direction = CalendarDirection.Forward)
        {
            return DateTimeOffset.FromUnixTimeSeconds(unixSeconds).UtcDateTime.ToCalendarDate(calendarType, direction);
        }
    }
}
