using System.Collections.Generic;
using System.Linq;

namespace LogHub.Sources;

public class InMemoryMetricSource
{
    private readonly string[] _lines;

    public InMemoryMetricSource(IEnumerable<string> lines)
    {
        _lines = lines.ToArray();
    }

    public IEnumerable<string> ReadLines()
    {
        return _lines;
    }
}