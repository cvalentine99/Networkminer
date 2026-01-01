using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace NetworkMiner.Services;

/// <summary>
/// Downloads and caches JA4/JA4+ fingerprint database for TLS client identification.
/// Caches in local AppData folder.
/// </summary>
public sealed class JA4DatabaseService : IDisposable
{
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(60)
    };

    private readonly string _cacheDirectory;
    private readonly string _ja4CachePath;
    private readonly string _ja4sCachePath;
    private readonly TimeSpan _cacheExpiry = TimeSpan.FromDays(7);

    private Dictionary<string, JA4Entry> _ja4Database;
    private Dictionary<string, JA4Entry> _ja4sDatabase;
    private bool _disposed;

    public event EventHandler<string> StatusChanged;
    public event EventHandler<int> ProgressChanged;
    public event EventHandler<Exception> ErrorOccurred;

    public bool IsLoaded { get; private set; }
    public int JA4Count => _ja4Database?.Count ?? 0;
    public int JA4SCount => _ja4sDatabase?.Count ?? 0;

    // Official JA4 fingerprint mapping from FoxIO repository
    private const string JA4MappingUrl = "https://raw.githubusercontent.com/FoxIO-LLC/ja4/main/ja4plus-mapping.csv";

    public JA4DatabaseService()
    {
        _cacheDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NetworkMiner",
            "JA4Database");

        _ja4CachePath = Path.Combine(_cacheDirectory, "ja4_fingerprints.json");
        _ja4sCachePath = Path.Combine(_cacheDirectory, "ja4s_fingerprints.json");

        _ja4Database = new Dictionary<string, JA4Entry>(StringComparer.OrdinalIgnoreCase);
        _ja4sDatabase = new Dictionary<string, JA4Entry>(StringComparer.OrdinalIgnoreCase);
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Try to load from cache first
            if (await TryLoadFromCacheAsync(cancellationToken).ConfigureAwait(false))
            {
                IsLoaded = true;
                OnStatusChanged($"JA4 database: {JA4Count} fingerprints loaded");
                return;
            }

            // Download from GitHub
            await DownloadDatabaseAsync(cancellationToken, silentOnFailure: false).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            OnStatusChanged($"JA4 database unavailable: {ex.Message}");
            IsLoaded = false;
        }
    }

    private async Task<bool> TryLoadFromCacheAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_ja4CachePath))
            return false;

        var fileInfo = new FileInfo(_ja4CachePath);
        if (DateTime.Now - fileInfo.LastWriteTime > _cacheExpiry)
        {
            OnStatusChanged("JA4 cache expired, will download fresh data");
            return false;
        }

        try
        {
            var json = await File.ReadAllTextAsync(_ja4CachePath, cancellationToken).ConfigureAwait(false);
            var entries = JsonSerializer.Deserialize<List<JA4Entry>>(json);

            if (entries != null)
            {
                foreach (var entry in entries)
                {
                    if (!string.IsNullOrEmpty(entry.Fingerprint))
                        _ja4Database[entry.Fingerprint] = entry;
                }
            }

            if (File.Exists(_ja4sCachePath))
            {
                json = await File.ReadAllTextAsync(_ja4sCachePath, cancellationToken).ConfigureAwait(false);
                entries = JsonSerializer.Deserialize<List<JA4Entry>>(json);

                if (entries != null)
                {
                    foreach (var entry in entries)
                    {
                        if (!string.IsNullOrEmpty(entry.Fingerprint))
                            _ja4sDatabase[entry.Fingerprint] = entry;
                    }
                }
            }

            return _ja4Database.Count > 0;
        }
        catch (Exception ex)
        {
            OnStatusChanged($"Failed to load cache: {ex.Message}");
            return false;
        }
    }

    public async Task DownloadDatabaseAsync(CancellationToken cancellationToken = default, bool silentOnFailure = false)
    {
        if (!silentOnFailure)
            OnStatusChanged("Downloading JA4 fingerprint database...");
        OnProgressChanged(0);

        try
        {
            Directory.CreateDirectory(_cacheDirectory);

            var response = await _httpClient.GetAsync(JA4MappingUrl, cancellationToken).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                OnProgressChanged(50);
                var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

                ParseJA4MappingCsv(content);

                if (_ja4Database.Count > 0)
                {
                    OnProgressChanged(80);
                    await SaveToCacheAsync(cancellationToken).ConfigureAwait(false);
                    OnProgressChanged(100);

                    IsLoaded = true;
                    OnStatusChanged($"Downloaded JA4 database: {JA4Count} fingerprints");
                    return;
                }
            }

            if (!silentOnFailure)
                OnStatusChanged($"JA4 database download failed: HTTP {response.StatusCode}");
        }
        catch (HttpRequestException ex)
        {
            if (!silentOnFailure)
                OnStatusChanged($"Network error: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            if (!silentOnFailure)
                OnStatusChanged("JA4 database download cancelled");
        }
        catch (Exception ex)
        {
            if (!silentOnFailure)
            {
                OnErrorOccurred(ex);
                OnStatusChanged($"JA4 download error: {ex.Message}");
            }
        }
    }

    private void ParseJA4MappingCsv(string csvContent)
    {
        // Format: Application,Library,Device,OS,ja4,ja4s,ja4h,ja4x,ja4t,ja4tscan,Notes
        // Columns: 0=Application, 1=Library, 2=Device, 3=OS, 4=ja4, 5=ja4s
        var lines = csvContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        bool isHeader = true;

        foreach (var line in lines)
        {
            if (isHeader)
            {
                isHeader = false;
                continue;
            }

            // Handle CSV with potential commas in quoted fields
            var parts = ParseCsvLine(line);
            if (parts.Count < 5)
                continue;

            string application = parts[0].Trim();
            string library = parts.Count > 1 ? parts[1].Trim() : string.Empty;
            string device = parts.Count > 2 ? parts[2].Trim() : string.Empty;
            string os = parts.Count > 3 ? parts[3].Trim() : string.Empty;
            string ja4 = parts.Count > 4 ? parts[4].Trim() : string.Empty;
            string ja4s = parts.Count > 5 ? parts[5].Trim() : string.Empty;

            // Build display name
            string displayName = application;
            if (!string.IsNullOrEmpty(library) && library != application)
                displayName += $" ({library})";

            // Add JA4 client fingerprint
            if (!string.IsNullOrEmpty(ja4))
            {
                _ja4Database[ja4] = new JA4Entry
                {
                    Fingerprint = ja4,
                    Application = displayName,
                    Category = device,
                    OperatingSystem = os
                };
            }

            // Add JA4S server fingerprint
            if (!string.IsNullOrEmpty(ja4s))
            {
                _ja4sDatabase[ja4s] = new JA4Entry
                {
                    Fingerprint = ja4s,
                    Application = displayName,
                    Category = "Server",
                    OperatingSystem = os
                };
            }
        }
    }

    private static List<string> ParseCsvLine(string line)
    {
        var result = new List<string>();
        bool inQuotes = false;
        var current = new System.Text.StringBuilder();

        foreach (char c in line)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        result.Add(current.ToString());
        return result;
    }

    private Task ParseJA4PlusDataAsync(string json, CancellationToken cancellationToken)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Handle array format
            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in root.EnumerateArray())
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;

                    ParseJA4Entry(item);
                }
            }
            // Handle object format with fingerprints property
            else if (root.TryGetProperty("fingerprints", out var fingerprints))
            {
                foreach (var item in fingerprints.EnumerateArray())
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;

                    ParseJA4Entry(item);
                }
            }
        }
        catch (JsonException ex)
        {
            OnStatusChanged($"JSON parse error: {ex.Message}");
        }
        return Task.CompletedTask;
    }

    private void ParseJA4Entry(JsonElement item)
    {
        var entry = new JA4Entry();

        if (item.TryGetProperty("ja4", out var ja4))
            entry.Fingerprint = ja4.GetString();
        else if (item.TryGetProperty("fingerprint", out var fp))
            entry.Fingerprint = fp.GetString();

        if (item.TryGetProperty("application", out var app))
            entry.Application = app.GetString();
        else if (item.TryGetProperty("name", out var name))
            entry.Application = name.GetString();

        if (item.TryGetProperty("category", out var cat))
            entry.Category = cat.GetString();

        if (item.TryGetProperty("os", out var os))
            entry.OperatingSystem = os.GetString();

        if (item.TryGetProperty("version", out var ver))
            entry.Version = ver.GetString();

        if (item.TryGetProperty("ja4s", out var ja4s))
        {
            var serverFp = ja4s.GetString();
            if (!string.IsNullOrEmpty(serverFp))
            {
                _ja4sDatabase[serverFp] = new JA4Entry
                {
                    Fingerprint = serverFp,
                    Application = entry.Application,
                    Category = "Server",
                    OperatingSystem = entry.OperatingSystem
                };
            }
        }

        if (!string.IsNullOrEmpty(entry.Fingerprint))
            _ja4Database[entry.Fingerprint] = entry;
    }

    private async Task SaveToCacheAsync(CancellationToken cancellationToken)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };

        var ja4List = new List<JA4Entry>(_ja4Database.Values);
        var ja4Json = JsonSerializer.Serialize(ja4List, options);
        await File.WriteAllTextAsync(_ja4CachePath, ja4Json, cancellationToken).ConfigureAwait(false);

        var ja4sList = new List<JA4Entry>(_ja4sDatabase.Values);
        var ja4sJson = JsonSerializer.Serialize(ja4sList, options);
        await File.WriteAllTextAsync(_ja4sCachePath, ja4sJson, cancellationToken).ConfigureAwait(false);
    }

    public JA4Entry LookupJA4(string fingerprint)
    {
        if (string.IsNullOrEmpty(fingerprint))
            return null;

        _ja4Database.TryGetValue(fingerprint, out var entry);
        return entry;
    }

    public JA4Entry LookupJA4S(string fingerprint)
    {
        if (string.IsNullOrEmpty(fingerprint))
            return null;

        _ja4sDatabase.TryGetValue(fingerprint, out var entry);
        return entry;
    }

    public string GetApplicationName(string ja4Fingerprint)
    {
        var entry = LookupJA4(ja4Fingerprint);
        return entry?.Application ?? "Unknown";
    }

    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        _ja4Database.Clear();
        _ja4sDatabase.Clear();
        IsLoaded = false;

        // Delete cache
        if (File.Exists(_ja4CachePath))
            File.Delete(_ja4CachePath);
        if (File.Exists(_ja4sCachePath))
            File.Delete(_ja4sCachePath);

        await DownloadDatabaseAsync(cancellationToken).ConfigureAwait(false);
    }

    private void OnStatusChanged(string status) => StatusChanged?.Invoke(this, status);
    private void OnProgressChanged(int percent) => ProgressChanged?.Invoke(this, percent);
    private void OnErrorOccurred(Exception ex) => ErrorOccurred?.Invoke(this, ex);

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        // HttpClient is static, don't dispose
    }
}

public class JA4Entry
{
    public string Fingerprint { get; set; }
    public string Application { get; set; }
    public string Category { get; set; }
    public string OperatingSystem { get; set; }
    public string Version { get; set; }

    public override string ToString() => $"{Application} ({Category})";
}
