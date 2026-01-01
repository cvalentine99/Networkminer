using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NetworkMiner.Services;

public class AppSettings
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NetworkMiner",
        "settings.json");

    private static AppSettings? _instance;
    public static AppSettings Instance => _instance ??= Load();

    // Time Zone Settings
    public string TimeZoneMode { get; set; } = "UTC"; // "UTC", "Local", "Custom"
    public int CustomUtcOffsetHours { get; set; } = 0;
    public int CustomUtcOffsetMinutes { get; set; } = 0;

    // Output Settings
    public string OutputDirectory { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NetworkMiner");

    // VNC Settings
    public byte MaxVncFramesPerSecond { get; set; } = 2;

    // Tab Visibility
    public bool ShowHostsTab { get; set; } = true;
    public bool ShowFilesTab { get; set; } = true;
    public bool ShowImagesTab { get; set; } = true;
    public bool ShowCredentialsTab { get; set; } = true;
    public bool ShowSessionsTab { get; set; } = true;
    public bool ShowDnsTab { get; set; } = true;
    public bool ShowParametersTab { get; set; } = true;
    public bool ShowKeywordsTab { get; set; } = true;
    public bool ShowMessagesTab { get; set; } = true;
    public bool ShowVoipTab { get; set; } = true;

    // Host Coloring
    public string AdvertisementColorHex { get; set; } = "#FF0000"; // Red
    public string TrackerColorHex { get; set; } = "#0000FF"; // Blue

    // Export Settings
    public bool PreserveLinesInCsvExport { get; set; } = true;

    // Column Settings
    public bool AutoResizeColumns { get; set; } = true;
    public int ColumnMaxWidth { get; set; } = 300;

    // Update Check
    public bool? CheckForUpdatesOnStartup { get; set; } = null;

    // Theme Settings: "System", "Light", "Dark"
    public string ThemeMode { get; set; } = "System";

    // Recent Files
    public System.Collections.Generic.List<string> RecentFiles { get; set; } = new System.Collections.Generic.List<string>();

    // Advanced Capture Settings
    public int PcapOverIpPort { get; set; } = 57012;
    public int TzspPort { get; set; } = 37008;
    public string NamedPipeName { get; set; } = "NetworkMinerPipe";

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json);
                if (settings != null)
                {
                    _instance = settings;
                    return settings;
                }
            }
        }
        catch (Exception ex)
        {
            SharedUtils.Logger.Log($"Error loading settings: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
        }

        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            var directory = Path.GetDirectoryName(SettingsPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(SettingsPath, json);
        }
        catch (Exception ex)
        {
            SharedUtils.Logger.Log($"Error saving settings: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Error);
        }
    }

    public TimeZoneInfo GetTimeZone()
    {
        return TimeZoneMode switch
        {
            "Local" => TimeZoneInfo.Local,
            "Custom" => TimeZoneInfo.CreateCustomTimeZone(
                $"Custom UTC{(CustomUtcOffsetHours >= 0 ? "+" : "")}{CustomUtcOffsetHours}:{Math.Abs(CustomUtcOffsetMinutes):D2}",
                new TimeSpan(CustomUtcOffsetHours, CustomUtcOffsetMinutes, 0),
                "Custom",
                "Custom"),
            _ => TimeZoneInfo.Utc
        };
    }

    public string FormatTimestamp(DateTime timestamp)
    {
        var tz = GetTimeZone();
        var converted = TimeZoneInfo.ConvertTimeFromUtc(timestamp.ToUniversalTime(), tz);
        var offset = tz.GetUtcOffset(converted);
        var offsetStr = offset >= TimeSpan.Zero
            ? $"UTC+{offset.Hours:D2}:{offset.Minutes:D2}"
            : $"UTC{offset.Hours:D2}:{Math.Abs(offset.Minutes):D2}";
        return $"{converted:yyyy-MM-dd HH:mm:ss} {offsetStr}";
    }
}
