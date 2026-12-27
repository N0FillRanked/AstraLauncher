using FufuLauncher.Services;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace FufuLauncher.Controls;

public sealed partial class NewYearGreeting : UserControl
{
    public NewYearGreeting() => InitializeComponent();

    internal void Show(int year, NewYearHoliday holiday, bool animate)
    {
        Occasion.Text = holiday == NewYearHoliday.SpringFestival
            ? $"{year}  ·  正月初一" : $"{year}  ·  元旦";
        var entrance = (Storyboard)Card.Resources["Celebrate"];
        if (!animate) entrance.Children.Clear();
        entrance.Duration = new Microsoft.UI.Xaml.Duration(TimeSpan.FromSeconds(6));
        entrance.Completed += (_, _) =>
        {
            if (Parent is Panel host) host.Children.Remove(this);
        };
        entrance.Begin();
    }
}
