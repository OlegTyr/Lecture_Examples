using LogHub.Sources;

namespace LogHub.Importing;

public class PrometheusImporter : ILogImporter
{
    private readonly PrometheusFileSource _source;
    private readonly string _filePath;

    public PrometheusImporter(
        PrometheusFileSource source,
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