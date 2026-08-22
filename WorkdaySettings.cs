using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows.Media;

namespace TaskbarDataDemo;

internal sealed record WorkdaySettings(
    TimeOnly WorkStart,
    TimeOnly WorkEnd,
    decimal DailySalary,
    Color TextColor
)
{
    private const string ConfigurationFileName = "config.json";

    internal static WorkdaySettings Load()
    {
        var configurationPath = Path.Combine(AppContext.BaseDirectory, ConfigurationFileName);
        if (!File.Exists(configurationPath))
        {
            throw new InvalidOperationException($"Configuration file was not found: {configurationPath}");
        }

        var source = JsonSerializer.Deserialize<ConfigurationFile>(
            File.ReadAllText(configurationPath),
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        ) ?? throw new InvalidOperationException("Configuration file is empty or invalid.");

        if (!TimeOnly.TryParseExact(
                source.WorkStart,
                "HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var workStart
            ))
        {
            throw new InvalidOperationException("workStart must use the HH:mm format.");
        }

        if (!TimeOnly.TryParseExact(
                source.WorkEnd,
                "HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var workEnd
            ))
        {
            throw new InvalidOperationException("workEnd must use the HH:mm format.");
        }

        if (workEnd <= workStart)
        {
            throw new InvalidOperationException("workEnd must be later than workStart.");
        }

        if (source.DailySalary < 0)
        {
            throw new InvalidOperationException("dailySalary must be zero or greater.");
        }

        Color textColor;
        try
        {
            textColor = ColorConverter.ConvertFromString(source.TextColor) is Color color
                ? color
                : throw new InvalidOperationException();
        }
        catch (Exception)
        {
            throw new InvalidOperationException("textColor must be a valid color, for example #FFFFFF.");
        }

        return new WorkdaySettings(workStart, workEnd, source.DailySalary, textColor);
    }

    private sealed class ConfigurationFile
    {
        public string? WorkStart { get; init; }

        public string? WorkEnd { get; init; }

        public decimal DailySalary { get; init; }

        public string? TextColor { get; init; }
    }
}
