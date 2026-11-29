using LogHub.Models;

namespace LogHub.Filtering;

public class MetricFilter
{
    public bool IsAllowed(MetricRecord metric)
    {
        return !string.IsNullOrWhiteSpace(metric.Name) &&
               !double.IsNaN(metric.Value) &&
               !double.IsInfinity(metric.Value);
    }
}