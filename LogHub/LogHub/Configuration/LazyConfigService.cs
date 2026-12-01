namespace LogHub.Configuration;

public sealed class LazyConfigService : IConfigService
{
    private static readonly Lazy<LazyConfigService> LazyInstance =
        new(() => new LazyConfigService());

    private readonly Dictionary<string, string> _values = new();

    private LazyConfigService() { }

    public static LazyConfigService Instance => LazyInstance.Value;

    public string? GetValue(string key)
    {
        return _values.TryGetValue(key, out var value) ? value : null;
    }

    public void SetValue(string key, string value)
    {
        _values[key] = value;
    }
}