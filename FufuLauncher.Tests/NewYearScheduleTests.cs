using FufuLauncher.Contracts.Services;
using FufuLauncher.Services;
using Xunit;

public class NewYearScheduleTests
{
    [Theory]
    [InlineData(2024, 2, 10)]
    [InlineData(2025, 1, 29)]
    [InlineData(2026, 2, 17)]
    [InlineData(2027, 2, 6)]
    public void SpringFestivalUsesLocalLunarCalendar(int year, int month, int day)
    {
        var midnight = new DateTime(year, month, day);
        Assert.Null(NewYearSchedule.HolidayOn(midnight.AddTicks(-1)));
        Assert.Equal(NewYearHoliday.SpringFestival, NewYearSchedule.HolidayOn(midnight));
        Assert.Equal(NewYearHoliday.SpringFestival, NewYearSchedule.HolidayOn(midnight.AddDays(1).AddTicks(-1)));
        Assert.Null(NewYearSchedule.HolidayOn(midnight.AddDays(1)));
    }

    [Fact]
    public async Task MidnightRestartAndNextHolidayCountSeparately()
    {
        var settings = new MemorySettings();
        var shown = new List<NewYearHoliday>();
        bool Show(NewYearHoliday holiday) { shown.Add(holiday); return true; }
        var schedule = new NewYearSchedule(settings);
        var january = new DateTime(2027, 1, 1);
        await schedule.CheckAsync(january.AddTicks(-1), Show);
        Assert.Empty(shown);
        await schedule.CheckAsync(january, Show);
        await schedule.CheckAsync(january.AddHours(4), Show);
        schedule = new NewYearSchedule(settings);
        await schedule.CheckAsync(january.AddHours(18), Show);
        Assert.Equal(new[] { NewYearHoliday.JanuaryFirst }, shown);
        await schedule.CheckAsync(new DateTime(2027, 2, 6, 14, 30, 0), Show);
        await new NewYearSchedule(settings).CheckAsync(new DateTime(2027, 2, 6, 23, 0, 0), Show);
        await schedule.CheckAsync(january.AddYears(1), Show);
        Assert.Equal(new[] { NewYearHoliday.JanuaryFirst, NewYearHoliday.SpringFestival, NewYearHoliday.JanuaryFirst }, shown);
    }

    [Fact]
    public async Task HiddenWindowDoesNotConsumeGreeting()
    {
        var schedule = new NewYearSchedule(new MemorySettings());
        var midnight = new DateTime(2027, 1, 1);
        var count = 0;
        await schedule.CheckAsync(midnight, _ => false);
        await schedule.CheckAsync(midnight.AddHours(9), _ => { count++; return true; });
        await schedule.CheckAsync(midnight.AddHours(10), _ => { count++; return true; });
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task OrdinaryDaysAreSilentWithoutReadingOrWritingSettings()
    {
        var settings = new MemorySettings();
        var schedule = new NewYearSchedule(settings);
        await schedule.CheckAsync(new DateTime(2027, 1, 2), _ => throw new InvalidOperationException());
        await schedule.CheckAsync(new DateTime(2027, 8, 1), _ => throw new InvalidOperationException());
        Assert.Equal(0, settings.Reads);
        Assert.Empty(settings.Values);
    }

    private sealed class MemorySettings : ILocalSettingsService
    {
        public int Reads { get; private set; }
        public Dictionary<string, object?> Values { get; } = new();

        public Task<object?> ReadSettingAsync(string key)
        {
            Reads++;
            return Task.FromResult(Values.GetValueOrDefault(key));
        }

        public Task<bool> TrySaveSettingAsync<T>(string key, T value)
        {
            Values[key] = value;
            return Task.FromResult(true);
        }

        public void StartBackgroundLoad() => throw new NotSupportedException();
        public Task SaveSettingAsync<T>(string key, T value) => throw new NotSupportedException();
        public Task RemoveSettingAsync(string key) => throw new NotSupportedException();
        public Task<bool> InvalidateAndReloadAsync() => throw new NotSupportedException();
    }
}
