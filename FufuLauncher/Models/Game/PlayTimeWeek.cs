using System.Globalization;

namespace FufuLauncher.Models;

internal static class PlayTimeWeek
{
    public const int DayCount = 7;

    public static DateTime Monday(DateTime today) =>
        today.Date.AddDays(-(((int)today.DayOfWeek + DayCount - 1) % DayCount));

    public static string DateRange(DateTime monday)
    {
        var sunday = monday.AddDays(DayCount - 1);
        var endFormat = sunday.Year == monday.Year ? "MM.dd" : "yyyy.MM.dd";
        return $"{monday:yyyy.MM.dd} – {sunday.ToString(endFormat, CultureInfo.CurrentCulture)}";
    }

    public static long?[] Read(IReadOnlyDictionary<string, long> daily, DateTime monday, DateTime today)
    {
        var days = new long?[DayCount];
        for (var i = 0; i < days.Length; i++)
        {
            var date = monday.AddDays(i);
            if (date > today.Date) continue;
            daily.TryGetValue(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), out var seconds);
            days[i] = Math.Max(0, seconds);
        }
        return days;
    }

    public static string Format(long seconds) => seconds switch
    {
        0 => "0 分钟",
        < 60 => $"{seconds} 秒",
        < 3600 => $"{seconds / 60} 分钟",
        _ => $"{seconds / 3600} 小时 {seconds / 60 % 60} 分"
    };
}
