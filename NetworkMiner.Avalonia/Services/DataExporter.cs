using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;
using NetworkMiner.ViewModels;

namespace NetworkMiner.Services;

public static class DataExporter
{
    private static readonly AppSettings Settings = AppSettings.Instance;

    public static void ExportToCsv<T>(IEnumerable<T> items, string filePath)
    {
        var type = typeof(T);
        var properties = type.GetProperties().Where(p => p.CanRead).ToArray();

        var sb = new StringBuilder();

        // Header row
        sb.AppendLine(string.Join(",", properties.Select(p => EscapeCsvField(p.Name))));

        // Data rows
        foreach (var item in items)
        {
            var values = properties.Select(p =>
            {
                var value = p.GetValue(item)?.ToString() ?? string.Empty;
                return EscapeCsvField(value);
            });
            sb.AppendLine(string.Join(",", values));
        }

        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
    }

    private static string EscapeCsvField(string field)
    {
        if (string.IsNullOrEmpty(field))
            return "\"\"";

        // Handle newlines based on settings
        if (!Settings.PreserveLinesInCsvExport)
            field = field.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ");

        // Escape quotes and wrap in quotes if necessary
        if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
        {
            field = field.Replace("\"", "\"\"");
            return $"\"{field}\"";
        }

        return field;
    }

    public static void ExportToJson<T>(IEnumerable<T> items, string filePath)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(items.ToList(), options);
        File.WriteAllText(filePath, json, Encoding.UTF8);
    }

    public static void ExportToXml<T>(IEnumerable<T> items, string filePath)
    {
        var list = items.ToList();
        var settings = new XmlWriterSettings
        {
            Indent = true,
            Encoding = Encoding.UTF8
        };

        // Create a wrapper class for serialization
        var wrapper = new ExportWrapper<T> { Items = list };

        using var writer = XmlWriter.Create(filePath, settings);
        var serializer = new XmlSerializer(typeof(ExportWrapper<T>));
        serializer.Serialize(writer, wrapper);
    }

    [XmlRoot("Export")]
    public class ExportWrapper<T>
    {
        [XmlArray("Items")]
        [XmlArrayItem("Item")]
        public List<T> Items { get; set; } = new();
    }

    // Type-specific export methods for convenience
    public static void ExportHosts(IEnumerable<HostNode> hosts, string filePath, ExportFormat format)
    {
        // Flatten host data for export
        var flatHosts = hosts.Select(h => new
        {
            h.DisplayName,
            h.Details,
            Children = h.Children.Count
        });

        Export(flatHosts, filePath, format);
    }

    public static void ExportFiles(IEnumerable<FileItem> files, string filePath, ExportFormat format)
        => Export(files, filePath, format);

    public static void ExportCredentials(IEnumerable<CredentialItem> credentials, string filePath, ExportFormat format)
        => Export(credentials, filePath, format);

    public static void ExportSessions(IEnumerable<SessionItem> sessions, string filePath, ExportFormat format)
        => Export(sessions, filePath, format);

    public static void ExportDnsRecords(IEnumerable<DnsRecord> records, string filePath, ExportFormat format)
        => Export(records, filePath, format);

    public static void ExportParameters(IEnumerable<ParameterItem> parameters, string filePath, ExportFormat format)
        => Export(parameters, filePath, format);

    public static void ExportMessages(IEnumerable<MessageItem> messages, string filePath, ExportFormat format)
        => Export(messages, filePath, format);

    public static void ExportVoipCalls(IEnumerable<VoipCallItem> calls, string filePath, ExportFormat format)
        => Export(calls, filePath, format);

    public static void ExportKeywords(IEnumerable<KeywordMatch> matches, string filePath, ExportFormat format)
        => Export(matches, filePath, format);

    private static void Export<T>(IEnumerable<T> items, string filePath, ExportFormat format)
    {
        switch (format)
        {
            case ExportFormat.Csv:
                ExportToCsv(items, filePath);
                break;
            case ExportFormat.Json:
                ExportToJson(items, filePath);
                break;
            case ExportFormat.Xml:
                ExportToXml(items, filePath);
                break;
            default:
                throw new ArgumentException($"Unsupported export format: {format}");
        }
    }
}

public enum ExportFormat
{
    Csv,
    Json,
    Xml
}
