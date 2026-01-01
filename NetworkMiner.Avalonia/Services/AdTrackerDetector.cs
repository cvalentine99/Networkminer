using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace NetworkMiner.Services;

/// <summary>
/// Detects advertisements and internet trackers based on URL/domain patterns.
/// Uses common ad networks and tracking domains.
/// </summary>
public static class AdTrackerDetector
{
    // Known advertising domains/patterns
    private static readonly HashSet<string> AdDomains = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        // Major ad networks
        "doubleclick.net",
        "googlesyndication.com",
        "googleadservices.com",
        "googleads.g.doubleclick.net",
        "pagead2.googlesyndication.com",
        "adservice.google.com",
        "ads.google.com",
        "adsense.google.com",
        "facebook.com/tr",
        "connect.facebook.net",
        "advertising.amazon.com",
        "amazon-adsystem.com",
        "media.net",
        "outbrain.com",
        "taboola.com",
        "criteo.com",
        "criteo.net",
        "adsrvr.org",
        "adnxs.com",
        "rubiconproject.com",
        "pubmatic.com",
        "openx.net",
        "smartadserver.com",
        "indexexchange.com",
        "bidswitch.net",
        "casalemedia.com",
        "advertising.com",
        "adform.net",
        "adroll.com",
        "adzerk.net",
        "bidtellect.com",
        "contextweb.com",
        "districtm.io",
        "liadm.com",
        "lijit.com",
        "medianet.com",
        "moatads.com",
        "revcontent.com",
        "sharethrough.com",
        "spotxchange.com",
        "springserve.com",
        "tremorhub.com",
        "triplelift.com",
        "yieldmo.com",
        "zedo.com",
        // Mobile ad networks
        "admob.com",
        "applovin.com",
        "inmobi.com",
        "mopub.com",
        "unity3d.com/ads",
        "unityads.unity3d.com",
        "vungle.com",
        "chartboost.com"
    };

    // Known tracker domains/patterns
    private static readonly HashSet<string> TrackerDomains = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        // Analytics
        "google-analytics.com",
        "analytics.google.com",
        "googletagmanager.com",
        "googletagservices.com",
        "hotjar.com",
        "mixpanel.com",
        "segment.io",
        "segment.com",
        "amplitude.com",
        "heap.io",
        "heapanalytics.com",
        "fullstory.com",
        "crazyegg.com",
        "mouseflow.com",
        "luckyorange.com",
        "inspectlet.com",
        "clicktale.net",
        "optimizely.com",
        "kissmetrics.com",
        "newrelic.com",
        // Social tracking
        "facebook.net",
        "connect.facebook.net",
        "platform.twitter.com",
        "platform.linkedin.com",
        "snap.licdn.com",
        "static.ads-twitter.com",
        "analytics.twitter.com",
        "px.ads.linkedin.com",
        // General trackers
        "scorecardresearch.com",
        "quantserve.com",
        "quantcast.com",
        "bluekai.com",
        "krxd.net",
        "exelator.com",
        "rlcdn.com",
        "demdex.net",
        "omtrdc.net",
        "everesttech.net",
        "adsymptotic.com",
        "agkn.com",
        "bidswitch.net",
        "bidr.io",
        "casalemedia.com",
        "company-target.com",
        "crwdcntrl.net",
        "d.adroll.com",
        "dotomi.com",
        "dpm.demdex.net",
        "eyeota.net",
        "intentiq.com",
        "idsync.rlcdn.com",
        "mathtag.com",
        "mookie1.com",
        "pippio.com",
        "rfihub.com",
        "semasio.net",
        "tapad.com",
        "tidaltv.com",
        "turn.com",
        "w55c.net",
        // Fingerprinting
        "fingerprintjs.com",
        "devicefingerprinting.com"
    };

    // URL path patterns that indicate ads
    private static readonly string[] AdPathPatterns = new[]
    {
        "/ads/",
        "/ad/",
        "/advert",
        "/banner",
        "/sponsor",
        "/pagead/",
        "/afs/",
        "/adsense",
        "/doubleclick",
        "ad.js",
        "ads.js",
        "advert",
        "banner",
        "/pixels/",
        "/beacon"
    };

    // URL path patterns that indicate tracking
    private static readonly string[] TrackerPathPatterns = new[]
    {
        "/analytics",
        "/track",
        "/pixel",
        "/beacon",
        "/collect",
        "/log",
        "/metrics",
        "/ping",
        "tracking",
        "tracker",
        "/stat",
        "/t.gif",
        "/1x1",
        "__utm",
        "fbevents",
        "gtag",
        "gtm"
    };

    /// <summary>
    /// Checks if a URL is from an advertising source.
    /// </summary>
    public static bool IsAdvertisement(string url)
    {
        if (string.IsNullOrEmpty(url))
            return false;

        try
        {
            // Try to parse as URI
            if (Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
            {
                string host = uri.Host.ToLowerInvariant();
                string path = uri.PathAndQuery.ToLowerInvariant();

                // Check exact domain match
                if (AdDomains.Contains(host))
                    return true;

                // Check if it's a subdomain of a known ad domain
                foreach (var adDomain in AdDomains)
                {
                    if (host.EndsWith("." + adDomain))
                        return true;
                }

                // Check path patterns
                foreach (var pattern in AdPathPatterns)
                {
                    if (path.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            else
            {
                // URL might be relative or malformed, check patterns
                string lowerUrl = url.ToLowerInvariant();
                foreach (var pattern in AdPathPatterns)
                {
                    if (lowerUrl.Contains(pattern))
                        return true;
                }
            }
        }
        catch
        {
            // Ignore parsing errors
        }

        return false;
    }

    /// <summary>
    /// Checks if a URL is from an internet tracker.
    /// </summary>
    public static bool IsInternetTracker(string url)
    {
        if (string.IsNullOrEmpty(url))
            return false;

        try
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
            {
                string host = uri.Host.ToLowerInvariant();
                string path = uri.PathAndQuery.ToLowerInvariant();

                // Check exact domain match
                if (TrackerDomains.Contains(host))
                    return true;

                // Check if it's a subdomain of a known tracker domain
                foreach (var trackerDomain in TrackerDomains)
                {
                    if (host.EndsWith("." + trackerDomain))
                        return true;
                }

                // Check path patterns
                foreach (var pattern in TrackerPathPatterns)
                {
                    if (path.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            else
            {
                string lowerUrl = url.ToLowerInvariant();
                foreach (var pattern in TrackerPathPatterns)
                {
                    if (lowerUrl.Contains(pattern))
                        return true;
                }
            }
        }
        catch
        {
            // Ignore parsing errors
        }

        return false;
    }

    /// <summary>
    /// Checks if a domain is an advertising domain.
    /// </summary>
    public static bool IsAdDomain(string domain)
    {
        if (string.IsNullOrEmpty(domain))
            return false;

        domain = domain.ToLowerInvariant().TrimEnd('.');

        if (AdDomains.Contains(domain))
            return true;

        foreach (var adDomain in AdDomains)
        {
            if (domain.EndsWith("." + adDomain))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Checks if a domain is a tracking domain.
    /// </summary>
    public static bool IsTrackerDomain(string domain)
    {
        if (string.IsNullOrEmpty(domain))
            return false;

        domain = domain.ToLowerInvariant().TrimEnd('.');

        if (TrackerDomains.Contains(domain))
            return true;

        foreach (var trackerDomain in TrackerDomains)
        {
            if (domain.EndsWith("." + trackerDomain))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Gets a classification for a URL (None, Advertisement, Tracker, or Both).
    /// </summary>
    public static UrlClassification Classify(string url)
    {
        bool isAd = IsAdvertisement(url);
        bool isTracker = IsInternetTracker(url);

        if (isAd && isTracker)
            return UrlClassification.Both;
        if (isAd)
            return UrlClassification.Advertisement;
        if (isTracker)
            return UrlClassification.Tracker;

        return UrlClassification.None;
    }
}

public enum UrlClassification
{
    None,
    Advertisement,
    Tracker,
    Both
}
