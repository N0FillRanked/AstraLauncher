using FufuLauncher.Models;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace FufuLauncher.Views;

public sealed partial class PlayTimePage : Page
{
    private readonly GamePlayTimeStore _store = App.GetService<GamePlayTimeStore>();
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(20) };
    private readonly Border[] _bars = new Border[PlayTimeWeek.DayCount];
    private readonly TextBlock[] _values = new TextBlock[PlayTimeWeek.DayCount];
    private readonly TextBlock[] _labels = new TextBlock[PlayTimeWeek.DayCount];
    private DateTime? _selectedMonday;

    public PlayTimePage()
    {
        InitializeComponent();
        for (var i = 0; i < PlayTimeWeek.DayCount; i++)
        {
            Chart.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var column = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom, HorizontalAlignment = HorizontalAlignment.Center };
            _values[i] = new TextBlock { FontSize = 13, TextAlignment = TextAlignment.Center, Margin = new Thickness(0,0,0,6) };
            _bars[i] = new Border { Width = 36, CornerRadius = new CornerRadius(10,10,2,2) };
            _labels[i] = new TextBlock { Height = 55, FontSize = 14, Padding = new Thickness(0,12,0,0), TextAlignment = TextAlignment.Center };
            column.Children.Add(_values[i]);
            column.Children.Add(_bars[i]);
            column.Children.Add(_labels[i]);
            Grid.SetColumn(column, i);
            Chart.Children.Add(column);
        }
        _timer.Tick += (_, _) => Refresh();
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        try { await _store.EnsureInitializedAsync(); }
        catch (Exception)
        {
            Hint.Text = "无法读取本地游玩记录，请重新打开统计页。";
            return;
        }
        if (!IsLoaded) return;
        Refresh();
        _timer.Start();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e) => _timer.Stop();

    private void PreviousWeek(object sender, RoutedEventArgs e)
    {
        _selectedMonday = (_selectedMonday ?? PlayTimeWeek.Monday(DateTime.Today)).AddDays(-PlayTimeWeek.DayCount);
        Refresh();
    }

    private void NextWeek(object sender, RoutedEventArgs e)
    {
        _selectedMonday = _selectedMonday?.AddDays(PlayTimeWeek.DayCount);
        Refresh();
    }

    private void CurrentWeek(object sender, RoutedEventArgs e)
    {
        _selectedMonday = null;
        Refresh();
    }

    private void Refresh()
    {
        var today = DateTime.Today;
        var current = PlayTimeWeek.Monday(today);
        if (_selectedMonday >= current) _selectedMonday = null;
        var monday = _selectedMonday ?? current;
        Previous.IsEnabled = monday >= DateTime.MinValue.AddDays(PlayTimeWeek.DayCount);
        Next.IsEnabled = monday < current;
        RangeLabel.Text = PlayTimeWeek.DateRange(monday);
        var days = PlayTimeWeek.Read(_store.GetDailyPlayTimeSnapshot(), monday, today);
        var peak = Math.Max(1, days.Max() ?? 0);
        var total = days.Sum() ?? 0;
        Total.Text = PlayTimeWeek.Format(total);
        ActiveDays.Text = $"游玩天数   {days.Count(d => d > 0)} / {days.Length} 天";
        PeakLabel.Text = total == 0 ? "" : $"单日最高   {PlayTimeWeek.Format(peak)}";
        EmptyState.Visibility = total == 0 ? Visibility.Visible : Visibility.Collapsed;
        Guides.Visibility = total == 0 ? Visibility.Collapsed : Visibility.Visible;
        Hint.Text = "仅显示本机记录的周一至周日游玩时间";
        for (var i = 0; i < days.Length; i++)
        {
            var date = monday.AddDays(i);
            var isToday = date == today;
            _labels[i].Text = "周" + "一二三四五六日"[i] + (isToday ? " · 今天" : "") + date.ToString("\nMM.dd");
            _labels[i].Opacity = days[i].HasValue ? 1 : 0.5;
            _values[i].Text = total == 0 ? "" : days[i] is long seconds ? PlayTimeWeek.Format(seconds) : "—";
            _bars[i].Background = (Brush)Resources[isToday ? "TodayFill" : "DayFill"];
            var value = days[i] ?? 0;
            _bars[i].Height = value == 0 ? 0 : Math.Max(3, 176.0 * value / peak);
        }
    }
}
