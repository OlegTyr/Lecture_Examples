
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Models;
using LogHub.Parsing;
using LogHub.Processing;
using LogHub.Sinks;
using Xunit;

namespace LogHub.Tests;

public class MetricTests
{
    private readonly PrometheusParser _parser = new();

    [Fact]
    public void Parser_ParsesValidMetric()
    {
        var result = _parser.Parse("cpu_usage 0.75");

        Assert.NotNull(result);
        Assert.Equal("cpu_usage", result.Name);
        Assert.Equal(0.75, result.Value);
    }

    [Fact]
    public void Parser_IgnoresCommentLine()
    {
        var result = _parser.Parse("# HELP cpu_usage CPU usage");

        Assert.Null(result);
    }

    [Fact]
    public void Parser_ReturnsNullForInvalidMetric()
    {
        var result = _parser.Parse("cpu_usage invalid");

        Assert.Null(result);
    }

    [Fact]
    public void Parser_ParsesMetricTimestamp()
    {
        var result = _parser.Parse("cpu_usage 0.5 1700000000000");

        Assert.NotNull(result);
        Assert.Equal(
            DateTimeOffset.FromUnixTimeMilliseconds(1700000000000).UtcDateTime,
            result.Timestamp);
    }

    [Fact]
    public void Processor_SendsMetricToAllSinks()
    {
        var memorySink = new InMemoryMetricSink();
        var consoleSink = new TestMetricSink();

        var processor = CreateProcessor(memorySink, consoleSink);

        processor.ProcessLines(new[] { "cpu_usage 0.75" });

        Assert.Single(memorySink.Records);
        Assert.Single(consoleSink.Records);
        Assert.Equal("cpu_usage", memorySink.Records[0].Name);
    }

    [Fact]
    public void Processor_DoesNotSendInvalidMetric()
    {
        var memorySink = new InMemoryMetricSink();
        var consoleSink = new TestMetricSink();

        var processor = CreateProcessor(memorySink, consoleSink);

        processor.ProcessLines(new[]
        {
            "invalid_metric",
            "cpu_usage invalid"
        });

        Assert.Empty(memorySink.Records);
        Assert.Empty(consoleSink.Records);
        Assert.Equal(2, processor.Skipped);
    }

    private static MetricProcessor CreateProcessor(
        params IMetricSink[] sinks)
    {
        return new MetricProcessor(
            new PrometheusParser(),
            new MetricFilter(),
            new MetricWindowAggregator(TimeSpan.FromMinutes(1)),
            sinks);
    }

    private class TestMetricSink : IMetricSink
    {
        public List<MetricRecord> Records { get; } = new();

        public void Write(MetricRecord metric)
        {
            Records.Add(metric);
        }
    }
}