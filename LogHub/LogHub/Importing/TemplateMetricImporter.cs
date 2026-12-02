namespace LogHub.Importing;
public abstract class TemplateMetricImporter : ILogImporter
{
    public IEnumerable<string> Import()
    {
        var source = Open();

        try
        {
            var result = new List<string>();

            foreach (var item in Read(source))
            {
                var parsed = Parse(item);

                if (Validate(parsed))
                {
                    result.Add(parsed);
                }
            }

            Close(source);
            return result;
        }
        finally
        {
            source.Dispose();
        }
    }

    protected abstract IDisposable Open();

    protected abstract IEnumerable<string> Read(IDisposable source);

    protected abstract string Parse(string item);

    protected virtual bool Validate(string item)
    {
        return !string.IsNullOrWhiteSpace(item);
    }

    protected virtual void Close(IDisposable source)
    {
    }
}
