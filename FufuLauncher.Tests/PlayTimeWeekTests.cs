using FufuLauncher.Models;
using Xunit;

public class PlayTimeWeekTests
{
    [Fact]
    public void SundayIncludesBothWeekendDaysAcrossYearBoundary()
    {
        var today = new DateTime(2026, 1, 4);
        var monday = PlayTimeWeek.Monday(today);
        Assert.Equal(new DateTime(2025, 12, 29), monday);
        Assert.Equal("2025.12.29 – 2026.01.04", PlayTimeWeek.DateRange(monday));
        var data = new Dictionary<string, long> {
            ["2025-12-28"] = 9999, ["2025-12-29"] = 80, ["2026-01-02"] = 900,
            ["2026-01-03"] = 4500, ["2026-01-04"] = 20, ["2026-01-05"] = 9999
        };
        var days = PlayTimeWeek.Read(data, monday, today);
        Assert.Equal(new long?[] {80, 0, 0, 0, 900, 4500, 20}, days);
        Assert.Equal(5500L, days.Sum());
        Assert.Equal(4500L, days.Max());
        Assert.Equal(4, days.Count(day => day > 0));
    }

    [Fact]
    public void SaturdayLeavesSundayPendingUntilItArrives()
    {
        var saturday = new DateTime(2026, 1, 10, 23, 59, 59);
        var monday = PlayTimeWeek.Monday(saturday);
        Assert.Equal("2026.01.05 – 01.11", PlayTimeWeek.DateRange(monday));
        var data = new Dictionary<string, long> { ["2026-01-10"] = 3600, ["2026-01-11"] = 1800 };
        Assert.Equal(new long?[] {0, 0, 0, 0, 0, 3600, null}, PlayTimeWeek.Read(data, monday, saturday));
        var nextMonday = new DateTime(2026, 1, 12);
        Assert.Equal(new long?[] {0, 0, 0, 0, 0, 3600, 1800}, PlayTimeWeek.Read(data, monday, nextMonday));
        Assert.Equal(nextMonday, PlayTimeWeek.Monday(nextMonday));
    }

    [Fact]
    public void AllSevenDaysAreOrderedFromMondayToSunday()
    {
        var monday = new DateTime(2026, 6, 1);
        var data = Enumerable.Range(1, 7).ToDictionary(i => $"2026-06-{i:00}", i => (long)i);
        var days = PlayTimeWeek.Read(data, monday, monday.AddDays(6));
        Assert.Equal(new long?[] {1, 2, 3, 4, 5, 6, 7}, days);
    }

    [Fact]
    public void EmptyMondayDistinguishesFutureFromZero()
    {
        var today = new DateTime(2026, 1, 5);
        Assert.Equal(today, PlayTimeWeek.Monday(today));
        Assert.Equal(new long?[] {0, null, null, null, null, null, null},
            PlayTimeWeek.Read(new Dictionary<string, long>(), today, today));
    }

    [Theory]
    [InlineData(0, "0 分钟")]
    [InlineData(20, "20 秒")]
    [InlineData(60, "1 分钟")]
    [InlineData(3660, "1 小时 1 分")]
    [InlineData(90000, "25 小时 0 分")]
    public void DurationUsesTotalHours(long seconds, string expected) =>
        Assert.Equal(expected, PlayTimeWeek.Format(seconds));
}
