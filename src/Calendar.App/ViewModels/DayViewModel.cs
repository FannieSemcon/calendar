using System.Globalization;
using Calendar.Core.Formatting;

namespace Calendar.App.ViewModels;

/// <summary>One day in the week strip.</summary>
public sealed class DayViewModel(DateOnly date, bool isToday)
{
    /// <summary>Short Swedish day name, e.g. "Mån".</summary>
    public string ShortName { get; } = SwedishCalendarText.ShortDayName(date);

    public string DayNumber { get; } = date.Day.ToString(CultureInfo.InvariantCulture);

    /// <summary>0 = Monday ... 6 = Sunday. Used by the view to pick a pastel colour.</summary>
    public int DayIndex { get; } = ((int)date.DayOfWeek + 6) % 7;

    public bool IsToday { get; } = isToday;
}
