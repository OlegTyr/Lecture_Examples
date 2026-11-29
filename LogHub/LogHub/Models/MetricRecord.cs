namespace LogHub.Models;

public class MetricRecord
{
    public string Name { get; }
    public double Value { get; }
    public DateTime Timestamp { get; }

    public MetricRecord(string name, double value, DateTime timestamp)
    {
        Name = name;
        Value = value;
        Timestamp = timestamp;
    }
}