using System.Collections.ObjectModel;
using Calendar.Core.Formatting;
using Calendar.Core.Weeks;

namespace Calendar.App.ViewModels;

/// <summary>View model for the main window: what the character says and the days of the current week.</summary>
public sealed class MainViewModel : ObservableObject
{
    private readonly IWeekProvider _weekProvider;
    private DateOnly? _shownDate;
    private string _todayText = string.Empty;
    private string _weekText = string.Empty;
    private int _weekNumber;

    public MainViewModel(IWeekProvider weekProvider)
    {
        _weekProvider = weekProvider;
        Refresh();
    }

    /// <summary>Today's date, e.g. "måndag 7 december".</summary>
    public string TodayText
    {
        get => _todayText;
        private set => SetProperty(ref _todayText, value);
    }

    /// <summary>Week line, e.g. "och vi är i vecka 50!".</summary>
    public string WeekText
    {
        get => _weekText;
        private set => SetProperty(ref _weekText, value);
    }

    /// <summary>ISO week number, shown on the character's head.</summary>
    public int WeekNumber
    {
        get => _weekNumber;
        private set => SetProperty(ref _weekNumber, value);
    }

    public ObservableCollection<DayViewModel> Days { get; } = [];

    /// <summary>Reloads the current week. Does nothing if the date has not changed.</summary>
    public void Refresh()
    {
        var week = _weekProvider.GetCurrentWeek();
        if (week.Today == _shownDate)
        {
            return;
        }

        _shownDate = week.Today;
        TodayText = SwedishCalendarText.LongDate(week.Today);
        WeekText = SwedishCalendarText.WeekSentence(week);
        WeekNumber = week.Number;

        Days.Clear();
        foreach (var day in week.Days)
        {
            Days.Add(new DayViewModel(day, day == week.Today));
        }
    }
}
