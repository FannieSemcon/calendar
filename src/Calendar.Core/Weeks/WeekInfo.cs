namespace Calendar.Core.Weeks;

/// <summary>
/// An ISO 8601 week (Monday–Sunday), as weeks are counted in Sweden.
/// </summary>
/// <param name="Year">ISO week-based year (may differ from the calendar year around New Year).</param>
/// <param name="Number">Week number 1–53.</param>
/// <param name="Monday">First day of the week.</param>
/// <param name="Today">Today's date in Sweden.</param>
public sealed record WeekInfo(int Year, int Number, DateOnly Monday, DateOnly Today)
{
    public DateOnly Sunday => Monday.AddDays(6);

    /// <summary>The seven days of the week, Monday first.</summary>
    public IEnumerable<DateOnly> Days => Enumerable.Range(0, 7).Select(Monday.AddDays);
}
