using System.Text;
using Calendar.Core.Formatting;
using Calendar.Core.Time;
using Calendar.Core.Weeks;

namespace Calendar.App;

internal static class Program
{
    private static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            IWeekProvider weekProvider = new SwedishWeekProvider(new SystemClock());
            IWeekFormatter formatter = new SwedishWeekFormatter();

            Console.WriteLine(formatter.Format(weekProvider.GetCurrentWeek()));
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Ett fel uppstod: {ex.Message}");
            return 1;
        }
    }
}
