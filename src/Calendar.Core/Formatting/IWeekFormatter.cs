using Calendar.Core.Weeks;

namespace Calendar.Core.Formatting;

public interface IWeekFormatter
{
    string Format(WeekInfo week);
}
