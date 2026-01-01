using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace NetworkMiner.Services;

public enum FilterMode
{
    Contains,    // Default: simple contains match
    Exact,       // Exact match
    Regex,       // Regular expression
    CIDR,        // CIDR notation for IP ranges
    StartsWith,  // Starts with
    EndsWith     // Ends with
}

public class FilterExpression
{
    public FilterMode Mode { get; set; }
    public string Pattern { get; set; } = string.Empty;
    public Regex? CompiledRegex { get; set; }
    public IPNetwork? CidrNetwork { get; set; }
    public bool IsNegated { get; set; }
    public bool IsValid { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;

    public static FilterExpression Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return new FilterExpression { IsValid = true, Pattern = string.Empty };

        var expr = new FilterExpression();
        var pattern = input.Trim();

        // Check for negation
        if (pattern.StartsWith("!") || pattern.StartsWith("-"))
        {
            expr.IsNegated = true;
            pattern = pattern.Substring(1).TrimStart();
        }

        // Check for mode prefix
        if (pattern.StartsWith("r:", StringComparison.OrdinalIgnoreCase) ||
            pattern.StartsWith("regex:", StringComparison.OrdinalIgnoreCase))
        {
            expr.Mode = FilterMode.Regex;
            pattern = pattern.Contains(':') ? pattern.Substring(pattern.IndexOf(':') + 1) : pattern;
            try
            {
                // Add timeout to prevent ReDoS (Regular Expression Denial of Service) attacks
                expr.CompiledRegex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(2));
                expr.IsValid = true;
            }
            catch (ArgumentException ex)
            {
                expr.IsValid = false;
                expr.ErrorMessage = $"Invalid regex: {ex.Message}";
            }
            catch (RegexMatchTimeoutException)
            {
                expr.IsValid = false;
                expr.ErrorMessage = "Regex pattern too complex (timeout)";
            }
        }
        else if (pattern.StartsWith("cidr:", StringComparison.OrdinalIgnoreCase))
        {
            expr.Mode = FilterMode.CIDR;
            pattern = pattern.Substring(5);
            expr.CidrNetwork = IPNetwork.TryParse(pattern);
            expr.IsValid = expr.CidrNetwork != null;
            if (!expr.IsValid)
                expr.ErrorMessage = "Invalid CIDR notation";
        }
        else if (pattern.Contains('/') && IPNetwork.TryParse(pattern) is IPNetwork network)
        {
            // Auto-detect CIDR notation
            expr.Mode = FilterMode.CIDR;
            expr.CidrNetwork = network;
            expr.IsValid = true;
        }
        else if (pattern.StartsWith("^") && pattern.EndsWith("$"))
        {
            // Exact match using regex anchors
            expr.Mode = FilterMode.Exact;
            pattern = pattern.Substring(1, pattern.Length - 2);
            expr.IsValid = true;
        }
        else if (pattern.StartsWith("^"))
        {
            expr.Mode = FilterMode.StartsWith;
            pattern = pattern.Substring(1);
            expr.IsValid = true;
        }
        else if (pattern.EndsWith("$"))
        {
            expr.Mode = FilterMode.EndsWith;
            pattern = pattern.Substring(0, pattern.Length - 1);
            expr.IsValid = true;
        }
        else
        {
            expr.Mode = FilterMode.Contains;
            expr.IsValid = true;
        }

        expr.Pattern = pattern;
        return expr;
    }

    public bool Matches(string value)
    {
        if (string.IsNullOrEmpty(Pattern) && Mode != FilterMode.CIDR)
            return true;

        if (string.IsNullOrEmpty(value))
            return IsNegated;

        bool result = Mode switch
        {
            FilterMode.Contains => value.Contains(Pattern, StringComparison.OrdinalIgnoreCase),
            FilterMode.Exact => value.Equals(Pattern, StringComparison.OrdinalIgnoreCase),
            FilterMode.StartsWith => value.StartsWith(Pattern, StringComparison.OrdinalIgnoreCase),
            FilterMode.EndsWith => value.EndsWith(Pattern, StringComparison.OrdinalIgnoreCase),
            FilterMode.Regex => CompiledRegex?.IsMatch(value) ?? false,
            FilterMode.CIDR => MatchCidr(value),
            _ => true
        };

        return IsNegated ? !result : result;
    }

    public bool MatchesAny(params string[] values)
    {
        return values.Any(v => Matches(v));
    }

    private bool MatchCidr(string ipString)
    {
        if (CidrNetwork == null)
            return false;

        if (!IPAddress.TryParse(ipString.Trim(), out var ip))
            return false;

        return CidrNetwork.Contains(ip);
    }
}

