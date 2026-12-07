using Calendar.Core.Formatting;
using Calendar.Core.Weeks;

namespace Calendar.Core.Tests;

public class SwedishCalendarTextTests
{
    [Theory]
    [InlineData(2026, 12, 7, "måndag 7 december")]
    [InlineData(2026, 6, 20, "lördag 20 juni")]
    [InlineData(2027, 1, 1, "fredag 1 januari")]
    public void LongDate_IsSwedish(int y, int m, int d, string expected)
    {
        Assert.Equal(expected, SwedishCalendarText.LongDate(new DateOnly(y, m, d)));
    }

    [Fact]
    public void WeekSentence_ContainsWeekNumber()
    {
        var week = SwedishWeekProvider.ForDate(new DateOnly(2026, 12, 7));

        Assert.Equal("och vi är i vecka 50!", SwedishCalendarText.WeekSentence(week));
    }

    [Fact]
    public void ShortDayName_ListsWholeWeekInSwedish()
    {
        var week = SwedishWeekProvider.ForDate(new DateOnly(2026, 12, 7));

        var names = week.Days.Select(SwedishCalendarText.ShortDayName);

        Assert.Equal(["Mån", "Tis", "Ons", "Tor", "Fre", "Lör", "Sön"], names);
    }
}
