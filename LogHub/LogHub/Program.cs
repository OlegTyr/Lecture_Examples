using Microsoft.Extensions.DependencyInjection;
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

var profilePath = Path.Combine(AppContext.BaseDirectory, "profile.txt");

var profile = File.Exists(profilePath)
    ? File.ReadAllText(profilePath).Trim().ToLowerInvariant()
    : "console";

// Composition Root
var services = new ServiceCollection();

services.AddSingleton<PrometheusFileSource>();
services.AddSingleton<PrometheusParser>();
services.AddSingleton<MetricFilter>();
services.AddSingleton<MetricFormatter>();

services.AddSingleton<ConsoleMetricSink>(sp =>
    new ConsoleMetricSink(
        sp.GetRequiredService<MetricFormatter>()));

services.AddSingleton<InMemoryMetricSink>();

services.AddSingleton<MetricWindowAggregator>(
    _ => new MetricWindowAggregator(
        TimeSpan.FromMinutes(1)));

services.AddSingleton<MetricProcessor>(sp =>
{
    var consoleSink = sp.GetRequiredService<ConsoleMetricSink>();
    var memorySink = sp.GetRequiredService<InMemoryMetricSink>();

    IMetricSink[] sinks = profile switch
    {
        "console" => new IMetricSink[]
        {
            consoleSink
        },

        "memory" => new IMetricSink[]
        {
            memorySink
        },

        _ => throw new InvalidOperationException(
            $"Неизвестный профиль: {profile}")
    };

    return new MetricProcessor(
        sp.GetRequiredService<PrometheusParser>(),
        sp.GetRequiredService<MetricFilter>(),
        sp.GetRequiredService<MetricWindowAggregator>(),
        sinks);
});

using var provider = services.BuildServiceProvider();

var processor = provider.GetRequiredService<MetricProcessor>();
var source = provider.GetRequiredService<PrometheusFileSource>();

processor.ProcessLines(source.ReadLines(args[0]));

Console.WriteLine($"Обработано: {processor.Written}");
Console.WriteLine($"Пропущено: {processor.Skipped}");

if (profile == "memory")
{
    var memorySink = provider.GetRequiredService<InMemoryMetricSink>();
    Console.WriteLine($"В памяти: {memorySink.Records.Count}");
}
