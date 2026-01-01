using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using Avalonia.Media;

namespace NetworkMiner.Services;

public enum HostCategory
{
    Normal,
    Advertisement,
    Tracker,
    Custom
}

public class HostColorService
{
    private static HostColorService? _instance;
    public static HostColorService Instance => _instance ??= new HostColorService();

    // Common ad/tracker domain patterns
    private static readonly HashSet<string> AdDomainPatterns = new(StringComparer.OrdinalIgnoreCase)
    {
        "doubleclick", "googlesyndication", "googleadservices", "googleads",
        "adsense", "adservice", "adserver", "advertising", "adnxs", "adzerk",
        "facebook.com/tr", "ads.yahoo", "ads.twitter", "adtech", "pubmatic",
        "criteo", "outbrain", "taboola", "media.net", "rubiconproject",
        "openx", "appnexus", "casalemedia", "advertising.com", "admob",
        "moat", "contextweb", "adsafeprotected", "bidswitch", "spotxchange"
    };

    private static readonly HashSet<string> TrackerDomainPatterns = new(StringComparer.OrdinalIgnoreCase)
    {
        "analytics", "tracking", "tracker", "telemetry", "metrics",
        "google-analytics", "googletagmanager", "facebook.com/tr",
        "hotjar", "mixpanel", "segment", "amplitude", "heap", "fullstory",
        "newrelic", "pingdom", "chartbeat", "quantcast", "comscore",
        "scorecardresearch", "doubleclick", "mouseflow", "crazyegg",
        "clicktale", "optimizely", "marketo", "hubspot", "pardot",
        "eloqua", "sailthru", "braze", "clearbolt", "omnitracking"
    };

    // Well-known ad server domains
    private static readonly HashSet<string> KnownAdDomains = new(StringComparer.OrdinalIgnoreCase)
    {
        "pagead2.googlesyndication.com",
        "adservice.google.com",
        "googleads.g.doubleclick.net",
        "ad.doubleclick.net",
        "cm.g.doubleclick.net",
        "static.doubleclick.net",
        "www.googleadservices.com",
        "ade.googlesyndication.com",
        "ads.facebook.com",
        "pixel.facebook.com",
        "ads.twitter.com",
        "ads.yahoo.com",
        "ads.linkedin.com",
        "ads.bing.com",
        "advertising.amazon.com"
    };

    // Well-known tracker domains
    private static readonly HashSet<string> KnownTrackerDomains = new(StringComparer.OrdinalIgnoreCase)
    {
        "www.google-analytics.com",
        "ssl.google-analytics.com",
        "www.googletagmanager.com",
        "connect.facebook.net",
        "pixel.facebook.com",
        "analytics.twitter.com",
        "bat.bing.com",
        "clarity.ms",
        "static.hotjar.com",
        "script.hotjar.com",
        "cdn.segment.com",
        "api.segment.io",
        "cdn.amplitude.com",
        "api.amplitude.com",
        "cdn.heapanalytics.com",
        "cdn.mxpnl.com",
        "api.mixpanel.com",
        "js-agent.newrelic.com",
        "bam.nr-data.net"
    };

    // Custom user-defined colors per IP/hostname
    private readonly Dictionary<string, string> _customColors = new();

    private HostColorService()
    {
        LoadCustomColors();
    }

    private void LoadCustomColors()
    {
        // Load from settings file if available
        try
        {
            var colorFile = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "NetworkMiner",
                "host_colors.txt");

            if (File.Exists(colorFile))
            {
                foreach (var line in File.ReadAllLines(colorFile))
                {
                    var parts = line.Split('=');
                    if (parts.Length == 2)
                    {
                        _customColors[parts[0].Trim()] = parts[1].Trim();
                    }
                }
            }
        }
        catch
        {
            // Ignore errors loading custom colors
        }
    }

    public void SaveCustomColors()
    {
        try
        {
            var colorFile = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "NetworkMiner",
                "host_colors.txt");

            var directory = Path.GetDirectoryName(colorFile);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var lines = _customColors.Select(kvp => $"{kvp.Key}={kvp.Value}");
            File.WriteAllLines(colorFile, lines);
        }
        catch
        {
            // Ignore errors saving custom colors
        }
    }

    public void SetCustomColor(string hostOrIp, string colorHex)
    {
        _customColors[hostOrIp] = colorHex;
        SaveCustomColors();
    }

    public void RemoveCustomColor(string hostOrIp)
    {
        _customColors.Remove(hostOrIp);
        SaveCustomColors();
    }

    public HostCategory CategorizeHost(string hostOrIp, string? hostname = null)
    {
        // Check for custom color first
        if (_customColors.ContainsKey(hostOrIp) ||
            (hostname != null && _customColors.ContainsKey(hostname)))
        {
            return HostCategory.Custom;
        }

        // Check known domains
        if (!string.IsNullOrEmpty(hostname))
        {
            if (KnownAdDomains.Contains(hostname))
                return HostCategory.Advertisement;

            if (KnownTrackerDomains.Contains(hostname))
                return HostCategory.Tracker;

            // Check patterns
            foreach (var pattern in AdDomainPatterns)
            {
                if (hostname.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                    return HostCategory.Advertisement;
            }

            foreach (var pattern in TrackerDomainPatterns)
            {
                if (hostname.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                    return HostCategory.Tracker;
            }
        }

        return HostCategory.Normal;
    }

    public string? GetColorHex(string hostOrIp, string? hostname = null)
    {
        // Check custom colors
        if (_customColors.TryGetValue(hostOrIp, out var customColor))
            return customColor;

        if (hostname != null && _customColors.TryGetValue(hostname, out customColor))
            return customColor;

        // Get category-based color
        var category = CategorizeHost(hostOrIp, hostname);
        return category switch
        {
            HostCategory.Advertisement => AppSettings.Instance.AdvertisementColorHex,
            HostCategory.Tracker => AppSettings.Instance.TrackerColorHex,
            _ => null // Normal hosts use default color
        };
    }

    public IBrush? GetBrush(string hostOrIp, string? hostname = null)
    {
        var colorHex = GetColorHex(hostOrIp, hostname);
        if (string.IsNullOrEmpty(colorHex))
            return null;

        try
        {
            return new SolidColorBrush(Color.Parse(colorHex));
        }
        catch
        {
            return null;
        }
    }

    public static string GetCategoryDisplayName(HostCategory category)
    {
        return category switch
        {
            HostCategory.Advertisement => "Advertisement Server",
            HostCategory.Tracker => "Tracking Server",
            HostCategory.Custom => "Custom Color",
            _ => "Normal"
        };
    }
}
