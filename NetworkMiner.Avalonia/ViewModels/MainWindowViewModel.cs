using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NetworkMiner.Services;

namespace NetworkMiner.ViewModels;

public partial class MainWindowViewModel : ViewModelBase, IDisposable
{
    private bool disposed;

    // Services
    private PcapOverIpReceiver _pcapOverIpReceiver;
    private TzspReceiver _tzspReceiver;
    private NamedPipeReader _namedPipeReader;
    private readonly JA4DatabaseService _ja4Service = new();
    private System.Threading.CancellationTokenSource _serviceCts;

    public event EventHandler? FileDialogRequested;
    public event EventHandler? FolderDialogRequested;
    public event EventHandler? AboutDialogRequested;
    public event EventHandler? SettingsDialogRequested;
    public event EventHandler<ExportRequestEventArgs>? ExportRequested;
    public event EventHandler? FocusFilterRequested;
    public event EventHandler? GoToHostRequested;
    public event EventHandler? ExpandAllHostsRequested;
    public event EventHandler? CollapseAllHostsRequested;
    public event EventHandler<string>? InputDialogRequested;
    [ObservableProperty]
    private string statusText = "Ready";

    [ObservableProperty]
    private int hostCount;

    [ObservableProperty]
    private int fileCount;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private bool isCapturing;

