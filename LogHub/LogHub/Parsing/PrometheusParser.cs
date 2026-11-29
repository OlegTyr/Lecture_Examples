using System.Globalization;
using LogHub.Models;

namespace LogHub.Parsing;

public class PrometheusParser
{
    public MetricRecord? Parse(string line)
    {
        if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
            return null;

        var parts = line.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 2 ||
            !double.TryParse(
                parts[1],
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var value))
            return null;

        var name = parts[0].Split('{')[0];

        if (string.IsNullOrWhiteSpace(name))
            return null;

        var timestamp = DateTime.UtcNow;

        if (parts.Length >= 3 &&
            long.TryParse(parts[2], out var milliseconds))
        {
            timestamp = DateTimeOffset
                .FromUnixTimeMilliseconds(milliseconds)
                .UtcDateTime;
        }

        return new MetricRecord(name, value, timestamp);
    }
}