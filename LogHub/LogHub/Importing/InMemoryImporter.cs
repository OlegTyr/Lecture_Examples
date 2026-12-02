using LogHub.Sources;

namespace LogHub.Importing;

public class InMemoryImporter : ILogImporter
{
    private readonly InMemoryMetricSource _source;

    public InMemoryImporter(InMemoryMetricSource source)
    {
        _source = source;
    }

    public IEnumerable<string> Import()
    {
        return _source.ReadLines();
    }
}