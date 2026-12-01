namespace LogHub.Configuration;

public sealed class ClassicConfigService : IConfigService
{
    private static readonly object LockObject = new();
    private static ClassicConfigService? _instance;

    private readonly Dictionary<string, string> _values = new();

    private ClassicConfigService() { }

    public static ClassicConfigService Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (LockObject)
                {
                    _instance ??= new ClassicConfigService();
                }
            }

            return _instance;
        }
    }

    public string? GetValue(string key)
    {
        return _values.TryGetValue(key, out var value) ? value : null;
    }

    public void SetValue(string key, string value)
    {
        _values[key] = value;
    }
}