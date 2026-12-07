namespace Calendar.Core.Time;

/// <summary>
/// Resolves the Swedish time zone (CET/CEST) regardless of operating system.
/// </summary>
public static class SwedishTimeZone
{
    private const string IanaId = "Europe/Stockholm";
    private const string WindowsId = "W. Europe Standard Time";

    private static readonly Lazy<TimeZoneInfo> Instance = new(Resolve);

    public static TimeZoneInfo Value => Instance.Value;

    /// <summary>Converts a UTC point in time to the local date in Sweden.</summary>
    public static DateOnly ToSwedishDate(DateTimeOffset utc) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utc, Value).DateTime);

    private static TimeZoneInfo Resolve()
    {
        if (TimeZoneInfo.TryFindSystemTimeZoneById(IanaId, out var zone))
        {
            return zone;
        }

        return TimeZoneInfo.FindSystemTimeZoneById(WindowsId);
    }
}
