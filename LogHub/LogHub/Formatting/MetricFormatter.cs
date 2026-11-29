using System.Globalization;
using LogHub.Models;

namespace LogHub.Formatting;

public class MetricFormatter
{
    public string ToPrometheusText(MetricRecord metric)
    {
        return $"{metric.Name} {metric.Value.ToString(CultureInfo.InvariantCulture)}";
    }
}