using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Processing;
using LogHub.Sinks;
using LogHub.Sources;

if (args.Length == 0)
{
    Console.WriteLine("Укажите путь к файлу метрик Prometheus.");
    return;
}

var source = new PrometheusFileSource();
var parser = new PrometheusParser();
var filter = new MetricFilter();
var formatter = new MetricFormatter();

var consoleSink = new ConsoleMetricSink(formatter);
var memorySink = new InMemoryMetricSink();

var aggregator = new MetricWindowAggregator(TimeSpan.FromMinutes(1));

var processor = new MetricProcessor(
    parser,
    filter,
    aggregator,
    new IMetricSink[] { consoleSink, memorySink });

processor.ProcessLines(source.ReadLines(args[0]));

Console.WriteLine($"Обработано: {processor.Written}");
Console.WriteLine($"Пропущено: {processor.Skipped}");
Console.WriteLine($"В памяти: {memorySink.Records.Count}");