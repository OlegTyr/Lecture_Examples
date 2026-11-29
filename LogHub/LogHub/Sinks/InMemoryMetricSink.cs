using LogHub.Models;

namespace LogHub.Sinks;

public class InMemoryMetricSink : IMetricSink
{
    public List<MetricRecord> Records { get; } = new();

    public void Write(MetricRecord metric)
    {
        Records.Add(metric);
    }
}