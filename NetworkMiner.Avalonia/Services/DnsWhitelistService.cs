using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NetworkMiner.Services;

public class DnsWhitelistService
{
    private static DnsWhitelistService? _instance;
    public static DnsWhitelistService Instance => _instance ??= new DnsWhitelistService();

    private readonly HashSet<string> _whitelistedDomains = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _whitelistedSuffixes = new(StringComparer.OrdinalIgnoreCase);
    private string _whitelistPath = string.Empty;
    private DateTime _lastLoadTime = DateTime.MinValue;

    // Built-in common benign domains (can be supplemented by user file)
    private static readonly string[] DefaultWhitelist = new[]
    {
        // Microsoft
        "microsoft.com",
        "windows.com",
        "windowsupdate.com",
        "msftconnecttest.com",
        "office.com",
        "office365.com",
        "live.com",
        "outlook.com",
        "skype.com",
        "azure.com",
        "msedge.net",
        "bing.com",

        // Google
        "google.com",
        "googleapis.com",
        "gstatic.com",
        "googlevideo.com",
        "youtube.com",
        "ytimg.com",
        "gmail.com",
        "android.com",
        "gvt1.com",
        "gvt2.com",

        // Apple
        "apple.com",
        "icloud.com",
        "mzstatic.com",
        "apple-dns.net",

        // Amazon/AWS
        "amazon.com",
        "amazonaws.com",
        "cloudfront.net",
        "aws.amazon.com",

        // Cloudflare
        "cloudflare.com",
        "cloudflare-dns.com",
        "one.one.one.one",

        // Akamai
        "akamai.net",
        "akamaized.net",
        "akamaitechnologies.com",

        // Common CDNs
        "fastly.net",
        "edgecastcdn.net",
        "stackpath.com",

        // Security/AV Updates
        "symantec.com",
        "norton.com",
        "mcafee.com",
        "kaspersky.com",
        "avast.com",
        "avg.com",
        "sophos.com",
        "crowdstrike.com",

        // Common services
        "github.com",
        "githubusercontent.com",
        "npmjs.org",
        "nuget.org",
        "docker.com",
        "docker.io"
    };

    public int WhitelistCount => _whitelistedDomains.Count + _whitelistedSuffixes.Count;
    public bool IsLoaded => WhitelistCount > 0;
    public string WhitelistPath => _whitelistPath;

    private DnsWhitelistService()
    {
        // Load defaults
        LoadDefaults();

        // Try to load user whitelist
        var defaultPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NetworkMiner",
            "dns_whitelist.txt");

        if (File.Exists(defaultPath))
        {
            LoadFromFile(defaultPath);
        }
    }

    private void LoadDefaults()
    {
        foreach (var domain in DefaultWhitelist)
        {
            _whitelistedSuffixes.Add(domain);
        }
    }

    public void LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            return;

        try
        {
            _whitelistPath = filePath;
            _lastLoadTime = DateTime.Now;

            foreach (var line in File.ReadAllLines(filePath))
            {
                var trimmed = line.Trim();

                // Skip empty lines and comments
                if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#") || trimmed.StartsWith("//"))
                    continue;

                // Lines starting with . are suffix matches
                if (trimmed.StartsWith("."))
                {
                    _whitelistedSuffixes.Add(trimmed.TrimStart('.'));
                }
                // Lines starting with * are also suffix matches
                else if (trimmed.StartsWith("*."))
                {
                    _whitelistedSuffixes.Add(trimmed.Substring(2));
                }
                else
                {
                    // Exact domain match, but also add as suffix for subdomains
                    _whitelistedDomains.Add(trimmed);
                    _whitelistedSuffixes.Add(trimmed);
                }
            }
        }
        catch (Exception ex)
        {
            SharedUtils.Logger.Log($"Error loading DNS whitelist: {ex.Message}", SharedUtils.Logger.EventLogEntryType.Warning);
        }
    }

    public void Reload()
    {
        _whitelistedDomains.Clear();
        _whitelistedSuffixes.Clear();
        LoadDefaults();

        if (!string.IsNullOrEmpty(_whitelistPath) && File.Exists(_whitelistPath))
        {
            LoadFromFile(_whitelistPath);
        }
    }

    public bool IsWhitelisted(string domain)
    {
        if (string.IsNullOrWhiteSpace(domain))
            return false;

        domain = domain.Trim().TrimEnd('.').ToLowerInvariant();

        // Exact match
        if (_whitelistedDomains.Contains(domain))
            return true;

        // Suffix match (e.g., "mail.google.com" matches "google.com")
        foreach (var suffix in _whitelistedSuffixes)
        {
            if (domain.Equals(suffix, StringComparison.OrdinalIgnoreCase) ||
                domain.EndsWith("." + suffix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    public void AddToWhitelist(string domain)
    {
        if (string.IsNullOrWhiteSpace(domain))
            return;

        domain = domain.Trim().TrimEnd('.').ToLowerInvariant();
        _whitelistedDomains.Add(domain);
        _whitelistedSuffixes.Add(domain);

        // Persist to file
        SaveUserAdditions(domain);
    }

    public void RemoveFromWhitelist(string domain)
    {
        if (string.IsNullOrWhiteSpace(domain))
            return;

        domain = domain.Trim().TrimEnd('.').ToLowerInvariant();
        _whitelistedDomains.Remove(domain);
        _whitelistedSuffixes.Remove(domain);
    }

    private void SaveUserAdditions(string domain)
    {
        try
        {
            var userPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "NetworkMiner",
                "dns_whitelist_user.txt");

            var directory = Path.GetDirectoryName(userPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.AppendAllText(userPath, domain + Environment.NewLine);
        }
        catch
        {
            // Ignore save errors
        }
    }

    public static string GetSampleWhitelistContent()
    {
        return @"# DNS Whitelist for NetworkMiner
# Lines starting with # or // are comments
#
# Format:
#   domain.com     - Exact match + all subdomains
#   .domain.com    - All subdomains of domain.com
#   *.domain.com   - Same as above (wildcard syntax)
#
# Example entries:

# Microsoft
microsoft.com
windows.com
office365.com

# Google
google.com
googleapis.com

# Your organization
# mycompany.com
# internal.mycompany.com
";
    }

    public void CreateSampleWhitelistFile()
    {
        var samplePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NetworkMiner",
            "dns_whitelist.txt");

        if (File.Exists(samplePath))
            return;

        try
        {
            var directory = Path.GetDirectoryName(samplePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(samplePath, GetSampleWhitelistContent());
            _whitelistPath = samplePath;
        }
        catch
        {
            // Ignore errors
        }
    }
}
