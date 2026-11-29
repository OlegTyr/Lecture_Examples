using LogHub.Models;

namespace LogHub.Sinks;

public interface IMetricSink
{
    void Write(MetricRecord metric);
}