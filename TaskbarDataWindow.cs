using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using System.Globalization;

namespace TaskbarDataDemo;

internal sealed class TaskbarDataWindow : Window
{
    private const double InitialDisplayWidth = 220;
    private const double DisplayHeight = 30;
    private readonly TextBlock clockText;
    private readonly DispatcherTimer clockTimer;
    private readonly DispatcherTimer positionTimer;
    private readonly WorkdaySettings settings;

    public TaskbarDataWindow(WorkdaySettings settings)
    {
        this.settings = settings;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        Focusable = false;
        Height = DisplayHeight;
        ResizeMode = ResizeMode.NoResize;
        ShowActivated = false;
        ShowInTaskbar = false;
        Topmost = true;
        Width = InitialDisplayWidth;
        WindowStartupLocation = WindowStartupLocation.Manual;
        WindowStyle = WindowStyle.None;

        clockText = new TextBlock
        {
            FontFamily = new FontFamily("Segoe UI"),
            FontSize = 12,
            Foreground = new SolidColorBrush(settings.TextColor),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(2, 0, 2, 0),
            TextAlignment = TextAlignment.Right,
            TextTrimming = TextTrimming.None,
            TextWrapping = TextWrapping.NoWrap,
            VerticalAlignment = VerticalAlignment.Center
        };

        Content = new Grid
        {
            Children =
            {
                clockText
            }
        };

        var contextMenu = new ContextMenu();
        contextMenu.Items.Add(CreateMenuItem("Refresh position", PositionInTaskbar));
        contextMenu.Items.Add(CreateMenuItem("Exit", Close));
        ContextMenu = contextMenu;

        clockTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(250)
        };
        clockTimer.Tick += (_, _) => UpdateClock();

        positionTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(1500)
        };
        positionTimer.Tick += (_, _) => PositionInTaskbar();

        SourceInitialized += (_, _) => PositionInTaskbar();
        Loaded += (_, _) =>
        {
            UpdateClock();
            clockTimer.Start();
            positionTimer.Start();
        };
        Closed += (_, _) =>
        {
            clockTimer.Stop();
            positionTimer.Stop();
            contextMenu.IsOpen = false;
        };
    }

    private static MenuItem CreateMenuItem(string header, Action action)
    {
        var menuItem = new MenuItem
        {
            Header = header
        };
        menuItem.Click += (_, _) => action();
        return menuItem;
    }

    private void PositionInTaskbar()
    {
        var handle = new WindowInteropHelper(this).Handle;
        NativeMethods.TryPositionLeftOfNotificationArea(handle);
    }

    private void UpdateClock()
    {
        var now = DateTime.Now;
        var workStart = now.Date.Add(settings.WorkStart.ToTimeSpan());
        var workEnd = now.Date.Add(settings.WorkEnd.ToTimeSpan());
        var scheduledDuration = workEnd - workStart;
        var elapsed = now <= workStart
            ? TimeSpan.Zero
            : now >= workEnd
                ? scheduledDuration
                : now - workStart;
        var remaining = now >= workEnd
            ? TimeSpan.Zero
            : workEnd - now;
        var progress = elapsed.TotalSeconds / scheduledDuration.TotalSeconds;
        var earned = settings.DailySalary * (decimal)progress;

        clockText.Text = string.Create(
            CultureInfo.InvariantCulture,
            $"{remaining:hh\\:mm\\:ss} | {progress * 100:F2}% | \u00A5{earned:F2}"
        );

        clockText.Measure(new Size(double.PositiveInfinity, DisplayHeight));
        var requiredWidth = Math.Ceiling(clockText.DesiredSize.Width) + 4;
        if (Math.Abs(Width - requiredWidth) > 0.5)
        {
            Width = requiredWidth;
            PositionInTaskbar();
        }
    }
}
