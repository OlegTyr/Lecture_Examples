using LogHub.Filtering;
using LogHub.Models;
using LogHub.Parsing;
using LogHub.Sinks;
namespace LogHub.Processing;
public class MetricProcessor
{
    private readonly PrometheusParser _parser;
    private readonly MetricFilter _filter;
    private readonly MetricWindowAggregator _aggregator;
    private readonly IReadOnlyCollection<IMetricSink> _sinks;
    public int Written { get; private set; }
    public int Skipped { get; private set; }
    public MetricProcessor(
        PrometheusParser parser,
        MetricFilter filter,
        MetricWindowAggregator aggregator,
        IEnumerable<IMetricSink> sinks)
    {
        _parser = parser;
        _filter = filter;
        _aggregator = aggregator;
        _sinks = sinks.ToList();
    }
    public void ProcessLines(IEnumerable<string> lines)
    {
        var metrics = new List<MetricRecord>();
        foreach (var line in lines)
        {
            var metric = _parser.Parse(line);
            if (metric is null || !_filter.IsAllowed(metric))
            {
                Skipped++;
                continue;
            }
            metrics.Add(metric);
        }
        foreach (var metric in _aggregator.Aggregate(metrics))
        {
            foreach (var sink in _sinks)
                sink.Write(metric);
            Written++;
        }
    }
}