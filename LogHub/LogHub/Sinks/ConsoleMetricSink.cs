using LogHub.Formatting;
using LogHub.Models;

namespace LogHub.Sinks;

public class ConsoleMetricSink : IMetricSink
{
    private readonly MetricFormatter _formatter;

    public ConsoleMetricSink(MetricFormatter formatter)
    {
        _formatter = formatter;
    }

    public void Write(MetricRecord metric)
    {
        Console.WriteLine(_formatter.ToPrometheusText(metric));
    }
}