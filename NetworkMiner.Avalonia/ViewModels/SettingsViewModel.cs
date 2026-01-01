using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NetworkMiner.Services;

namespace NetworkMiner.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly AppSettings _settings;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCustomTimeZone))]
    private string selectedTimeZone;

    public bool IsCustomTimeZone => SelectedTimeZone == "Custom";

    [ObservableProperty]
    private int customUtcOffsetHours;

    [ObservableProperty]
    private int customUtcOffsetMinutes;

    [ObservableProperty]
    private string outputDirectory;

    [ObservableProperty]
    private byte maxVncFramesPerSecond;

    // Tab Visibility
    [ObservableProperty]
    private bool showHostsTab;

    [ObservableProperty]
    private bool showFilesTab;

    [ObservableProperty]
    private bool showImagesTab;

    [ObservableProperty]
    private bool showCredentialsTab;

    [ObservableProperty]
    private bool showSessionsTab;

    [ObservableProperty]
    private bool showDnsTab;

    [ObservableProperty]
    private bool showParametersTab;

    [ObservableProperty]
    private bool showKeywordsTab;

    [ObservableProperty]
    private bool showMessagesTab;

    [ObservableProperty]
    private bool showVoipTab;

    // Host Coloring
    [ObservableProperty]
    private string advertisementColorHex;

    [ObservableProperty]
    private string trackerColorHex;

    // Export Settings
    [ObservableProperty]
    private bool preserveLinesInCsvExport;

    // Column Settings
    [ObservableProperty]
    private bool autoResizeColumns;

    [ObservableProperty]
    private int columnMaxWidth;

    [ObservableProperty]
    private bool? checkForUpdatesOnStartup;

    // DNS Whitelist
    [ObservableProperty]
    private string dnsWhitelistPath;

    public int DnsWhitelistCount => DnsWhitelistService.Instance.WhitelistCount;

    public ObservableCollection<string> TimeZoneOptions { get; } = new()
    {
        "UTC",
        "Local",
        "Custom"
    };

    public ObservableCollection<int> UtcOffsetHoursOptions { get; } = new();
    public ObservableCollection<int> UtcOffsetMinutesOptions { get; } = new() { 0, 15, 30, 45 };

    public event EventHandler FolderDialogRequested;
    public event EventHandler DnsWhitelistDialogRequested;
    public event EventHandler SaveRequested;
    public event EventHandler CancelRequested;

    public SettingsViewModel()
    {
        _settings = AppSettings.Instance;

        // Initialize UTC offset hours options (-12 to +14)
        for (int i = -12; i <= 14; i++)
            UtcOffsetHoursOptions.Add(i);

        LoadFromSettings();
    }

    private void LoadFromSettings()
    {
        SelectedTimeZone = _settings.TimeZoneMode;
        CustomUtcOffsetHours = _settings.CustomUtcOffsetHours;
        CustomUtcOffsetMinutes = _settings.CustomUtcOffsetMinutes;
        OutputDirectory = _settings.OutputDirectory;
        MaxVncFramesPerSecond = _settings.MaxVncFramesPerSecond;

        ShowHostsTab = _settings.ShowHostsTab;
        ShowFilesTab = _settings.ShowFilesTab;
        ShowImagesTab = _settings.ShowImagesTab;
        ShowCredentialsTab = _settings.ShowCredentialsTab;
        ShowSessionsTab = _settings.ShowSessionsTab;
        ShowDnsTab = _settings.ShowDnsTab;
        ShowParametersTab = _settings.ShowParametersTab;
        ShowKeywordsTab = _settings.ShowKeywordsTab;
        ShowMessagesTab = _settings.ShowMessagesTab;
        ShowVoipTab = _settings.ShowVoipTab;

        AdvertisementColorHex = _settings.AdvertisementColorHex;
        TrackerColorHex = _settings.TrackerColorHex;

        PreserveLinesInCsvExport = _settings.PreserveLinesInCsvExport;
        AutoResizeColumns = _settings.AutoResizeColumns;
        ColumnMaxWidth = _settings.ColumnMaxWidth;
        CheckForUpdatesOnStartup = _settings.CheckForUpdatesOnStartup;

        DnsWhitelistPath = DnsWhitelistService.Instance.WhitelistPath;
    }

    [RelayCommand]
    private void BrowseOutputDirectory()
    {
        FolderDialogRequested?.Invoke(this, EventArgs.Empty);
    }

    public void SetOutputDirectory(string path)
    {
        if (!string.IsNullOrEmpty(path))
            OutputDirectory = path;
    }

    [RelayCommand]
    private void BrowseDnsWhitelist()
    {
        DnsWhitelistDialogRequested?.Invoke(this, EventArgs.Empty);
    }

    public void SetDnsWhitelistPath(string path)
    {
        if (!string.IsNullOrEmpty(path))
        {
            DnsWhitelistService.Instance.LoadFromFile(path);
            DnsWhitelistPath = path;
            OnPropertyChanged(nameof(DnsWhitelistCount));
        }
    }

    [RelayCommand]
    private void CreateSampleWhitelist()
    {
        DnsWhitelistService.Instance.CreateSampleWhitelistFile();
        DnsWhitelistPath = DnsWhitelistService.Instance.WhitelistPath;
        OnPropertyChanged(nameof(DnsWhitelistCount));
    }

    [RelayCommand]
    private void Save()
    {
        _settings.TimeZoneMode = SelectedTimeZone;
        _settings.CustomUtcOffsetHours = CustomUtcOffsetHours;
        _settings.CustomUtcOffsetMinutes = CustomUtcOffsetMinutes;
        _settings.OutputDirectory = OutputDirectory;
        _settings.MaxVncFramesPerSecond = MaxVncFramesPerSecond;

        _settings.ShowHostsTab = ShowHostsTab;
        _settings.ShowFilesTab = ShowFilesTab;
        _settings.ShowImagesTab = ShowImagesTab;
        _settings.ShowCredentialsTab = ShowCredentialsTab;
        _settings.ShowSessionsTab = ShowSessionsTab;
        _settings.ShowDnsTab = ShowDnsTab;
        _settings.ShowParametersTab = ShowParametersTab;
        _settings.ShowKeywordsTab = ShowKeywordsTab;
        _settings.ShowMessagesTab = ShowMessagesTab;
        _settings.ShowVoipTab = ShowVoipTab;

        _settings.AdvertisementColorHex = AdvertisementColorHex;
        _settings.TrackerColorHex = TrackerColorHex;

        _settings.PreserveLinesInCsvExport = PreserveLinesInCsvExport;
        _settings.AutoResizeColumns = AutoResizeColumns;
        _settings.ColumnMaxWidth = ColumnMaxWidth;
        _settings.CheckForUpdatesOnStartup = CheckForUpdatesOnStartup;

        _settings.Save();
        SaveRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void Cancel()
    {
        CancelRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void ResetToDefaults()
    {
        SelectedTimeZone = "UTC";
        CustomUtcOffsetHours = 0;
        CustomUtcOffsetMinutes = 0;
        MaxVncFramesPerSecond = 2;

        ShowHostsTab = true;
        ShowFilesTab = true;
        ShowImagesTab = true;
        ShowCredentialsTab = true;
        ShowSessionsTab = true;
        ShowDnsTab = true;
        ShowParametersTab = true;
        ShowKeywordsTab = true;
        ShowMessagesTab = true;
        ShowVoipTab = true;

        AdvertisementColorHex = "#FF0000";
        TrackerColorHex = "#0000FF";

        PreserveLinesInCsvExport = true;
        AutoResizeColumns = true;
        ColumnMaxWidth = 300;
        CheckForUpdatesOnStartup = null;
    }
}
