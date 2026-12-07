using Calendar.Core.Formatting;
using Calendar.Core.Weeks;

namespace Calendar.Core.Tests;

public class SwedishWeekFormatterTests
{
    private readonly SwedishWeekFormatter _formatter = new();

    [Fact]
    public void Format_ContainsWeekHeader()
    {
        var text = _formatter.Format(SwedishWeekProvider.ForDate(new DateOnly(2026, 12, 7)));

        Assert.StartsWith("Vecka 50, 2026", text);
    }

    [Fact]
    public void Format_ListsAllDaysInSwedish()
    {
        var text = _formatter.Format(SwedishWeekProvider.ForDate(new DateOnly(2026, 12, 7)));

        foreach (var day in new[] { "Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag", "Lördag", "Söndag" })
        {
            Assert.Contains(day, text);
        }
    }

    [Fact]
    public void Format_MarksToday()
    {
        var text = _formatter.Format(SwedishWeekProvider.ForDate(new DateOnly(2026, 12, 9)));

        var todayLine = text.Split('\n').Single(l => l.Contains("idag"));
        Assert.StartsWith("Onsdag", todayLine);
    }
}
