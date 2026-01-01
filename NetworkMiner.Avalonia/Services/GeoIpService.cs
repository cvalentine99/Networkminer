using System;
using System.IO;
using System.Net;
using MaxMind.GeoIP2;
using MaxMind.GeoIP2.Responses;

namespace NetworkMiner.Services;

public class GeoIpService : IDisposable
{
    private static GeoIpService _instance;
    private static readonly object _lock = new();

    private DatabaseReader _cityReader;
    private DatabaseReader _asnReader;
    private bool _disposed;

    public static GeoIpService Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    _instance ??= new GeoIpService();
                }
            }
            return _instance;
        }
    }

    public bool IsCityDatabaseAvailable => _cityReader != null;
    public bool IsAsnDatabaseAvailable => _asnReader != null;

    private GeoIpService()
    {
        Initialize();
    }

    private void Initialize()
    {
        var appDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NetworkMiner",
            "GeoIP");

        Directory.CreateDirectory(appDataDir);

        // Look for GeoLite2 databases in multiple locations
        string[] searchPaths = new[]
        {
            appDataDir,
            Path.Combine(AppContext.BaseDirectory, "GeoIP"),
            AppContext.BaseDirectory,
            "."
        };

        // Try to load City database
        foreach (var basePath in searchPaths)
        {
            var cityPath = Path.Combine(basePath, "GeoLite2-City.mmdb");
            if (File.Exists(cityPath))
            {
                try
                {
                    _cityReader = new DatabaseReader(cityPath);
                    SharedUtils.Logger.Log($"Loaded GeoIP City database from {cityPath}", SharedUtils.Logger.EventLogEntryType.Information);
                    break;
                }
                catch (Exception ex)
                {
                    SharedUtils.Logger.Log($"Failed to load City database: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
                }
            }
        }

        // Try to load ASN database
        foreach (var basePath in searchPaths)
        {
            var asnPath = Path.Combine(basePath, "GeoLite2-ASN.mmdb");
            if (File.Exists(asnPath))
            {
                try
                {
                    _asnReader = new DatabaseReader(asnPath);
                    SharedUtils.Logger.Log($"Loaded GeoIP ASN database from {asnPath}", SharedUtils.Logger.EventLogEntryType.Information);
                    break;
                }
                catch (Exception ex)
                {
                    SharedUtils.Logger.Log($"Failed to load ASN database: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
                }
            }
        }

        if (_cityReader == null && _asnReader == null)
        {
            SharedUtils.Logger.Log(
                $"GeoIP databases not found. Download GeoLite2-City.mmdb and GeoLite2-ASN.mmdb from MaxMind and place in: {appDataDir}",
                SharedUtils.Logger.EventLogEntryType.Information);
        }
    }

    public GeoIpResult Lookup(string ipAddress)
    {
        if (!IPAddress.TryParse(ipAddress, out var ip))
            return GeoIpResult.Empty;

        return Lookup(ip);
    }

    public GeoIpResult Lookup(IPAddress ip)
    {
        if (ip == null)
            return GeoIpResult.Empty;

        // Skip private/local addresses
        if (IsPrivateOrReserved(ip))
            return GeoIpResult.Private;

        var result = new GeoIpResult();

        // City lookup
        if (_cityReader != null)
        {
            try
            {
                if (_cityReader.TryCity(ip, out var cityResponse))
                {
                    result.Country = cityResponse.Country?.Name;
                    result.CountryIsoCode = cityResponse.Country?.IsoCode;
                    result.City = cityResponse.City?.Name;
                    result.Latitude = cityResponse.Location?.Latitude;
                    result.Longitude = cityResponse.Location?.Longitude;
                }
            }
            catch (Exception ex)
            {
                // GeoIP city lookup can fail for various reasons (unknown IP, corrupted DB)
                SharedUtils.Logger.Log($"GeoIP city lookup failed for {ip}: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
            }
        }

        // ASN lookup
        if (_asnReader != null)
        {
            try
            {
                if (_asnReader.TryAsn(ip, out var asnResponse))
                {
                    result.Asn = asnResponse.AutonomousSystemNumber;
                    result.AsnOrganization = asnResponse.AutonomousSystemOrganization;
                }
            }
            catch (Exception ex)
            {
                // ASN lookup can fail for private/reserved IPs
                SharedUtils.Logger.Log($"GeoIP ASN lookup failed for {ip}: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
            }
        }

        return result;
    }

    private static bool IsPrivateOrReserved(IPAddress ip)
    {
        if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
        {
            var bytes = ip.GetAddressBytes();

            // 10.0.0.0/8
            if (bytes[0] == 10)
                return true;

            // 172.16.0.0/12
            if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31)
                return true;

            // 192.168.0.0/16
            if (bytes[0] == 192 && bytes[1] == 168)
                return true;

            // 127.0.0.0/8 (loopback)
            if (bytes[0] == 127)
                return true;

            // 169.254.0.0/16 (link-local)
            if (bytes[0] == 169 && bytes[1] == 254)
                return true;
        }
        else if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
        {
            // IPv6 loopback
            if (IPAddress.IsLoopback(ip))
                return true;

            // Link-local
            if (ip.IsIPv6LinkLocal)
                return true;

            // Site-local
            if (ip.IsIPv6SiteLocal)
                return true;
        }

        return false;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _cityReader?.Dispose();
        _asnReader?.Dispose();
    }
}

public class GeoIpResult
{
    public static readonly GeoIpResult Empty = new() { IsEmpty = true };
    public static readonly GeoIpResult Private = new() { IsPrivate = true, Country = "Private", CountryIsoCode = "XX" };

    public bool IsEmpty { get; init; }
    public bool IsPrivate { get; init; }
    public string Country { get; set; }
    public string CountryIsoCode { get; set; }
    public string City { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public long? Asn { get; set; }
    public string AsnOrganization { get; set; }

    public string CountryDisplay => string.IsNullOrEmpty(CountryIsoCode) ? Country : $"{Country} ({CountryIsoCode})";
    public string AsnDisplay => Asn.HasValue ? $"AS{Asn} - {AsnOrganization}" : AsnOrganization;

    public override string ToString()
    {
        if (IsEmpty) return string.Empty;
        if (IsPrivate) return "Private";

        var parts = new System.Collections.Generic.List<string>();
        if (!string.IsNullOrEmpty(City)) parts.Add(City);
        if (!string.IsNullOrEmpty(Country)) parts.Add(Country);
        if (Asn.HasValue) parts.Add($"AS{Asn}");

        return string.Join(", ", parts);
    }
}