    [ObservableProperty]
    private bool canStartCapture = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsWirelessAdapterSelected))]
    private string selectedAdapter = string.Empty;

    [ObservableProperty]
    private bool monitorModeEnabled;

    // Track the active monitor interface for cleanup
    private string activeMonitorInterface;

    // Check if selected adapter is wireless (shows monitor mode option)
    public bool IsWirelessAdapterSelected
    {
        get
        {
            if (string.IsNullOrEmpty(SelectedAdapter))
                return false;

            // Get the adapter object to check if it's wireless
            var adapters = NetworkWrapper.PcapAdapter.GetAdapters();
            foreach (var adapter in adapters)
            {
                if (adapter.ToString() == SelectedAdapter)
                    return adapter.IsWirelessAdapter();
            }
            return false;
        }
    }

    // Filter help text for tooltips
    public static string FilterHelpText => FilterService.GetFilterHelpText();

    // Filters with property change notifications for filtered views
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredHosts))]
    private string hostFilter = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredFiles))]
    private string fileFilter = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredImages))]
    private string imageFilter = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredCredentials))]
    private string credentialFilter = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredSessions))]
    private string sessionFilter = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredDnsRecords))]
    private string dnsFilter = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredDnsRecords))]
    private bool hideWhitelistedDns = false;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredDnsRecords))]
    private bool showOnlyNonWhitelisted = false;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredParameters))]
    private string parameterFilter = string.Empty;

    [ObservableProperty]
    private string keywordSearch = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredMessages))]
    private string messageFilter = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredVoipCalls))]
    private string voipFilter = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredBrowsers))]
    private string browserFilter = string.Empty;

    [ObservableProperty]
    private int bufferUsagePercent = 0;

    [ObservableProperty]
    private string selectedHostSort = "IP Address";

    [ObservableProperty]
    private CaseFileItem? selectedCaseFile;

    [ObservableProperty]
    private FileItem? selectedFile;

    [ObservableProperty]
    private ParameterItem? selectedParameter;

    // Filtered collection views with CIDR and regex support
    public IEnumerable<HostNode> FilteredHosts =>
        string.IsNullOrEmpty(HostFilter) ? Hosts :
        FilterService.Filter(Hosts, HostFilter, h => h.DisplayName, h => h.Hostname, h => h.Details, h => h.GeoSummary, h => h.Ja4Fingerprint);

    public IEnumerable<FileItem> FilteredFiles =>
        string.IsNullOrEmpty(FileFilter) ? Files :
        FilterService.Filter(Files, FileFilter, f => f.Filename, f => f.SourceHost, f => f.DestinationHost, f => f.Protocol);

    public IEnumerable<ImageItem> FilteredImages =>
        string.IsNullOrEmpty(ImageFilter) ? Images :
        FilterService.Filter(Images, ImageFilter, i => i.Filename);

    public IEnumerable<CredentialItem> FilteredCredentials =>
        string.IsNullOrEmpty(CredentialFilter) ? Credentials :
        FilterService.Filter(Credentials, CredentialFilter, c => c.Server, c => c.Client, c => c.Username, c => c.Protocol);

    public IEnumerable<SessionItem> FilteredSessions =>
        string.IsNullOrEmpty(SessionFilter) ? Sessions :
        FilterService.Filter(Sessions, SessionFilter, s => s.Client, s => s.Server, s => s.ServerHostname, s => s.Protocol);

    public IEnumerable<DnsRecord> FilteredDnsRecords
    {
        get
        {
            IEnumerable<DnsRecord> result = DnsRecords;

            // Apply text/CIDR/regex filter
            if (!string.IsNullOrEmpty(DnsFilter))
                result = FilterService.Filter(result, DnsFilter, d => d.Query, d => d.Answer, d => d.Client, d => d.Server);

            // Apply whitelist filter
            if (ShowOnlyNonWhitelisted)
                result = result.Where(d => !d.IsWhitelisted);
            else if (HideWhitelistedDns)
                result = result.Where(d => !d.IsWhitelisted);

            return result;
        }
    }

    public int NonWhitelistedDnsCount => DnsRecords.Count(d => !d.IsWhitelisted);
    public int WhitelistedDnsCount => DnsRecords.Count(d => d.IsWhitelisted);

    public IEnumerable<ParameterItem> FilteredParameters =>
        string.IsNullOrEmpty(ParameterFilter) ? Parameters :
        FilterService.Filter(Parameters, ParameterFilter, p => p.Name, p => p.Value, p => p.SourceHost, p => p.DestinationHost);

    public IEnumerable<MessageItem> FilteredMessages =>
        string.IsNullOrEmpty(MessageFilter) ? Messages :
        FilterService.Filter(Messages, MessageFilter, m => m.From, m => m.To, m => m.Subject, m => m.Protocol);

    public IEnumerable<VoipCallItem> FilteredVoipCalls =>
        string.IsNullOrEmpty(VoipFilter) ? VoipCalls :
        FilterService.Filter(VoipCalls, VoipFilter, v => v.From, v => v.To, v => v.SourceHost, v => v.DestinationHost);

    public IEnumerable<BrowserItem> FilteredBrowsers =>
        string.IsNullOrEmpty(BrowserFilter) ? Browsers :
        FilterService.Filter(Browsers, BrowserFilter, b => b.ClientHost, b => b.ServerHost, b => b.Url, b => b.UserAgent);

    [ObservableProperty]
    private string selectedImageSize = "Medium";

    // Collections
    public ObservableCollection<string> NetworkAdapters { get; } = new();
    public ObservableCollection<string> RecentFiles { get; } = new();
    public ObservableCollection<string> ImageSizeOptions { get; } = new() { "Small", "Medium", "Large" };
    public ObservableCollection<HostNode> Hosts { get; } = new();
    public ObservableCollection<FileItem> Files { get; } = new();
    public ObservableCollection<ImageItem> Images { get; } = new();
    public ObservableCollection<CredentialItem> Credentials { get; } = new();
    public ObservableCollection<SessionItem> Sessions { get; } = new();
    public ObservableCollection<DnsRecord> DnsRecords { get; } = new();
    public ObservableCollection<ParameterItem> Parameters { get; } = new();
    public ObservableCollection<KeywordMatch> KeywordMatches { get; } = new();
    public ObservableCollection<MessageItem> Messages { get; } = new();
    public ObservableCollection<VoipCallItem> VoipCalls { get; } = new();
    public ObservableCollection<BrowserItem> Browsers { get; } = new();
    public ObservableCollection<CaseFileItem> CaseFiles { get; } = new();

    // Host sorting options
    public ObservableCollection<string> HostSortOptions { get; } = new()
    {
        "IP Address",
        "Hostname",
        "MAC Address",
        "Sent Packets",
        "Received Packets",
        "Sent Bytes",
        "Received Bytes",
        "Open TCP Ports",
        "Operating System",
        "TTL Distance"
    };

    /// <summary>
    /// Active keywords being searched for in packet payloads.
    /// </summary>
    public ObservableCollection<string> SearchKeywords { get; } = new();

    public byte MaxVncFramesPerSecond => 2;

    private PacketController? controller;

    public MainWindowViewModel()
    {
        LoadNetworkAdapters();
        LoadRecentFiles();
        InitializeServicesAsync();
    }

    private async void InitializeServicesAsync()
    {
        _serviceCts = new System.Threading.CancellationTokenSource();

        // Initialize JA4 database in background
        _ja4Service.StatusChanged += (s, msg) => StatusText = msg;
        _ja4Service.ErrorOccurred += (s, ex) => StatusText = $"JA4 Error: {ex.Message}";

        try
        {
            await _ja4Service.InitializeAsync(_serviceCts.Token);
        }
        catch (Exception ex)
        {
            StatusText = $"JA4 initialization failed: {ex.Message}";
        }
    }

    private void LoadRecentFiles()
    {
        RecentFiles.Clear();
        foreach (var file in Services.AppSettings.Instance.RecentFiles)
        {
            RecentFiles.Add(file);
        }
    }

    private void AddToRecentFiles(string filePath)
    {
        var settings = Services.AppSettings.Instance;
        
        // Remove if exists to move to top
        if (settings.RecentFiles.Contains(filePath))
            settings.RecentFiles.Remove(filePath);
            
        settings.RecentFiles.Insert(0, filePath);
        
        // Limit to 10
        while (settings.RecentFiles.Count > 10)
            settings.RecentFiles.RemoveAt(settings.RecentFiles.Count - 1);
            
        settings.Save();
        LoadRecentFiles();
    }

    public void AttachController(PacketController packetController)
    {
        this.controller = packetController;
    }

    private void LoadNetworkAdapters()
    {
        try
        {
            var adapters = NetworkWrapper.PcapAdapter.GetAdapters();
            foreach (var adapter in adapters)
            {
                NetworkAdapters.Add(adapter.ToString());
            }
        }
        catch (Exception ex)
        {
            StatusText = "Error loading adapters: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task OpenRecentFile(string filePath)
    {
        if (System.IO.File.Exists(filePath))
        {
            await LoadPcapFile(filePath);
        }
        else
        {
            StatusText = $"File not found: {filePath}";
            Services.AppSettings.Instance.RecentFiles.Remove(filePath);
            Services.AppSettings.Instance.Save();
            LoadRecentFiles();
        }
    }

    [RelayCommand]
    private void OpenFile()
    {
        FileDialogRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void OpenFolder()
    {
        FolderDialogRequested?.Invoke(this, EventArgs.Empty);
    }

    public async Task LoadPcapFolder(string folderPath)
    {
        var pcapExtensions = new[] { ".pcap", ".pcapng", ".cap", ".eth", ".dmp" };
        var files = Directory.EnumerateFiles(folderPath)
            .Where(f => pcapExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .OrderBy(f => f)
            .ToList();

        if (files.Count == 0)
        {
            StatusText = "No capture files found in folder";
            return;
        }

        StatusText = $"Loading {files.Count} capture files...";
        foreach (var file in files)
        {
            await LoadPcapFile(file);
        }
        StatusText = $"Loaded {files.Count} capture files";
    }

    [RelayCommand]
    private void Exit()
    {
        // Use proper Avalonia shutdown instead of Environment.Exit
        // This ensures Dispose methods are called and resources are cleaned up properly
        Dispose();

        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
        {
            lifetime.Shutdown(0);
        }
        else
        {
            // Fallback for non-desktop platforms or if lifetime is not available
            Environment.Exit(0);
        }
    }

    [RelayCommand]
    private void ClearGui()
    {
        Hosts.Clear();
        Files.Clear();
        Images.Clear();
        Credentials.Clear();
        Sessions.Clear();
        DnsRecords.Clear();
        Parameters.Clear();
        KeywordMatches.Clear();
        Messages.Clear();
        VoipCalls.Clear();
        Browsers.Clear();
        HostCount = 0;
        FileCount = 0;
        StatusText = "GUI cleared";
    }

    [RelayCommand]
    private void Settings()
    {
        SettingsDialogRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void About()
    {
        AboutDialogRequested?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler<UpdateAvailableEventArgs>? UpdateAvailableRequested;

    [RelayCommand]
    private async Task CheckUpdates()
    {
        StatusText = "Checking for updates...";
        try
        {
            var currentVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version ?? new Version(3, 0, 0);
            var result = await Services.UpdateService.Instance.CheckForUpdatesAsync(currentVersion);

            if (result.error != null)
            {
                StatusText = $"Update check failed: {result.error}";
            }
            else if (result.hasUpdate)
            {
                StatusText = $"New version available: {result.latestVersion}";
                UpdateAvailableRequested?.Invoke(this, new UpdateAvailableEventArgs(result.latestVersion, result.downloadUrl, result.releasePost));
            }
            else
            {
                StatusText = "You are running the latest version.";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Update check error: {ex.Message}";
        }
    }

    [RelayCommand]
    private void OnlineHelp()
    {
        SharedUtils.SystemHelper.TryOpenWebsite("https://www.netresec.com/?page=NetworkMiner");
    }

    // Theme Commands
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSystemTheme))]
    [NotifyPropertyChangedFor(nameof(IsLightTheme))]
    [NotifyPropertyChangedFor(nameof(IsDarkTheme))]
    private string currentTheme = Services.AppSettings.Instance.ThemeMode;

    public bool IsSystemTheme => CurrentTheme == "System";
    public bool IsLightTheme => CurrentTheme == "Light";
    public bool IsDarkTheme => CurrentTheme == "Dark";

    [RelayCommand]
    private void SetThemeSystem()
    {
        Services.ThemeService.SetTheme("System");
        CurrentTheme = "System";
        StatusText = "Theme: System (follows OS)";
    }

    [RelayCommand]
    private void SetThemeLight()
    {
        Services.ThemeService.SetTheme("Light");
        CurrentTheme = "Light";
        StatusText = "Theme: Light";
    }

    [RelayCommand]
    private void SetThemeDark()
    {
        Services.ThemeService.SetTheme("Dark");
        CurrentTheme = "Dark";
        StatusText = "Theme: Dark";
    }

    [RelayCommand]
    private void CycleTheme()
    {
        Services.ThemeService.CycleTheme();
        CurrentTheme = Services.ThemeService.CurrentTheme;
        StatusText = $"Theme: {Services.ThemeService.GetThemeDisplayName(CurrentTheme)}";
    }

    // Keyboard shortcut commands
    [RelayCommand]
    private void FocusFilter()
    {
        FocusFilterRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void GoToHost()
    {
        GoToHostRequested?.Invoke(this, EventArgs.Empty);
    }

    // Selected tab index for keyboard shortcuts
    [ObservableProperty]
    private int selectedTabIndex = 0;

    [RelayCommand]
    private void StartCapture()
    {
        if (string.IsNullOrEmpty(SelectedAdapter))
        {
            StatusText = "Please select a network adapter";
            return;
        }
        if (controller == null)
        {
            StatusText = "Packet controller not initialized";
            return;
        }

        try
        {
            string captureInterface = SelectedAdapter;

            // If monitor mode is enabled for wireless, create monitor interface
            if (MonitorModeEnabled && IsWirelessAdapterSelected)
            {
                // Get the device name from the adapter
                var adapters = NetworkWrapper.PcapAdapter.GetAdapters();
                string deviceName = null;
                foreach (var adapter in adapters)
                {
                    if (adapter.ToString() == SelectedAdapter)
                    {
                        deviceName = adapter.DeviceName;
                        break;
                    }
                }

                if (!string.IsNullOrEmpty(deviceName))
                {
                    StatusText = "Creating monitor interface...";
                    var (success, monInterface, error) = NetworkWrapper.PcapAdapter.CreateMonitorInterface(deviceName);
                    if (success)
                    {
                        activeMonitorInterface = monInterface;
                        captureInterface = monInterface;
                        StatusText = $"Monitor mode enabled on {monInterface}";
                    }
                    else
                    {
                        StatusText = $"Monitor mode failed: {error} (try sudo)";
                        return;
                    }
                }
            }

            IsCapturing = true;
            CanStartCapture = false;
            if (controller.StartCapture(captureInterface, out string captureError))
            {
                if (!string.IsNullOrEmpty(activeMonitorInterface))
                    StatusText = $"Capturing in monitor mode on {activeMonitorInterface}";
                else
                    StatusText = "Capturing on " + SelectedAdapter;
            }
            else
            {
                CleanupMonitorInterface();
                // Show actual error message instead of generic message
                string hint = !string.IsNullOrEmpty(captureError) &&
                    (captureError.Contains("permission", StringComparison.OrdinalIgnoreCase) ||
                     captureError.Contains("access", StringComparison.OrdinalIgnoreCase) ||
                     captureError.Contains("root", StringComparison.OrdinalIgnoreCase))
                    ? " (try: sudo or setcap cap_net_raw+ep)"
                    : "";
                StatusText = !string.IsNullOrEmpty(captureError)
                    ? $"Capture failed: {captureError}{hint}"
                    : "Unable to capture - try running with sudo or check permissions";
                IsCapturing = false;
                CanStartCapture = true;
            }
        }
        catch (Exception ex)
        {
            CleanupMonitorInterface();
            string hint = ex.Message.Contains("activate") || ex.Message.Contains("permission")
                ? " (try: sudo or setcap cap_net_raw+ep)"
                : "";
            StatusText = $"Capture error: {ex.Message}{hint}";
            IsCapturing = false;
            CanStartCapture = true;
        }
    }

    private void CleanupMonitorInterface()
    {
        if (!string.IsNullOrEmpty(activeMonitorInterface))
        {
            NetworkWrapper.PcapAdapter.RemoveMonitorInterface(activeMonitorInterface);
            activeMonitorInterface = null;
        }
    }

    [RelayCommand]
    private void StopCapture()
    {
        controller?.StopCapture();
        CleanupMonitorInterface();
        IsCapturing = false;
        CanStartCapture = true;
        StatusText = "Capture stopped";
    }

    [RelayCommand]
    private void SearchKeyword()
    {
        if (string.IsNullOrEmpty(KeywordSearch))
            return;

        string keyword = KeywordSearch.Trim();
        if (string.IsNullOrEmpty(keyword))
            return;

        // Check for duplicates
        if (SearchKeywords.Contains(keyword, StringComparer.OrdinalIgnoreCase))
        {
            StatusText = $"Keyword '{keyword}' is already in the search list";
            return;
        }

        // Add to the active keywords list
        SearchKeywords.Add(keyword);

        // Update the packet handler with the new keyword list
        controller?.UpdateKeywords(SearchKeywords);

        StatusText = $"Added keyword '{keyword}' - {SearchKeywords.Count} keyword(s) active";
        KeywordSearch = string.Empty; // Clear the input box
    }

    [RelayCommand]
    private void RemoveKeyword(string? keyword)
    {
        if (string.IsNullOrEmpty(keyword))
            return;

        if (SearchKeywords.Remove(keyword))
        {
            // Update the packet handler with the modified keyword list
            controller?.UpdateKeywords(SearchKeywords);
            StatusText = $"Removed keyword '{keyword}' - {SearchKeywords.Count} keyword(s) active";
        }
    }

    [RelayCommand]
    private void ClearKeywords()
    {
        SearchKeywords.Clear();
        controller?.UpdateKeywords(SearchKeywords);
        StatusText = "Cleared all search keywords";
    }

    [RelayCommand]
    private void PlayVoip(VoipCallItem? call)
    {
        if (call == null || string.IsNullOrEmpty(call.WavFilePath))
        {
            StatusText = "No audio file available for this call";
            return;
        }

        try
        {
            // Cross-platform: open with default audio player
            if (SharedUtils.SystemHelper.TryStartProcess(call.WavFilePath, out _))
                StatusText = $"Playing VoIP call from {call.From}";
            else
                StatusText = "Could not open audio file";
        }
        catch (Exception ex)
        {
            StatusText = $"Error playing audio: {ex.Message}";
        }
    }

    [RelayCommand]
    private void StopVoip()
    {
        // Note: Cross-platform audio stop requires more sophisticated audio library
        StatusText = "Audio playback delegated to system player";
    }

    public event EventHandler<VoipCallItem>? SaveVoipRequested;

    [RelayCommand]
    private void SaveVoip(VoipCallItem? call)
    {
        if (call == null || string.IsNullOrEmpty(call.WavFilePath))
        {
            StatusText = "No audio file available to save";
            return;
        }
        SaveVoipRequested?.Invoke(this, call);
    }

    public async Task LoadPcapFile(string filePath)
    {
        IsLoading = true;
        StatusText = $"Loading {System.IO.Path.GetFileName(filePath)}...";

        // Create case file entry
        var caseFile = new CaseFileItem
        {
            FileName = System.IO.Path.GetFileName(filePath),
            FilePath = filePath,
            FileSize = new System.IO.FileInfo(filePath).Length,
            Status = "Loading..."
        };
        CaseFiles.Add(caseFile);

        try
        {
            var startTime = DateTime.Now;
            if (controller != null)
                await controller.LoadPcapFileAsync(filePath);

            // Update case file with results
            caseFile.ParsingTime = DateTime.Now - startTime;
            caseFile.FrameCount = controller?.GetFrameCount() ?? 0;
            caseFile.Status = "Loaded";
            caseFile.IsLoaded = true;

            // Calculate MD5 hash in background
            _ = Task.Run(() =>
            {
                try
                {
                    using var md5 = System.Security.Cryptography.MD5.Create();
                    using var stream = System.IO.File.OpenRead(filePath);
                    var hash = md5.ComputeHash(stream);
                    caseFile.Md5Hash = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                }
                catch { }
            });

            AddToRecentFiles(filePath);

            // Enrich hosts with JA4 application names from database
            EnrichHostsWithJa4();

            StatusText = $"Loaded {System.IO.Path.GetFileName(filePath)} ({caseFile.FrameCount} frames in {caseFile.ParsingTime.TotalSeconds:F1}s)";
        }
        catch (Exception ex)
        {
            caseFile.Status = $"Error: {ex.Message}";
            StatusText = "Error loading file: " + ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    // OSINT Lookup Commands
    [RelayCommand]
    private void LookupVirusTotal(string ip)
    {
        if (!string.IsNullOrEmpty(ip))
        {
            Services.OsintService.LookupIpVirusTotal(ip);
            StatusText = $"Opening VirusTotal for {ip}...";
        }
    }

    [RelayCommand]
    private void LookupShodan(string ip)
    {
        if (!string.IsNullOrEmpty(ip))
        {
            Services.OsintService.LookupIpShodan(ip);
            StatusText = $"Opening Shodan for {ip}...";
        }
    }

    [RelayCommand]
    private void LookupAbuseIpDb(string ip)
    {
        if (!string.IsNullOrEmpty(ip))
        {
            Services.OsintService.LookupIpAbuseIpDb(ip);
            StatusText = $"Opening AbuseIPDB for {ip}...";
        }
    }

    [RelayCommand]
    private void LookupGreyNoise(string ip)
    {
        if (!string.IsNullOrEmpty(ip))
        {
            Services.OsintService.LookupIpGreyNoise(ip);
            StatusText = $"Opening GreyNoise for {ip}...";
        }
    }

    [RelayCommand]
    private void LookupCensys(string ip)
    {
        if (!string.IsNullOrEmpty(ip))
        {
            Services.OsintService.LookupIpCensys(ip);
            StatusText = $"Opening Censys for {ip}...";
        }
    }

    [RelayCommand]
    private void LookupJa4Db(string fingerprint)
    {
        if (!string.IsNullOrEmpty(fingerprint))
        {
            // Take first fingerprint if multiple
            var fp = fingerprint.Contains(',') ? fingerprint.Split(',')[0].Trim() : fingerprint;
            Services.OsintService.LookupJa4Db(fp);
            StatusText = $"Opening JA4 Database for {fp}...";
        }
    }

    [RelayCommand]
    private void CopyToClipboard(string text)
    {
        if (!string.IsNullOrEmpty(text))
        {
            // This will be handled by the view since clipboard requires UI context
            ClipboardCopyRequested?.Invoke(this, text);
        }
    }

    public event EventHandler<string> ClipboardCopyRequested;

    // Host Coloring Commands
    [RelayCommand]
    private void SetHostColor(HostNode? host)
    {
        if (host == null)
            return;

        // This is a simplified approach - in a real implementation,
        // we'd show a color picker dialog
        // For now, we'll cycle through: Ad (red), Tracker (blue), Custom (green)
        var currentCategory = host.Category;
        string colorHex;

        if (currentCategory == Services.HostCategory.Normal)
        {
            // Set to advertisement color
            colorHex = Services.AppSettings.Instance.AdvertisementColorHex;
        }
        else if (currentCategory == Services.HostCategory.Advertisement)
        {
            // Set to tracker color
            colorHex = Services.AppSettings.Instance.TrackerColorHex;
        }
        else
        {
            // Clear custom color
            Services.HostColorService.Instance.RemoveCustomColor(host.DisplayName);
            host.RefreshColor();
            StatusText = $"Cleared color for {host.DisplayName}";
            return;
        }

        Services.HostColorService.Instance.SetCustomColor(host.DisplayName, colorHex);
        host.RefreshColor();
        StatusText = $"Set color for {host.DisplayName}";
    }

    [RelayCommand]
    private void ClearHostColor(HostNode? host)
    {
        if (host == null)
            return;

        Services.HostColorService.Instance.RemoveCustomColor(host.DisplayName);
        host.RefreshColor();
        StatusText = $"Cleared custom color for {host.DisplayName}";
    }

    [RelayCommand]
    private void MarkAsAdServer(HostNode? host)
    {
        if (host == null)
            return;

        Services.HostColorService.Instance.SetCustomColor(
            host.DisplayName,
            Services.AppSettings.Instance.AdvertisementColorHex);
        host.RefreshColor();
        StatusText = $"Marked {host.DisplayName} as Ad Server";
    }

    [RelayCommand]
    private void MarkAsTracker(HostNode? host)
    {
        if (host == null)
            return;

        Services.HostColorService.Instance.SetCustomColor(
            host.DisplayName,
            Services.AppSettings.Instance.TrackerColorHex);
        host.RefreshColor();
        StatusText = $"Marked {host.DisplayName} as Tracker";
    }

    // Export Commands
    [RelayCommand]
    private void ExportHosts() => ExportRequested?.Invoke(this, new ExportRequestEventArgs(ExportTabType.Hosts));

    [RelayCommand]
    private void ExportFiles() => ExportRequested?.Invoke(this, new ExportRequestEventArgs(ExportTabType.Files));

    [RelayCommand]
    private void ExportCredentials() => ExportRequested?.Invoke(this, new ExportRequestEventArgs(ExportTabType.Credentials));

    [RelayCommand]
    private void ExportSessions() => ExportRequested?.Invoke(this, new ExportRequestEventArgs(ExportTabType.Sessions));

    [RelayCommand]
    private void ExportDns() => ExportRequested?.Invoke(this, new ExportRequestEventArgs(ExportTabType.Dns));

    [RelayCommand]
    private void ExportParameters() => ExportRequested?.Invoke(this, new ExportRequestEventArgs(ExportTabType.Parameters));

    [RelayCommand]
    private void ExportKeywords() => ExportRequested?.Invoke(this, new ExportRequestEventArgs(ExportTabType.Keywords));

    [RelayCommand]
    private void ExportMessages() => ExportRequested?.Invoke(this, new ExportRequestEventArgs(ExportTabType.Messages));

    [RelayCommand]
    private void ExportVoip() => ExportRequested?.Invoke(this, new ExportRequestEventArgs(ExportTabType.VoIP));

    [RelayCommand]
    private void ExportBrowsers() => ExportRequested?.Invoke(this, new ExportRequestEventArgs(ExportTabType.Browsers));

    // Advanced capture commands
    [RelayCommand]
    private async Task ReceivePcapOverIp()
    {
        if (_pcapOverIpReceiver != null && _pcapOverIpReceiver.IsListening)
        {
            await StopPcapOverIpAsync();
            return;
        }

        // Default port for PCAP-over-IP
        int port = AppSettings.Instance.PcapOverIpPort > 0 ? AppSettings.Instance.PcapOverIpPort : 57012;

        try
        {
            _pcapOverIpReceiver = new PcapOverIpReceiver();
            _pcapOverIpReceiver.StatusChanged += (s, msg) =>
                Avalonia.Threading.Dispatcher.UIThread.Post(() => StatusText = msg);
            _pcapOverIpReceiver.ErrorOccurred += (s, ex) =>
                Avalonia.Threading.Dispatcher.UIThread.Post(() => StatusText = $"PCAP-over-IP Error: {ex.Message}");
            _pcapOverIpReceiver.PacketReceived += OnPcapOverIpPacketReceived;

            await _pcapOverIpReceiver.StartAsync(port, _serviceCts?.Token ?? default);
            StatusText = $"PCAP-over-IP: Listening on port {port}";
        }
        catch (Exception ex)
        {
            StatusText = $"Failed to start PCAP-over-IP: {ex.Message}";
            _pcapOverIpReceiver?.Dispose();
            _pcapOverIpReceiver = null;
        }
    }

    private async Task StopPcapOverIpAsync()
    {
        if (_pcapOverIpReceiver != null)
        {
            await _pcapOverIpReceiver.StopAsync();
            _pcapOverIpReceiver.Dispose();
            _pcapOverIpReceiver = null;
            StatusText = "PCAP-over-IP receiver stopped";
        }
    }

    private void OnPcapOverIpPacketReceived(object sender, PcapPacketEventArgs e)
    {
        // Forward to packet controller for processing
        controller?.InjectPacket(e.Data, e.Timestamp, e.LinkType);
    }

    [RelayCommand]
    private async Task ReceiveTzsp()
    {
        if (_tzspReceiver != null && _tzspReceiver.IsListening)
        {
            await StopTzspAsync();
            return;
        }

        int port = TzspReceiver.DefaultPort;

        try
        {
            _tzspReceiver = new TzspReceiver();
            _tzspReceiver.StatusChanged += (s, msg) =>
                Avalonia.Threading.Dispatcher.UIThread.Post(() => StatusText = msg);
            _tzspReceiver.ErrorOccurred += (s, ex) =>
                Avalonia.Threading.Dispatcher.UIThread.Post(() => StatusText = $"TZSP Error: {ex.Message}");
            _tzspReceiver.PacketReceived += OnTzspPacketReceived;

            await _tzspReceiver.StartAsync(port, _serviceCts?.Token ?? default);
            StatusText = $"TZSP: Listening on UDP port {port}";
        }
        catch (Exception ex)
        {
            StatusText = $"Failed to start TZSP receiver: {ex.Message}";
            _tzspReceiver?.Dispose();
            _tzspReceiver = null;
        }
    }

    private async Task StopTzspAsync()
    {
        if (_tzspReceiver != null)
        {
            await _tzspReceiver.StopAsync();
            _tzspReceiver.Dispose();
            _tzspReceiver = null;
            StatusText = "TZSP receiver stopped";
        }
    }

    private void OnTzspPacketReceived(object sender, TzspPacketEventArgs e)
    {
        // Forward TZSP packet to packet controller
        // TZSP encapsulation values match pcap link types (1=Ethernet, 18=802.11, etc.)
        controller?.InjectPacket(e.Data, e.Timestamp, (int)e.Encapsulation);
    }

    [RelayCommand]
    private async Task ReadNamedPipe()
    {
        if (_namedPipeReader != null && _namedPipeReader.IsConnected)
        {
            await StopNamedPipeAsync();
            return;
        }

        // Default pipe name
        string pipeName = AppSettings.Instance.NamedPipeName;
        if (string.IsNullOrEmpty(pipeName))
            pipeName = "NetworkMinerPipe";

        try
        {
            _namedPipeReader = NamedPipeReader.CreateServer(pipeName);
            _namedPipeReader.StatusChanged += (s, msg) =>
                Avalonia.Threading.Dispatcher.UIThread.Post(() => StatusText = msg);
            _namedPipeReader.ErrorOccurred += (s, ex) =>
                Avalonia.Threading.Dispatcher.UIThread.Post(() => StatusText = $"Named Pipe Error: {ex.Message}");
            _namedPipeReader.PacketReceived += OnNamedPipePacketReceived;

            await _namedPipeReader.StartAsync(_serviceCts?.Token ?? default);
            StatusText = $"Named Pipe: Waiting for connection on '{pipeName}'";
        }
        catch (Exception ex)
        {
            StatusText = $"Failed to start named pipe reader: {ex.Message}";
            _namedPipeReader?.Dispose();
            _namedPipeReader = null;
        }
    }

    private async Task StopNamedPipeAsync()
    {
        if (_namedPipeReader != null)
        {
            await _namedPipeReader.StopAsync();
            _namedPipeReader.Dispose();
            _namedPipeReader = null;
            StatusText = "Named pipe reader stopped";
        }
    }

    private void OnNamedPipePacketReceived(object sender, PcapPacketEventArgs e)
    {
        // Forward to packet controller for processing
        controller?.InjectPacket(e.Data, e.Timestamp, e.LinkType);
    }

    // Case file management
    [RelayCommand]
    private void ReloadCaseFiles()
    {
        if (CaseFiles.Count == 0)
        {
            StatusText = "No case files to reload";
            return;
        }
        StatusText = $"Reloading {CaseFiles.Count} case files...";
        // Store paths and reload
        var paths = CaseFiles.Select(c => c.FilePath).ToList();
        ClearGui();
        foreach (var path in paths)
        {
            if (System.IO.File.Exists(path))
                _ = LoadPcapFile(path);
        }
    }

    [RelayCommand]
    private void RemoveCaseFile()
    {
        if (SelectedCaseFile == null)
            return;
        CaseFiles.Remove(SelectedCaseFile);
        StatusText = $"Removed {SelectedCaseFile.FileName} from case";
    }

    [RelayCommand]
    private void ShowCaseFileInFolder()
    {
        if (SelectedCaseFile == null || string.IsNullOrEmpty(SelectedCaseFile.FilePath))
            return;
        try
        {
            var folder = System.IO.Path.GetDirectoryName(SelectedCaseFile.FilePath);
            if (!string.IsNullOrEmpty(folder))
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = folder, UseShellExecute = true });
        }
        catch { }
    }

    [RelayCommand]
    private async Task CopyCaseFileMd5()
    {
        if (SelectedCaseFile == null || string.IsNullOrEmpty(SelectedCaseFile.Md5Hash))
            return;
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            var clipboard = desktop.MainWindow?.Clipboard;
            if (clipboard != null)
                await clipboard.SetTextAsync(SelectedCaseFile.Md5Hash);
        }
        StatusText = $"Copied MD5: {SelectedCaseFile.Md5Hash}";
    }

    // Host tree management
    [RelayCommand]
    private void ResetCapturedData()
    {
        ClearGui();
        StatusText = "Captured data reset";
    }

    [RelayCommand]
    private void ExpandAllHosts()
    {
        ExpandAllHostsRequested?.Invoke(this, EventArgs.Empty);
        StatusText = "Expanded all host nodes";
    }

    [RelayCommand]
    private void CollapseAllHosts()
    {
        CollapseAllHostsRequested?.Invoke(this, EventArgs.Empty);
        StatusText = "Collapsed all host nodes";
    }

    [RelayCommand]
    private void RebuildHostTree()
    {
        StatusText = $"Rebuilding host tree sorted by {SelectedHostSort}...";
        SortHosts();
        OnPropertyChanged(nameof(FilteredHosts));
    }

    private void SortHosts()
    {
        var sortedList = SelectedHostSort switch
        {
            "Hostname" => Hosts.OrderBy(h => h.Hostname ?? h.DisplayName).ToList(),
            "MAC Address" => Hosts.OrderBy(h => h.MacAddress ?? "").ToList(),
            "Sent Packets" => Hosts.OrderByDescending(h => h.SentPackets).ToList(),
            "Received Packets" => Hosts.OrderByDescending(h => h.ReceivedPackets).ToList(),
            "Sent Bytes" => Hosts.OrderByDescending(h => h.SentBytes).ToList(),
            "Received Bytes" => Hosts.OrderByDescending(h => h.ReceivedBytes).ToList(),
            "Open TCP Ports" => Hosts.OrderByDescending(h => h.OpenTcpPorts).ToList(),
            "Operating System" => Hosts.OrderBy(h => h.OperatingSystem ?? "").ToList(),
            "TTL Distance" => Hosts.OrderBy(h => h.TtlDistance).ToList(),
            _ => Hosts.OrderBy(h => GetIpSortKey(h.DisplayName)).ToList() // IP Address (default)
        };

        // Re-populate collection maintaining order
        Hosts.Clear();
        foreach (var host in sortedList)
            Hosts.Add(host);
    }

    private static long GetIpSortKey(string ipString)
    {
        // Sort IP addresses numerically
        if (System.Net.IPAddress.TryParse(ipString, out var ip))
        {
            var bytes = ip.GetAddressBytes();
            if (bytes.Length == 4)
                return ((long)bytes[0] << 24) | ((long)bytes[1] << 16) | ((long)bytes[2] << 8) | bytes[3];
            // For IPv6, just use hash
            return ip.GetHashCode();
        }
        return 0;
    }

    [RelayCommand]
    private async Task DownloadJa4Database()
    {
        StatusText = "Downloading JA4 fingerprint database...";
        try
        {
            await _ja4Service.RefreshAsync(_serviceCts?.Token ?? default);
            StatusText = $"JA4 database updated: {_ja4Service.JA4Count} fingerprints";
        }
        catch (Exception ex)
        {
            StatusText = $"JA4 download failed: {ex.Message}";
        }
    }

    public string LookupJa4Application(string fingerprint)
    {
        return _ja4Service.GetApplicationName(fingerprint);
    }

    /// <summary>
    /// Enriches all hosts with JA4 application names from the database.
    /// </summary>
    public void EnrichHostsWithJa4()
    {
        if (!_ja4Service.IsLoaded || _ja4Service.JA4Count == 0)
            return;

        int enriched = 0;
        foreach (var host in Hosts)
        {
            if (string.IsNullOrEmpty(host.Ja4Fingerprint))
                continue;

            // Get first fingerprint if multiple
            var fp = host.Ja4Fingerprint.Contains(',')
                ? host.Ja4Fingerprint.Split(',')[0].Trim()
                : host.Ja4Fingerprint.Trim();

            var appName = _ja4Service.GetApplicationName(fp);
            if (!string.IsNullOrEmpty(appName) && appName != host.Ja4ApplicationName)
            {
                host.Ja4ApplicationName = appName;
                enriched++;
            }
        }

        if (enriched > 0)
            StatusText = $"Enriched {enriched} hosts with JA4 application info";
    }

    // File operations
    [RelayCommand]
    private void OpenFileItem(FileItem? file)
    {
        if (file == null || string.IsNullOrEmpty(file.FilePath))
            return;
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = file.FilePath, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            StatusText = $"Error opening file: {ex.Message}";
        }
    }

    [RelayCommand]
    private void OpenFileFolder(FileItem? file)
    {
        if (file == null || string.IsNullOrEmpty(file.FilePath))
            return;

        OpenParentFolderAndSelect(file.FilePath);
    }

    private void OpenParentFolderAndSelect(string filePath)
    {
        try
        {
            if (!System.IO.File.Exists(filePath))
            {
                // Just open the folder if file doesn't exist
                var folder = System.IO.Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(folder) && System.IO.Directory.Exists(folder))
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = folder, UseShellExecute = true });
                return;
            }

            if (OperatingSystem.IsWindows())
            {
                // Windows: Use explorer.exe /select to open folder and select the file
                System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{filePath}\"");
            }
            else if (OperatingSystem.IsMacOS())
            {
                // macOS: Use open -R to reveal in Finder
                System.Diagnostics.Process.Start("open", $"-R \"{filePath}\"");
            }
            else
            {
                // Linux: Open the containing folder (no standard way to select)
                var folder = System.IO.Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(folder))
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = folder, UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Error opening folder: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ShowFileMetadata(FileItem? file)
    {
        if (file == null)
            return;
        StatusText = $"Metadata for {file.Filename}: Size={file.Size}, MD5={file.Md5Hash}, Protocol={file.Protocol}";
    }

    [RelayCommand]
    private void LookupFileVirusTotal(FileItem? file)
    {
        if (file == null || string.IsNullOrEmpty(file.Md5Hash))
            return;
        var url = $"https://www.virustotal.com/gui/file/{file.Md5Hash}";
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = url, UseShellExecute = true });
        }
        catch { }
    }

    // File copy commands
    [RelayCommand]
    private void CopyFileFilename()
    {
        if (SelectedFile == null) return;
        CopyToClipboard(SelectedFile.Filename);
    }

    [RelayCommand]
    private void CopyFilePath()
    {
        if (SelectedFile == null) return;
        CopyToClipboard(SelectedFile.FilePath);
    }

    [RelayCommand]
    private void CopyFileMd5()
    {
        if (SelectedFile == null) return;
        CopyToClipboard(SelectedFile.Md5Hash);
    }

    // Parameter copy commands
    [RelayCommand]
    private void CopyParamName()
    {
        if (SelectedParameter == null) return;
        CopyToClipboard(SelectedParameter.Name);
    }

    [RelayCommand]
    private void CopyParamValue()
    {
        if (SelectedParameter == null) return;
        CopyToClipboard(SelectedParameter.Value);
    }

    // Parameter operations (CyberChef, decode, etc.)
    [RelayCommand]
    private void SendToCyberChef(ParameterItem? param)
    {
        if (param == null || string.IsNullOrEmpty(param.Value))
            return;
        var encoded = System.Web.HttpUtility.UrlEncode(param.Value);
        var url = $"https://gchq.github.io/CyberChef/#input={encoded}";
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = url, UseShellExecute = true });
        }
        catch { }
    }

    [RelayCommand]
    private void UrlDecodeParameter(ParameterItem? param)
    {
        if (param == null || string.IsNullOrEmpty(param.Value))
            return;
        try
        {
            var decoded = System.Web.HttpUtility.UrlDecode(param.Value);
            StatusText = $"URL Decoded: {decoded}";
        }
        catch (Exception ex)
        {
            StatusText = $"Decode error: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Base64DecodeParameter(ParameterItem? param)
    {
        if (param == null || string.IsNullOrEmpty(param.Value))
            return;
        try
        {
            var decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(param.Value));
            StatusText = $"Base64 Decoded: {decoded}";
        }
        catch (Exception ex)
        {
            StatusText = $"Decode error: {ex.Message}";
        }
    }

    // Database downloads
    [RelayCommand]
    private async Task DownloadRipeDb()
    {
        StatusText = "Downloading RIPE database...";
        try
        {
            // TODO: Implement actual download
            await Task.Delay(100);
            StatusText = "RIPE database download not yet implemented";
        }
        catch (Exception ex)
        {
            StatusText = $"RIPE download failed: {ex.Message}";
        }
    }

    #region IDisposable Implementation

    /// <summary>
    /// Releases all resources used by the MainWindowViewModel.
    /// </summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases the unmanaged resources and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposed)
            return;

        if (disposing)
        {
            // Cancel all async operations
            try
            {
                _serviceCts?.Cancel();
            }
            catch { }

            // Stop any active capture and clean up monitor interface
            try
            {
                controller?.StopCapture();
                CleanupMonitorInterface();
            }
            catch (Exception ex)
            {
                SharedUtils.Logger.Log($"Error during ViewModel cleanup: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
            }

            // Dispose network receivers
            try
            {
                _pcapOverIpReceiver?.Dispose();
                _pcapOverIpReceiver = null;
            }
            catch { }

            try
            {
                _tzspReceiver?.Dispose();
                _tzspReceiver = null;
            }
            catch { }

            try
            {
                _namedPipeReader?.Dispose();
                _namedPipeReader = null;
            }
            catch { }

            try
            {
                _ja4Service?.Dispose();
            }
            catch { }

            try
            {
                _serviceCts?.Dispose();
                _serviceCts = null;
            }
            catch { }

            // Dispose the packet controller
            try
            {
                controller?.Dispose();
            }
            catch (Exception ex)
            {
                SharedUtils.Logger.Log($"Error disposing PacketController: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
            }

            controller = null;
        }

        disposed = true;
    }

    #endregion
}

public enum ExportTabType
{
    Hosts,
    Browsers,
    Files,
    Credentials,
    Sessions,
    Dns,
    Parameters,
    Keywords,
    Messages,
    VoIP
}

public class ExportRequestEventArgs : EventArgs
{
    public ExportTabType TabType { get; }

    public ExportRequestEventArgs(ExportTabType tabType)
    {
        TabType = tabType;
    }
}

public class UpdateAvailableEventArgs : EventArgs
{
    public Version Version { get; }
    public string DownloadUrl { get; }
    public string ReleasePost { get; }

    public UpdateAvailableEventArgs(Version version, string downloadUrl, string releasePost)
    {
        Version = version;
        DownloadUrl = downloadUrl;
        ReleasePost = releasePost;
    }
}

// Data models for UI binding
public class HostNode : ViewModelBase
{
    private string _displayName = string.Empty;
    private string _hostname = string.Empty;

    public string Icon { get; set; } = "🖥️";

    public string DisplayName
    {
        get => _displayName;
        set
        {
            if (_displayName != value)
            {
                _displayName = value;
                OnPropertyChanged(nameof(DisplayName));
                OnPropertyChanged(nameof(HostColorBrush));
                OnPropertyChanged(nameof(Category));
                OnPropertyChanged(nameof(CategoryDisplay));
            }
        }
    }

    public string Hostname
    {
        get => _hostname;
        set
        {
            if (_hostname != value)
            {
                _hostname = value;
                OnPropertyChanged(nameof(Hostname));
                OnPropertyChanged(nameof(HostColorBrush));
                OnPropertyChanged(nameof(Category));
                OnPropertyChanged(nameof(CategoryDisplay));
            }
        }
    }

    public string Details { get; set; } = string.Empty;
    public string Protocols { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string AsnInfo { get; set; } = string.Empty;
    public string GeoSummary { get; set; } = string.Empty;
    public ObservableCollection<HostNode> Children { get; } = new();

    // Sorting properties
    public string MacAddress { get; set; } = string.Empty;
    public long SentPackets { get; set; }
    public long ReceivedPackets { get; set; }
    public long SentBytes { get; set; }
    public long ReceivedBytes { get; set; }
    public int OpenTcpPorts { get; set; }
    public string OperatingSystem { get; set; } = string.Empty;
    public int TtlDistance { get; set; }

    // JA3/JA4 TLS Fingerprinting
    public string Ja3Hash { get; set; } = string.Empty;
    public string Ja3sHash { get; set; } = string.Empty;
    public string Ja4Fingerprint { get; set; } = string.Empty;
    public string Ja4ApplicationName { get; set; } = string.Empty;

    // Display property that shows first JA4 or "Multiple" if more than one
    public string Ja4Display => string.IsNullOrEmpty(Ja4Fingerprint) ? string.Empty :
        (Ja4Fingerprint.Contains(',') ? $"{Ja4Fingerprint.Split(',')[0]}..." : Ja4Fingerprint);

    // Display property showing JA4 fingerprint and application name if available
    public string Ja4Summary => string.IsNullOrEmpty(Ja4ApplicationName)
        ? Ja4Display
        : $"{Ja4Display} ({Ja4ApplicationName})";

    // Host coloring support
    public Avalonia.Media.IBrush? HostColorBrush =>
        Services.HostColorService.Instance.GetBrush(DisplayName, string.IsNullOrEmpty(Hostname) ? null : Hostname);

    public Services.HostCategory Category =>
        Services.HostColorService.Instance.CategorizeHost(DisplayName, string.IsNullOrEmpty(Hostname) ? null : Hostname);

    public string CategoryDisplay =>
        Category == Services.HostCategory.Normal ? string.Empty : $"[{Services.HostColorService.GetCategoryDisplayName(Category)}]";

    public void RefreshColor()
    {
        OnPropertyChanged(nameof(HostColorBrush));
        OnPropertyChanged(nameof(Category));
        OnPropertyChanged(nameof(CategoryDisplay));
    }
}

public class FileItem
{
    public string Filename { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public string SourceHost { get; set; } = string.Empty;
    public string DestinationHost { get; set; } = string.Empty;
    public string SourcePort { get; set; } = string.Empty;
    public string DestinationPort { get; set; } = string.Empty;
    public string Protocol { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Md5Hash { get; set; } = string.Empty;

    // Ad/Tracker detection
    public bool IsAdvertisement => !string.IsNullOrEmpty(Url) && Services.AdTrackerDetector.IsAdvertisement(Url);
    public bool IsTracker => !string.IsNullOrEmpty(Url) && Services.AdTrackerDetector.IsInternetTracker(Url);
    public string Classification => Services.AdTrackerDetector.Classify(Url).ToString();
}

public class ImageItem
{
    public string Filename { get; set; } = string.Empty;
    public object Thumbnail { get; set; } = null;
}

public class CredentialItem
{
    public string Protocol { get; set; } = string.Empty;
    public string Server { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}

public class SessionItem
{
    public string Client { get; set; } = string.Empty;
    public string Server { get; set; } = string.Empty;
    public string ServerHostname { get; set; } = string.Empty;  // SNI or reverse DNS hostname
    public string Protocol { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string ClientPort { get; set; } = string.Empty;
    public string ServerPort { get; set; } = string.Empty;
}

public class DnsRecord
{
    public string Client { get; set; } = string.Empty;
    public string Server { get; set; } = string.Empty;
    public string Query { get; set; } = string.Empty;
    public string RecordType { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string TTL { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;

    // Whitelist support
    public bool IsWhitelisted => Services.DnsWhitelistService.Instance.IsWhitelisted(Query);
    public string WhitelistStatus => IsWhitelisted ? "✓" : "⚠";
    public Avalonia.Media.IBrush RowBackground =>
        IsWhitelisted ? Avalonia.Media.Brushes.Transparent : new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#20FF6B6B"));
}

public class ParameterItem
{
    public string SourceHost { get; set; } = string.Empty;
    public string DestinationHost { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}

public class KeywordMatch
{
    public string Keyword { get; set; } = string.Empty;
    public string Context { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}

public class MessageItem
{
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Protocol { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}

public class VoipCallItem
{
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Codec { get; set; } = string.Empty;
    public string CallId { get; set; } = string.Empty;
    public string SourceHost { get; set; } = string.Empty;
    public string DestinationHost { get; set; } = string.Empty;
    public string WavFilePath { get; set; } = string.Empty;
}

public class BrowserItem
{
    public string ClientHost { get; set; } = string.Empty;
    public string ServerHost { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string StatusCode { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string Referer { get; set; } = string.Empty;
    public string Cookie { get; set; } = string.Empty;
}

public class CaseFileItem : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string _status = "Ready";

    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string FileSizeDisplay => FileSize < 1024 ? $"{FileSize} B"
        : FileSize < 1024 * 1024 ? $"{FileSize / 1024.0:F1} KB"
        : $"{FileSize / (1024.0 * 1024.0):F1} MB";
    public int FrameCount { get; set; }
    public DateTime FirstFrame { get; set; }
    public DateTime LastFrame { get; set; }
    public string TimeRange => FirstFrame != default && LastFrame != default
        ? $"{FirstFrame:HH:mm:ss} - {LastFrame:HH:mm:ss}"
        : string.Empty;
    public TimeSpan ParsingTime { get; set; }
    public string Md5Hash { get; set; } = string.Empty;
    public string Status
    {
        get => _status;
        set { _status = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status))); }
    }
    public bool IsLoaded { get; set; }
}
