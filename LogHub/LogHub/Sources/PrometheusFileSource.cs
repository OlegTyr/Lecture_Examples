namespace LogHub.Sources;

public class PrometheusFileSource
{
    public IEnumerable<string> ReadLines(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Файл метрик не найден.", filePath);

        return File.ReadLines(filePath);
    }
}