/// <summary>
/// Represents an IP network in CIDR notation
/// </summary>
public class IPNetwork
{
    public IPAddress NetworkAddress { get; private set; }
    public int PrefixLength { get; private set; }
    private byte[] _networkBytes;
    private byte[] _maskBytes;

    private IPNetwork(IPAddress networkAddress, int prefixLength)
    {
        NetworkAddress = networkAddress;
        PrefixLength = prefixLength;
        _networkBytes = networkAddress.GetAddressBytes();
        _maskBytes = CreateMask(prefixLength, _networkBytes.Length);
    }

    public static IPNetwork? TryParse(string cidr)
    {
        if (string.IsNullOrWhiteSpace(cidr))
            return null;

        var parts = cidr.Trim().Split('/');
        if (parts.Length != 2)
            return null;

        if (!IPAddress.TryParse(parts[0], out var ip))
            return null;

        if (!int.TryParse(parts[1], out var prefix))
            return null;

        int maxPrefix = ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork ? 32 : 128;
        if (prefix < 0 || prefix > maxPrefix)
            return null;

        // Normalize the network address (apply mask)
        var bytes = ip.GetAddressBytes();
        var mask = CreateMask(prefix, bytes.Length);
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] = (byte)(bytes[i] & mask[i]);

        return new IPNetwork(new IPAddress(bytes), prefix);
    }

    public bool Contains(IPAddress ip)
    {
        if (ip.AddressFamily != NetworkAddress.AddressFamily)
            return false;

        var ipBytes = ip.GetAddressBytes();
        for (int i = 0; i < ipBytes.Length; i++)
        {
            if ((ipBytes[i] & _maskBytes[i]) != _networkBytes[i])
                return false;
        }

        return true;
    }

    private static byte[] CreateMask(int prefixLength, int addressLength)
    {
        var mask = new byte[addressLength];
        int fullBytes = prefixLength / 8;
        int remainingBits = prefixLength % 8;

        for (int i = 0; i < fullBytes && i < addressLength; i++)
            mask[i] = 0xFF;

        if (fullBytes < addressLength && remainingBits > 0)
            mask[fullBytes] = (byte)(0xFF << (8 - remainingBits));

        return mask;
    }

    public override string ToString() => $"{NetworkAddress}/{PrefixLength}";
}

public static class FilterService
{
    /// <summary>
    /// Filters a collection using a filter expression string
    /// </summary>
    public static IEnumerable<T> Filter<T>(IEnumerable<T> items, string filterText, Func<T, string> selector)
    {
        var expr = FilterExpression.Parse(filterText);
        if (!expr.IsValid || string.IsNullOrEmpty(expr.Pattern) && expr.Mode != FilterMode.CIDR)
            return items;

        return items.Where(item => expr.Matches(selector(item)));
    }

    /// <summary>
    /// Filters a collection using multiple field selectors (matches if any field matches)
    /// </summary>
    public static IEnumerable<T> Filter<T>(IEnumerable<T> items, string filterText, params Func<T, string>[] selectors)
    {
        var expr = FilterExpression.Parse(filterText);
        if (!expr.IsValid || string.IsNullOrEmpty(expr.Pattern) && expr.Mode != FilterMode.CIDR)
            return items;

        return items.Where(item => selectors.Any(s => expr.Matches(s(item))));
    }

    /// <summary>
    /// Gets help text for the filter syntax
    /// </summary>
    public static string GetFilterHelpText()
    {
        return @"Filter Syntax:
  text          - Contains match (default)
  ^text         - Starts with
  text$         - Ends with
  ^text$        - Exact match
  r:pattern     - Regex match
  cidr:x.x.x.x/n - CIDR notation
  192.168.0.0/24 - Auto-detected CIDR
  !text         - Negation (NOT)
  -text         - Negation (NOT)

Examples:
  192.168        - IPs containing '192.168'
  192.168.0.0/16 - IPs in 192.168.x.x range
  r:\.exe$       - Files ending in .exe
  !google        - Exclude 'google'
  ^http          - Starts with 'http'";
    }

    /// <summary>
    /// Validates a filter expression and returns error message if invalid
    /// </summary>
    public static (bool isValid, string errorMessage) Validate(string filterText)
    {
        var expr = FilterExpression.Parse(filterText);
        return (expr.IsValid, expr.ErrorMessage);
    }
}
