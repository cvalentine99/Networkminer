using System;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace NetworkMiner.Services;

public static class OsintService
{
    // URL templates for various OSINT services
    // These open in the default browser for easy lookup

    // IP Lookups
    public static string GetVirusTotalIpUrl(string ip) =>
        $"https://www.virustotal.com/gui/ip-address/{Uri.EscapeDataString(ip)}";

    public static string GetAbuseIpDbUrl(string ip) =>
        $"https://www.abuseipdb.com/check/{Uri.EscapeDataString(ip)}";

    public static string GetShodanUrl(string ip) =>
        $"https://www.shodan.io/host/{Uri.EscapeDataString(ip)}";

    public static string GetCensysIpUrl(string ip) =>
        $"https://search.censys.io/hosts/{Uri.EscapeDataString(ip)}";

    public static string GetIpInfoUrl(string ip) =>
        $"https://ipinfo.io/{Uri.EscapeDataString(ip)}";

    public static string GetThreatCrowdIpUrl(string ip) =>
        $"https://www.threatcrowd.org/ip.php?ip={Uri.EscapeDataString(ip)}";

    public static string GetGreyNoiseUrl(string ip) =>
        $"https://viz.greynoise.io/ip/{Uri.EscapeDataString(ip)}";

    // Domain Lookups
    public static string GetVirusTotalDomainUrl(string domain) =>
        $"https://www.virustotal.com/gui/domain/{Uri.EscapeDataString(domain)}";

    public static string GetUrlHausUrl(string domain) =>
        $"https://urlhaus.abuse.ch/browse.php?search={Uri.EscapeDataString(domain)}";

    public static string GetThreatFoxDomainUrl(string domain) =>
        $"https://threatfox.abuse.ch/browse.php?search=ioc%3A{Uri.EscapeDataString(domain)}";

    public static string GetWhoisUrl(string domain) =>
        $"https://www.whois.com/whois/{Uri.EscapeDataString(domain)}";

    public static string GetDnsDumpsterUrl(string domain) =>
        $"https://dnsdumpster.com/?search={Uri.EscapeDataString(domain)}";

    // File Hash Lookups
    public static string GetVirusTotalHashUrl(string hash) =>
        $"https://www.virustotal.com/gui/file/{Uri.EscapeDataString(hash)}";

    public static string GetHybridAnalysisHashUrl(string hash) =>
        $"https://www.hybrid-analysis.com/search?query={Uri.EscapeDataString(hash)}";

    public static string GetMalwareBazaarHashUrl(string hash) =>
        $"https://bazaar.abuse.ch/browse.php?search=sha256%3A{Uri.EscapeDataString(hash)}";

    public static string GetAnyRunHashUrl(string hash) =>
        $"https://app.any.run/submissions/?search={Uri.EscapeDataString(hash)}";

    // JA3/JA4 TLS Fingerprint Lookups
    public static string GetJa4DbUrl(string fingerprint) =>
        $"https://ja4db.com/s/{Uri.EscapeDataString(fingerprint)}";

    public static string GetSslblJa3Url(string ja3Hash) =>
        $"https://sslbl.abuse.ch/ja3-fingerprints/{Uri.EscapeDataString(ja3Hash)}";

    // URL Lookups
    public static string GetUrlScanUrl(string url) =>
        $"https://urlscan.io/search/#{Uri.EscapeDataString(url)}";

    public static string GetVirusTotalUrlAnalysis(string url) =>
        $"https://www.virustotal.com/gui/url/{ComputeUrlHash(url)}";

    // Helper methods
    public static string ComputeFileMd5(byte[] data)
    {
        using var md5 = MD5.Create();
        var hash = md5.ComputeHash(data);
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }

    public static string ComputeFileSha256(byte[] data)
    {
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(data);
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }

    private static string ComputeUrlHash(string url)
    {
        // VirusTotal uses SHA-256 of the URL for lookups
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(url));
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }

    // Open in browser helper
    public static bool OpenInBrowser(string url)
    {
        return SharedUtils.SystemHelper.TryOpenWebsite(url);
    }

    // Convenience methods that open directly
    public static void LookupIpVirusTotal(string ip) => OpenInBrowser(GetVirusTotalIpUrl(ip));
    public static void LookupIpAbuseIpDb(string ip) => OpenInBrowser(GetAbuseIpDbUrl(ip));
    public static void LookupIpShodan(string ip) => OpenInBrowser(GetShodanUrl(ip));
    public static void LookupIpCensys(string ip) => OpenInBrowser(GetCensysIpUrl(ip));
    public static void LookupIpGreyNoise(string ip) => OpenInBrowser(GetGreyNoiseUrl(ip));

    public static void LookupDomainVirusTotal(string domain) => OpenInBrowser(GetVirusTotalDomainUrl(domain));
    public static void LookupDomainUrlHaus(string domain) => OpenInBrowser(GetUrlHausUrl(domain));
    public static void LookupDomainWhois(string domain) => OpenInBrowser(GetWhoisUrl(domain));

    public static void LookupHashVirusTotal(string hash) => OpenInBrowser(GetVirusTotalHashUrl(hash));
    public static void LookupHashHybridAnalysis(string hash) => OpenInBrowser(GetHybridAnalysisHashUrl(hash));
    public static void LookupHashMalwareBazaar(string hash) => OpenInBrowser(GetMalwareBazaarHashUrl(hash));

    public static void LookupJa4Db(string fingerprint) => OpenInBrowser(GetJa4DbUrl(fingerprint));
    public static void LookupJa3Sslbl(string ja3Hash) => OpenInBrowser(GetSslblJa3Url(ja3Hash));

    // Determine if string looks like an IP, domain, or hash
    public static OsintTargetType DetermineTargetType(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return OsintTargetType.Unknown;

        // Check if it's an IP address
        if (IPAddress.TryParse(value.Trim(), out _))
            return OsintTargetType.IpAddress;

        // Check if it's a hash (MD5, SHA1, SHA256)
        value = value.Trim();
        if (IsHexString(value))
        {
            return value.Length switch
            {
                32 => OsintTargetType.Md5Hash,
                40 => OsintTargetType.Sha1Hash,
                64 => OsintTargetType.Sha256Hash,
                _ => OsintTargetType.Unknown
            };
        }

        // Check if it looks like a domain
        if (value.Contains('.') && !value.Contains(' ') && !value.Contains('/'))
            return OsintTargetType.Domain;

        // Check if it's a URL
        if (value.StartsWith("http://") || value.StartsWith("https://"))
            return OsintTargetType.Url;

        return OsintTargetType.Unknown;
    }

    private static bool IsHexString(string value)
    {
        foreach (var c in value)
        {
            if (!char.IsAsciiHexDigit(c))
                return false;
        }
        return true;
    }
}

public enum OsintTargetType
{
    Unknown,
    IpAddress,
    Domain,
    Url,
    Md5Hash,
    Sha1Hash,
    Sha256Hash
}
