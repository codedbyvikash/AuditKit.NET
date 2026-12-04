using System.Text.Json;
using System.Text.Json.Nodes;
using AuditKit.Core.Options;
using Microsoft.AspNetCore.Http;

namespace AuditKit.AspNetCore.Helpers;

/// <summary>
/// Removes sensitive information from HTTP log data.
/// </summary>
public static class HttpDataMaskingHelper
{
    // Masks sensitive fields inside a JSON body.
    public static string? MaskJson(
        string? json,
        AuditKitOptions options)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            var node = JsonNode.Parse(json);

            // Only capture structured JSON data.
            if (node is not JsonObject
                && node is not JsonArray)
            {
                return "[Body omitted]";
            }

            MaskNode(node, options);

            return node.ToJsonString();
        }
        catch (JsonException)
        {
            // Never return unprocessed sensitive data.
            return "[Invalid JSON omitted]";
        }
    }

    // Processes nested JSON objects and arrays.
    private static void MaskNode(
        JsonNode? node,
        AuditKitOptions options)
    {
        if (node is JsonObject jsonObject)
        {
            foreach (var property in jsonObject.ToList())
            {
                if (IsSensitive(property.Key, options))
                {
                    jsonObject[property.Key] =
                        options.MaskValue;
                }
                else
                {
                    MaskNode(property.Value, options);
                }
            }
        }
        else if (node is JsonArray jsonArray)
        {
            foreach (var item in jsonArray)
            {
                MaskNode(item, options);
            }
        }
    }

    // Masks sensitive HTTP headers.
    public static string MaskHeaders(
        IHeaderDictionary headers,
        AuditKitOptions options)
    {
        var result = new Dictionary<string, string>();

        foreach (var header in headers)
        {
            var sensitive =
                options.ApiLog.SensitiveHeaders.Any(name =>
                    string.Equals(
                        name,
                        header.Key,
                        StringComparison.OrdinalIgnoreCase))
                || IsSensitive(header.Key, options);

            result[header.Key] = sensitive
                ? options.MaskValue
                : header.Value.ToString();
        }

        return JsonSerializer.Serialize(result);
    }

    // Masks sensitive query parameters.
    public static string MaskQueryString(
        IQueryCollection query,
        AuditKitOptions options)
    {
        var result = new Dictionary<string, string>();

        foreach (var parameter in query)
        {
            result[parameter.Key] =
                IsSensitive(parameter.Key, options)
                    ? options.MaskValue
                    : parameter.Value.ToString();
        }

        return JsonSerializer.Serialize(result);
    }

    // Checks normalized field names for sensitive data.
    private static bool IsSensitive(
        string fieldName,
        AuditKitOptions options)
    {
        var normalizedName = Normalize(fieldName);

        return options.SensitiveFields.Any(field =>
            string.Equals(
                Normalize(field),
                normalizedName,
                StringComparison.OrdinalIgnoreCase));
    }

    // Removes separators from field names.
    private static string Normalize(string value)
    {
        return new string(
            value.Where(char.IsLetterOrDigit).ToArray());
    }
}