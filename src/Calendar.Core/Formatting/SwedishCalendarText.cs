using System.Globalization;
using Calendar.Core.Weeks;

namespace Calendar.Core.Formatting;

/// <summary>Swedish texts for dates and weeks, as shown in the app.</summary>
public static class SwedishCalendarText
{
    private static readonly CultureInfo Swedish = CultureInfo.GetCultureInfo("sv-SE");

    /// <summary>Full date in lower case, e.g. "måndag 7 december".</summary>
    public static string LongDate(DateOnly date) => date.ToString("dddd d MMMM", Swedish);

    /// <summary>Sentence about the week, e.g. "och vi är i vecka 50!".</summary>
    public static string WeekSentence(WeekInfo week) => $"och vi är i vecka {week.Number}!";

    /// <summary>Capitalized three-letter day name, e.g. "Mån".</summary>
    public static string ShortDayName(DateOnly date)
    {
        var name = date.ToString("dddd", Swedish);
        return char.ToUpper(name[0], Swedish) + name[1..3];
    }
}
