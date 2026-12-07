namespace Calendar.Core.Weeks;

public interface IWeekProvider
{
    /// <summary>Returns the current week according to Swedish time.</summary>
    WeekInfo GetCurrentWeek();
}
