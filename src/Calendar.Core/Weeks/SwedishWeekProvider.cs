using System.Globalization;
using Calendar.Core.Time;

namespace Calendar.Core.Weeks;

/// <summary>
/// Calculates the current week according to the Swedish standard (ISO 8601, SS-ISO 8601):
/// weeks start on Monday and week 1 is the week containing the first Thursday of the year.
/// </summary>
public sealed class SwedishWeekProvider(IClock clock) : IWeekProvider
{
    public WeekInfo GetCurrentWeek() => ForDate(SwedishTimeZone.ToSwedishDate(clock.UtcNow));

    /// <summary>Calculates the week for a given date in Sweden.</summary>
    public static WeekInfo ForDate(DateOnly date)
    {
        var dateTime = date.ToDateTime(TimeOnly.MinValue);
        var year = ISOWeek.GetYear(dateTime);
        var number = ISOWeek.GetWeekOfYear(dateTime);
        var monday = DateOnly.FromDateTime(ISOWeek.ToDateTime(year, number, DayOfWeek.Monday));

        return new WeekInfo(year, number, monday, date);
    }
}
