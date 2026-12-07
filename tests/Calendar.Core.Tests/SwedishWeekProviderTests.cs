using Calendar.Core.Weeks;

namespace Calendar.Core.Tests;

public class SwedishWeekProviderTests
{
    [Theory]
    [InlineData(2026, 12, 7, 2026, 50)]  // regular Monday
    [InlineData(2026, 12, 13, 2026, 50)] // Sunday belongs to the same week
    [InlineData(2027, 1, 1, 2026, 53)]   // New Year's Day 2027 falls in week 53 of 2026
    [InlineData(2024, 12, 30, 2025, 1)]  // late December can belong to week 1 of next year
    [InlineData(2021, 1, 3, 2020, 53)]
    [InlineData(2025, 1, 1, 2025, 1)]
    public void ForDate_ReturnsIsoWeek(int y, int m, int d, int expectedYear, int expectedWeek)
    {
        var week = SwedishWeekProvider.ForDate(new DateOnly(y, m, d));

        Assert.Equal(expectedYear, week.Year);
        Assert.Equal(expectedWeek, week.Number);
    }

    [Fact]
    public void ForDate_WeekStartsOnMondayAndEndsOnSunday()
    {
        var week = SwedishWeekProvider.ForDate(new DateOnly(2026, 12, 10));

        Assert.Equal(new DateOnly(2026, 12, 7), week.Monday);
        Assert.Equal(new DateOnly(2026, 12, 13), week.Sunday);
        Assert.Equal(DayOfWeek.Monday, week.Monday.DayOfWeek);
        Assert.Equal(7, week.Days.Count());
    }

    [Fact]
    public void GetCurrentWeek_UsesSwedishTime_NotUtc()
    {
        // Sunday 23:30 UTC = Monday 00:30 in Sweden (winter time, UTC+1) => new week.
        var clock = new FakeClock(new DateTimeOffset(2026, 12, 13, 23, 30, 0, TimeSpan.Zero));

        var week = new SwedishWeekProvider(clock).GetCurrentWeek();

        Assert.Equal(51, week.Number);
        Assert.Equal(new DateOnly(2026, 12, 14), week.Today);
    }

    [Fact]
    public void GetCurrentWeek_HandlesSummerTime()
    {
        // Sunday 22:30 UTC = Monday 00:30 in Sweden (summer time, UTC+2).
        var clock = new FakeClock(new DateTimeOffset(2026, 6, 14, 22, 30, 0, TimeSpan.Zero));

        var week = new SwedishWeekProvider(clock).GetCurrentWeek();

        Assert.Equal(new DateOnly(2026, 6, 15), week.Today);
        Assert.Equal(25, week.Number);
    }
}
