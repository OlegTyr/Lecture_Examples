using LogHub.Models;

namespace LogHub.Processing;

public class MetricWindowAggregator
{
    private readonly TimeSpan _window;

    public MetricWindowAggregator(TimeSpan window)
    {
        if (window <= TimeSpan.Zero)
            throw new ArgumentException("Размер окна должен быть положительным.");

        _window = window;
    }

    public IEnumerable<MetricRecord> Aggregate(IEnumerable<MetricRecord> metrics)
    {
        return metrics
            .GroupBy(metric => new
            {
                metric.Name,
                Window = metric.Timestamp.Ticks / _window.Ticks
            })
            .Select(group => new MetricRecord(
                group.Key.Name,
                group.Sum(metric => metric.Value),
                new DateTime(
                    group.Key.Window * _window.Ticks,
                    DateTimeKind.Utc)));
    }
}