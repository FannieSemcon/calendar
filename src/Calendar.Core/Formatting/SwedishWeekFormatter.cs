using System.Globalization;
using System.Text;
using Calendar.Core.Weeks;

namespace Calendar.Core.Formatting;

/// <summary>Formats a week as Swedish text.</summary>
public sealed class SwedishWeekFormatter : IWeekFormatter
{
    private static readonly CultureInfo Swedish = CultureInfo.GetCultureInfo("sv-SE");

    public string Format(WeekInfo week)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Vecka {week.Number}, {week.Year}");
        sb.AppendLine($"{FormatDate(week.Monday)} – {FormatDate(week.Sunday)}");
        sb.AppendLine();

        foreach (var day in week.Days)
        {
            var marker = day == week.Today ? "  <-- idag" : string.Empty;
            var dayName = Capitalize(day.ToString("dddd", Swedish));
            sb.AppendLine($"{dayName,-8} {FormatDate(day)}{marker}");
        }

        return sb.ToString();
    }

    private static string FormatDate(DateOnly date) => date.ToString("d MMM yyyy", Swedish);

    private static string Capitalize(string text) =>
        string.IsNullOrEmpty(text) ? text : char.ToUpper(text[0], Swedish) + text[1..];
}
