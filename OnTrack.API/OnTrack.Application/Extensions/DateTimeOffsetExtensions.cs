namespace OnTrack.Application.Extensions;

public static class DateTimeOffsetExtensions
{
    public static DateTimeOffset StartOfWeek(this DateTimeOffset date, DayOfWeek startOfWeek)
    {
        int diff = (7 + (date.DayOfWeek - startOfWeek)) % 7;
        return date.Date.AddDays(-1 * diff);
    }

    public static DateTimeOffset GetMonthStart(this DateTimeOffset date, int anchorDay)
    {
        int daysInMonth = DateTime.DaysInMonth(date.Year, date.Month);
        int day = Math.Min(anchorDay, daysInMonth);

        return new DateTimeOffset(date.Year, date.Month, day, 0, 0, 0, date.Offset);
    }

    public static DateTimeOffset GetMonthEnd(this DateTimeOffset date, int anchorDay)
    {
        var start = date.GetMonthStart(anchorDay);
        var nextMonth = start.AddMonths(1);
        return nextMonth.AddTicks(-1);
    }
}