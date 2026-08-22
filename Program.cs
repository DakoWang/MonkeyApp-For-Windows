namespace TaskbarDataDemo;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var application = new System.Windows.Application
        {
            ShutdownMode = System.Windows.ShutdownMode.OnMainWindowClose
        };

        WorkdaySettings settings;
        try
        {
            settings = WorkdaySettings.Load();
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.Message);
            System.Windows.MessageBox.Show(
                exception.Message,
                "Taskbar Data Demo",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error
            );
            return;
        }

        Console.CancelKeyPress += (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            application.Dispatcher.BeginInvoke(() => application.Shutdown());
        };

        application.Run(new TaskbarDataWindow(settings));
    }
}
