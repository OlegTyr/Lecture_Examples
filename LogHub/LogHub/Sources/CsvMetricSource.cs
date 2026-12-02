using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LogHub.Sources;

public class CsvMetricSource
{
    public IEnumerable<string> ReadLines(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("CSV-файл метрик не найден.", filePath);

        return File.ReadLines(filePath).Skip(1);
    }
}