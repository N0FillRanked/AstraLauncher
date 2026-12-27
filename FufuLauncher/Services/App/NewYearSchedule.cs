using System.Globalization;
using FufuLauncher.Contracts.Services;

namespace FufuLauncher.Services;

internal enum NewYearHoliday { JanuaryFirst, SpringFestival }

// Called on the window's UI thread. Keep the two celebrations independent across restarts.
internal sealed class NewYearSchedule(ILocalSettingsService settings)
{
    private DateTime? _checkedDay;
    private bool _checking;

    internal static NewYearHoliday? HolidayOn(DateTime localDate)
    {
        if (localDate is { Month: 1, Day: 1 }) return NewYearHoliday.JanuaryFirst;
        if (localDate.Month > 2) return null;

        var calendar = new ChineseLunisolarCalendar();
        if (localDate < calendar.MinSupportedDateTime || localDate > calendar.MaxSupportedDateTime)
            return null;
        return calendar.GetMonth(localDate) == 1 && calendar.GetDayOfMonth(localDate) == 1
            ? NewYearHoliday.SpringFestival : null;
    }

    public async Task CheckAsync(DateTime localNow, Func<NewYearHoliday, bool> tryShow)
    {
        var date = localNow.Date;
        if (_checkedDay == date || _checking) return;
        if (HolidayOn(date) is not { } holiday)
        {
            _checkedDay = date;
            return;
        }

        _checking = true;
        try
        {
            var key = $"Astra.NewYear.LastShown.{holiday}";
            var stamp = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (await settings.ReadSettingAsync(key) as string == stamp)
            {
                _checkedDay = date;
                return;
            }

            // Focus may have changed while reading the local database.
            if (!tryShow(holiday)) return;
            _checkedDay = date;
            await settings.TrySaveSettingAsync(key, stamp);
        }
        finally
        {
            _checking = false;
        }
    }
}
