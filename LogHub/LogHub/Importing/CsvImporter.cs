using LogHub.Sources;

namespace LogHub.Importing;

public class CsvImporter : ILogImporter
{
    private readonly CsvMetricSource _source;
    private readonly string _filePath;

    public CsvImporter(
        CsvMetricSource source,
        string filePath)
    {
        _source = source;
        _filePath = filePath;
    }

    public IEnumerable<string> Import()
    {
        return _source.ReadLines(_filePath);
    }
}